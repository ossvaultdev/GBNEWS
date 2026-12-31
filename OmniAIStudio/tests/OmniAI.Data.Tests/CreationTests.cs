using System.Globalization;
using System.Net;
using System.Text;
using OmniAI.Core.Creation;
using OmniAI.Core.DTOs;
using OmniAI.Core.Interfaces;
using OmniAI.Engines.Creation;
using OmniAI.Engines.Services;

namespace OmniAI.Data.Tests;

public sealed class CreationTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"omniai-creation-{Guid.NewGuid():N}");
    private readonly OnnxInferenceEngine _onnx = new();
    private readonly CreationStore _store;
    private readonly CreationRunner _runner;

    public CreationTests()
    {
        _store = new CreationStore(_root);
        _runner = new CreationRunner(new Ollama(), _onnx);
    }

    public void Dispose()
    {
        _onnx.Dispose();
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    internal static Labeled[] Messages() =>
        [.. from subject in new[] { "invoice", "payment", "refund", "price", "bill" }
            from form in new[] { "I have a question about my {0}", "the {0} is wrong", "please send the {0} again", "when is the {0} due", "my {0} is missing" }
            select new Labeled(string.Format(form, subject), "accounts"),
         .. from subject in new[] { "screen", "keyboard", "printer", "password", "program" }
            from form in new[] { "the {0} does not work", "my {0} is broken", "how do I install the {0}", "the {0} stopped this morning", "help me with my {0}" }
            select new Labeled(string.Format(form, subject), "support")];

    private static string Story() => string.Concat(Enumerable.Repeat("the cat sat on the mat. the dog ran to the door. ", 80));

    [Fact]
    public async Task Writer_LearnsAndItsOnnxFileGivesTheSameScores()
    {
        var steps = new List<TrainingStep>();
        var trained = TextWriterModel.Train(Story(), WriterSize.All[0], TimeSpan.FromSeconds(20), new Now<TrainingStep>(steps.Add), mostRounds: 60);
        var model = (TextWriterModel)trained.Model;
        Assert.True(trained.Score > 0.5, trained.Quality);
        Assert.Equal(1, steps[^1].Done);

        var card = _store.Save(new CreationCard { Name = "Story" }, trained, "story.txt");
        var letters = model.Read("the dog ran").ToArray();
        using var session = new Microsoft.ML.OnnxRuntime.InferenceSession(_store.OnnxPath("Story"));
        using var results = session.Run([Microsoft.ML.OnnxRuntime.NamedOnnxValue.CreateFromTensor(
            OnnxExport.Letters, new Microsoft.ML.OnnxRuntime.Tensors.DenseTensor<long>(letters.Select(l => (long)l).ToArray(), [letters.Length]))]);
        var last = results[0].AsEnumerable<float>().TakeLast(model.Letters.Length).ToArray();
        Assert.All(model.Scores(letters).Zip(last), pair => Assert.Equal(pair.First, pair.Second, 2));

        Assert.StartsWith("the dog", await _runner.AskAsync(_store, card, "the dog"));
        Assert.Equal(307, (await _onnx.AskAsync(_store.OnnxPath("Story"), "the dog")).Length);
        Assert.Equal(model.Write("the", 40, 0, 1), ((TextWriterModel)_store.Load(card)).Write("the", 40, 0, 1));
    }

    [Fact]
    public void Writer_StoppedByThePerson_KeepsWhatItLearned()
    {
        using var stop = new CancellationTokenSource();
        var trained = TextWriterModel.Train(
            Story(), WriterSize.All[0], TimeSpan.FromMinutes(10), new Now<TrainingStep>(step => { if (step.Done > 0) stop.Cancel(); }), stop.Token);
        Assert.NotEmpty(trained.Model.Ask("the"));
        var again = TextWriterModel.Train(Story(), WriterSize.All[2], TimeSpan.FromSeconds(20), previous: (TextWriterModel)trained.Model, mostRounds: 2);
        Assert.Equal(WriterSize.All[0].Width, ((TextWriterModel)again.Model).Width);
        Assert.Throws<InvalidDataException>(() => TextWriterModel.Train("short", WriterSize.All[0], TimeSpan.FromSeconds(1)));
    }

    [Fact]
    public async Task Sorter_LearnsIsSavedExportedAndKeepsItsVersions()
    {
        var trained = TextSorterModel.Train(Messages(), 20);
        Assert.True(trained.Score >= 0.8, trained.Quality);
        var card = _store.Save(new CreationCard { Name = "MessageSorter", Purpose = "Sorts | messages" }, trained, "messages.csv");
        Assert.Equal("support", await _runner.AskAsync(_store, card, "my keyboard does not work"));
        Assert.Contains(" %", await _runner.AskAsync(_store, card, "my keyboard", explain: true));
        foreach (var question in new[] { "my invoice is wrong", "help me with the printer" })
        {
            Assert.Equal(await _runner.AskAsync(_store, card, question), await _onnx.AskAsync(_store.OnnxPath(card.Name), question));
        }

        // New examples add a category, and the previous ones are not forgotten.
        var more = TextSorterModel.Train(
            Enumerable.Range(0, 10).Select(i => new Labeled($"a holiday at the beach number {i}", "travel")), 20, previous: (TextSorterModel)_store.Load(card));
        card = _store.Save(card, more, "travel.csv");
        Assert.Equal((2, 2), (card.Version, card.Versions.Count));
        Assert.Equal("travel", await _runner.AskAsync(_store, card, "a holiday at the beach"));
        Assert.Equal("accounts", await _runner.AskAsync(_store, card, "my invoice is wrong"));
        var page = File.ReadAllText(Path.Combine(_root, "MessageSorter", "README.md"));
        Assert.Contains("travel.csv", page);
        Assert.Contains("POST http://127.0.0.1:5090/models/MessageSorter", page);
        Assert.Throws<InvalidDataException>(() => _store.SaveSpecialist(new CreationCard { Name = "messagesorter", Engine = "llama3.2" }));
    }

    [Fact]
    public async Task Answers_GiveTheNearestQuestionOrSayThatTheyDoNotKnow()
    {
        Labeled[] known =
        [
            new("What are your opening hours?", "From 9 to 17."), new("Where is the office?", "In Geneva."), new("How do I reset my password?", "Click Forgotten."),
            new("Can I pay by card?", "Yes."), new("Do you deliver abroad?", "In Europe."), new("How long does the delivery take?", "Three days.")
        ];
        var card = _store.Save(new CreationCard { Name = "Help" }, AnswerModel.Train(known), "help.csv");
        Assert.Equal("Click Forgotten.", await _runner.AskAsync(_store, card, "how can I reset the password"));
        Assert.Equal(AnswerModel.Unknown, await _runner.AskAsync(_store, card, "tell me about volcanoes"));
        Assert.False(File.Exists(_store.OnnxPath("Help")));
    }

    [Fact]
    public async Task Numbers_ArePredictedAlsoByTheOnnxFile()
    {
        var path = Path.Combine(_root, "homes.csv");
        Directory.CreateDirectory(_root);
        var random = new Random(3);
        File.WriteAllLines(path, ["Surface;Place;Price", .. Enumerable.Range(0, 400).Select(_ =>
        {
            var (surface, town) = (random.Next(20, 200), random.Next(2));
            return $"{surface};{(town == 1 ? "town" : "village")};{surface * 1000 + town * 50000}";
        })]);
        var trained = NumberModel.Train(DataTable.Read(path), "price", 300);
        Assert.True(trained.Score > 0.85, trained.Quality);
        var card = _store.Save(new CreationCard { Name = "Prices" }, trained, "homes.csv");
        foreach (var question in new[] { "Surface = 100; Place = town", "surface=60", "Place: village; Surface: 170,5" })
        {
            var own = double.Parse(await _runner.AskAsync(_store, card, question), CultureInfo.InvariantCulture);
            var other = double.Parse(await _onnx.AskAsync(_store.OnnxPath("Prices"), question), CultureInfo.InvariantCulture);
            Assert.InRange(other, own - 1, own + 1);
        }

        Assert.InRange(double.Parse(await _runner.AskAsync(_store, card, "Surface = 100; Place = town"), CultureInfo.InvariantCulture), 135_000, 165_000);
        await Assert.ThrowsAsync<InvalidDataException>(() => _runner.AskAsync(_store, card, "Colour = red"));
    }

    [Fact]
    public async Task Groups_AreFoundWithoutCategories()
    {
        var trained = GroupModel.Train(Messages().Select(m => m.Text), 4);
        Assert.Equal(4, ((GroupModel)trained.Model).Names.Distinct().Count());
        var card = _store.Save(new CreationCard { Name = "Subjects" }, trained, "texts.csv");
        foreach (var question in new[] { "the printer stopped", "my invoice is missing" })
        {
            Assert.Equal(await _runner.AskAsync(_store, card, question), await _onnx.AskAsync(_store.OnnxPath("Subjects"), question));
        }
    }

    [Fact]
    public async Task CombinedModel_ChoosesItsWayAndCannotAskItself()
    {
        _store.Save(new CreationCard { Name = "Sorter" }, TextSorterModel.Train(Messages(), 20), "messages.csv");
        _store.SaveSpecialist(new CreationCard { Name = "Technician", Engine = "llama3.2", Role = "You repair computers.", Examples = [new("a", "b")] });
        CombinedBox[] boxes =
        [
            new("Start", CombinedModel.Start), new("Sorter", CombinedModel.Model, "Sorter"),
            new("Technician", CombinedModel.Model, "Technician", "{Sorter}: {question}"), new("Answer", CombinedModel.Answer)
        ];
        CombinedLink[] links = [new("Start", "Sorter"), new("Sorter", "Technician", "support"), new("Sorter", "Answer", "other"), new("Technician", "Answer")];
        var card = _store.SaveCombined(new CreationCard { Name = "Desk", Boxes = boxes, Links = links });
        var steps = new List<string>();
        Assert.Equal("[You repair computers.|2|support: my keyboard is broken]",
            await _runner.AskAsync(_store, card, "my keyboard is broken", progress: new Now<(string Box, string Answer)>(s => steps.Add(s.Box))));
        Assert.Equal(["Sorter", "Technician", "Answer"], steps);
        Assert.Equal("accounts", await _runner.AskAsync(_store, card, "the invoice is wrong"));

        // Around in circles, directly or through another model.
        Assert.Throws<InvalidDataException>(() => _store.SaveCombined(card with { Boxes = [boxes[0], new("Me", CombinedModel.Model, "Desk"), boxes[3]], Links = [new("Start", "Me"), new("Me", "Answer")] }));
        _store.SaveCombined(card with { Name = "Outer", Versions = [], Boxes = [boxes[0], new("Me", CombinedModel.Model, "Desk"), boxes[3]], Links = [new("Start", "Me"), new("Me", "Answer")] });
        Assert.Throws<InvalidDataException>(() => _store.SaveCombined(card with { Boxes = [boxes[0], new("Me", CombinedModel.Model, "Outer"), boxes[3]], Links = [new("Start", "Me"), new("Me", "Answer")] }));
        Assert.Throws<InvalidDataException>(() => new CombinedModel(boxes, [new("Start", "Sorter"), new("Sorter", "Technician"), new("Technician", "Sorter")]));

        Assert.Throws<InvalidOperationException>(() => _store.Delete("Sorter"));
        File.WriteAllText(Path.Combine(_root, "Outer", "mine.txt"), "note");
        _store.Delete("Outer");
        _store.Delete("Desk");
        _store.Delete("Sorter");
        Assert.Equal("Technician", Assert.Single(_store.List()).Name);
        Assert.True(File.Exists(Path.Combine(_root, "Outer", "mine.txt")));
        Assert.False(Directory.Exists(Path.Combine(_root, "Sorter")));
    }

    [Fact]
    public async Task Vote_KeepsTheMostFrequentAnswer()
    {
        var model = new CombinedModel(
            [new("Start", CombinedModel.Start), new("A", CombinedModel.Model, "1"), new("B", CombinedModel.Model, "2"), new("C", CombinedModel.Model, "1"), new("Vote", CombinedModel.Vote), new("Answer", CombinedModel.Answer)],
            [new("Start", "A"), new("Start", "B"), new("Start", "C"), new("A", "Vote"), new("B", "Vote"), new("C", "Vote"), new("Vote", "Answer")]);
        Assert.Equal("1", await model.RunAsync("?", (name, _, _) => Task.FromResult(name)));
    }

    [Fact]
    public async Task ExistingOnnxModel_IsDescribedAndRunsWithNumbers()
    {
        // A file without the notes of this program, as another program would write it.
        var file = new OnnxFile();
        var first = file.Input("x", OnnxFile.Float, "rows", 2);
        file.Node("MatMul", [first, file.Weights("w", [2, 3], 2, 1)], "y", string.Empty);
        file.Output("y", OnnxFile.Float, "rows", 1);
        Directory.CreateDirectory(_root);
        var path = Path.Combine(_root, "other.onnx");
        File.WriteAllBytes(path, file.ToBytes("other"));

        var about = await _onnx.DescribeAsync(path);
        Assert.False(about.ReadsText);
        Assert.Equal("x", Assert.Single(about.Inputs).Name);
        var card = _store.SaveOnnx(new CreationCard { Name = "Other" }, path, "x > y");
        Assert.Equal("y: 8, 18", await _runner.AskAsync(_store, card, "1, 2, 3, 4"));
        Assert.Equal("y: 5", await _runner.AskAsync(_store, card, "x = 1 1"));
        await Assert.ThrowsAsync<InvalidDataException>(() => _runner.AskAsync(_store, card, "1, 2, 3"));
        await Assert.ThrowsAsync<InvalidDataException>(() => _runner.AskAsync(_store, card, "word"));
        File.WriteAllText(path, "nonsense");
        await Assert.ThrowsAsync<InvalidDataException>(() => _onnx.DescribeAsync(path));
        _store.Delete("Other");
    }

    [Fact]
    public async Task Server_AnswersThisComputerOnly()
    {
        _store.Save(new CreationCard { Name = "Sorter" }, TextSorterModel.Train(Messages(), 20), "messages.csv");
        using var server = new CreationServer(_runner);
        var port = FreePort();
        server.Start(_store, port);
        using var http = new HttpClient { BaseAddress = new Uri(server.Address) };
        Assert.Contains("\"Sorter\"", await http.GetStringAsync("/models"));
        var answer = await http.PostAsync("/models/Sorter", new StringContent("""{"question":"my printer is broken"}""", Encoding.UTF8, "application/json"));
        Assert.Contains("\"answer\":\"support\"", await answer.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, (await http.PostAsync("/models/Sorter", new StringContent("""{"question":"x"}"""))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await http.PostAsync("/models/Nobody", new StringContent("""{"question":"x"}""", Encoding.UTF8, "application/json"))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await http.PostAsync("/models/..%2FSorter", new StringContent("""{"question":"x"}""", Encoding.UTF8, "application/json"))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await http.PostAsync("/models/Sorter", new StringContent("nonsense", Encoding.UTF8, "application/json"))).StatusCode);

        server.Stop();
        Assert.False(server.IsRunning);
        await Assert.ThrowsAsync<HttpRequestException>(() => http.GetStringAsync("/models"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("../up")]
    [InlineData("two words")]
    [InlineData("1model")]
    [InlineData("con")]
    public void Name_CannotLeaveTheFolder(string name) =>
        Assert.Throws<InvalidDataException>(() => _store.SaveSpecialist(new CreationCard { Name = name, Engine = "llama3.2" }));

    [Fact]
    public void DamagedFiles_AreRefused()
    {
        Assert.Throws<InvalidDataException>(() => CreatedModel.FromBytes("nonsense"u8.ToArray()));
        Assert.Throws<InvalidDataException>(() => CreatedModel.FromBytes("""{"kind":"sorter","Labels":["a","b"],"Weights":"AAAA","Usual":"AAAA","Examples":[]}"""u8.ToArray()));
        Directory.CreateDirectory(Path.Combine(_root, "Broken"));
        File.WriteAllText(Path.Combine(_root, "Broken", "card.json"), "{}");
        var unreadable = new List<string>();
        Assert.Empty(_store.List(unreadable));
        Assert.Equal(["Broken"], unreadable);
    }

    internal static int FreePort()
    {
        var listener = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private sealed class Now<T>(Action<T> action) : IProgress<T>
    {
        public void Report(T value) => action(value);
    }

    private sealed class Ollama : IOllamaClient
    {
        public Task<OllamaGenerationResult> GenerateAsync(OllamaGenerationRequest request, CancellationToken cancellationToken = default) =>
            Task.FromResult(new OllamaGenerationResult(request.Model, $"[{request.Options?.SystemPrompt}|{request.History?.Count}|{request.Prompt}]", true));

        public Task<IReadOnlyList<OllamaModelInfo>> GetModelsAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public Task<bool> IsRunningAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public Task PullModelAsync(string modelName, IProgress<double>? progress = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public Task ImportModelAsync(string modelName, string filePath, string sha256, CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public Task CreateSpecialistAsync(string modelName, string from, string role, IReadOnlyList<OllamaChatMessage> examples, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }
}
