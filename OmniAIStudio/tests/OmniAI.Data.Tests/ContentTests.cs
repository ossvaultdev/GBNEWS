using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using OmniAI.Core.Audio;
using OmniAI.Core.Catalog;
using OmniAI.Core.Creation;
using OmniAI.Core.Domain;
using OmniAI.Core.DTOs;
using OmniAI.Core.Images;
using OmniAI.Core.Localization;
using OmniAI.Core.Settings;

namespace OmniAI.Data.Tests;

public sealed class ContentTests
{
    private static string Source([CallerFilePath] string file = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file)!, "..", "..", "src"));

    [Fact]
    public void EveryText_IsTranslated()
    {
        var files = Directory.GetFiles(Source(), "*.*", SearchOption.AllDirectories)
            .Where(file => file.EndsWith(".cs") || file.EndsWith(".axaml"))
            .Where(file => !file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
            .Select(File.ReadAllText)
            .ToArray();
        var keys = files
            .SelectMany(text => Regex.Matches(text, "\\bUiText\\.[TF]\\(\\s*\"([^\"]*)\"").Select(match => match.Groups[1].Value)
                .Concat(Regex.Matches(text, "\\{l:T '([^']*)'").Select(match => match.Groups[1].Value.Replace("&amp;", "&"))))
            .Concat(ModelCatalog.Files.Select(model => model.Description))
            .Concat(ModelCatalog.Ollama.Select(model => model.Description))
            .Concat(CreationKind.All.SelectMany(kind => new[] { kind.Name, kind.Description, kind.Input, kind.Output, kind.Limits }))
            .ToHashSet();

        Assert.True(keys.Count > 300);
        Assert.Empty(keys.Except(UiText.FrenchTexts.Keys));
        // Those of UiText itself are called without the name of the class.
        Assert.Empty(UiText.FrenchTexts.Keys.Except(keys).Except(["{0} GB", "{0} MB", "{0} KB"]));
        static string Values(string text) => string.Join(",", Regex.Matches(text, @"\{\d\}").Select(match => match.Value).Order());
        Assert.All(UiText.FrenchTexts, item => Assert.Equal(Values(item.Key), Values(item.Value)));
    }

    [Fact]
    public void Catalog_IsComplete()
    {
        Assert.True(ModelCatalog.Files.Count >= 10);
        Assert.Contains(ModelCatalog.Files, model => model.Publisher == "Microsoft");
        Assert.Equal(ModelCatalog.Files.Count, ModelCatalog.Files.Select(model => model.Sha256).Distinct().Count());
        Assert.All(ModelCatalog.Files, model =>
        {
            Assert.Matches("^[0-9a-f]{64}$", model.Sha256);
            Assert.Equal("https", model.Source.Scheme);
            Assert.DoesNotContain("/resolve/", model.Page.AbsoluteUri);
        });
    }

    [Fact]
    public void Settings_KeepEverythingButTheKey()
    {
        var path = Path.Combine(Path.GetTempPath(), $"omniai-{Guid.NewGuid():N}", "settings.json");
        try
        {
            new StudioSettings { Language = "fr", ApiKey = "secret", Temperature = 0.2m }.Save(path);
            Assert.DoesNotContain("secret", File.ReadAllText(path));
            var read = StudioSettings.Load(path);
            Assert.Equal(("fr", 0.2m, ""), (read.Language, read.Temperature, read.ApiKey));
            File.WriteAllText(path, "damaged");
            Assert.Equal(0.7m, StudioSettings.Load(path).Temperature);
        }
        finally
        {
            Directory.Delete(Path.GetDirectoryName(path)!, recursive: true);
        }
    }

    [Fact]
    public void Chunks_CoverTheWholeText()
    {
        var text = string.Join(" ", Enumerable.Range(0, 500).Select(number => $"word{number}"));
        var chunks = TextChunker.Split(text, 200, 40).ToList();
        Assert.All(chunks, chunk => Assert.InRange(chunk.Length, 1, 200));
        Assert.Equal(500, chunks.SelectMany(chunk => chunk.Split(' ')).Distinct().Count());
        // No space at all: the text is still cut, and the loop ends.
        Assert.Equal(1000, TextChunker.Split(new string('x', 1000), 100, 0).Sum(chunk => chunk.Length));
        Assert.NotEmpty(TextChunker.Split(new string('x', 1000), 100, 50));
    }

    [Theory]
    [InlineData(44100, 2, 16)]
    [InlineData(48000, 1, 24)]
    [InlineData(8000, 1, 8)]
    [InlineData(16000, 1, 16)]
    public void Recording_IsConvertedForWhisper(int rate, int channels, int bits)
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllBytes(path, Tone(rate, channels, bits, seconds: 2, frequency: 440));
            var recording = WaveFile.Open(path);
            Assert.Equal(2, recording.Duration.TotalSeconds, 2);
            var samples = recording.ReadForWhisper();
            Assert.InRange(samples.Length, 31990, 32000);
            // The note must keep its height: 440 waves in a second, so 880 changes of sign.
            var crossings = Enumerable.Range(1, 15999).Count(index => samples[index] >= 0 != samples[index - 1] >= 0);
            Assert.InRange(crossings, 870, 890);
            Assert.InRange(samples.Max(), 0.45f, 0.55f);

            File.WriteAllText(path, "not a recording");
            Assert.Throws<InvalidDataException>(() => WaveFile.Open(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static byte[] Tone(int rate, int channels, int bits, int seconds, int frequency)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        var size = rate * seconds * channels * bits / 8;
        writer.Write("RIFF"u8);
        writer.Write(36 + size);
        writer.Write("WAVEfmt "u8);
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)channels);
        writer.Write(rate);
        writer.Write(rate * channels * bits / 8);
        writer.Write((short)(channels * bits / 8));
        writer.Write((short)bits);
        writer.Write("data"u8);
        writer.Write(size);
        for (var index = 0; index < rate * seconds; index++)
        {
            var value = 0.5 * Math.Sin(2 * Math.PI * frequency * index / rate + 0.1);
            for (var channel = 0; channel < channels; channel++)
            {
                var whole = (int)(value * ((1L << (bits - 1)) - 1)) + (bits == 8 ? 128 : 0);
                writer.Write(BitConverter.GetBytes(whole), 0, bits / 8);
            }
        }

        return stream.ToArray();
    }

    [Fact]
    public void Transcript_IsWrittenInEveryFormat()
    {
        var result = new TranscriptionResult(
            [new(TimeSpan.Zero, TimeSpan.FromSeconds(1.5), " Hello"), new(TimeSpan.FromSeconds(3661), TimeSpan.FromSeconds(3662), " été")],
            "en", TimeSpan.FromSeconds(3662));
        Assert.Equal("Hello été", TranscriptWriter.Write(result, TranscriptWriter.Text));
        Assert.Contains("00:00:00,000 --> 00:00:01,500", TranscriptWriter.Write(result, TranscriptWriter.SubRip));
        Assert.Contains("01:01:01.000 --> 01:01:02.000", TranscriptWriter.Write(result, TranscriptWriter.WebVtt));
        Assert.Contains("[01:01:01.000] été", TranscriptWriter.Write(result, TranscriptWriter.TimedText));
        Assert.Contains("\"été\"", TranscriptWriter.Write(result, TranscriptWriter.Json));
    }

    [Fact]
    public void Workflow_KeepsItsLinksAndItsUnknownNodes()
    {
        var workflow = ComfyWorkflow.CreateDefault();
        workflow["3"]!["inputs"]!["steps"] = new System.Text.Json.Nodes.JsonArray("99", 0);
        ComfyWorkflow.Apply(workflow, new ComfySettings { Prompt = "sea", NegativePrompt = "text", Steps = 5, Seed = 42, Width = 640 });

        var read = ComfyWorkflow.Read(ComfyWorkflow.Parse(workflow.ToJsonString()));
        Assert.Equal(("sea", "text", 42L, 640, 512), (read.Prompt, read.NegativePrompt, read.Seed, read.Width, read.Height));
        Assert.Null(read.Steps);
        Assert.Equal("99", workflow["3"]!["inputs"]!["steps"]![0]!.ToString());
        Assert.Contains("Export (API)", Assert.Throws<InvalidDataException>(() => ComfyWorkflow.Parse("""{"nodes":[]}""")).Message);
        Assert.Throws<InvalidDataException>(() => ComfyWorkflow.Parse("nonsense"));
    }
}
