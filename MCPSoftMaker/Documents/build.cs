#:property PublishAot=false
#:package PdfPig@0.1.16
#:package SkiaSharp@3.119.4
// Writes the PDF guides from their Markdown sources, in C#:
//   dotnet run --file Documents/build.cs                    every language
//   dotnet run --file Documents/build.cs -- en fr           some languages
//   dotnet run --file Documents/build.cs -- folder/fr/A.md  other documents: the folder gives the language, the PDF goes beside the source
// It needs Microsoft Edge, Chrome or Chromium, which draws every writing.
// It reads only the Markdown used here: headings, paragraphs, lists, tables, code blocks, images and captions.
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using SkiaSharp;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Outline;

Dictionary<string, string> contentsNames = new()
{
    ["en"] = "Contents", ["fr"] = "Sommaire", ["de"] = "Inhalt", ["it"] = "Indice", ["es"] = "Índice", ["pt"] = "Índice", ["zh"] = "目录", ["ja"] = "目次", ["ar"] = "المحتويات", ["ru"] = "Содержание", ["hi"] = "विषय-सूची"
};
Dictionary<string, string> fonts = new()
{
    ["zh"] = "\"Microsoft YaHei\", \"Noto Sans CJK SC\", sans-serif", ["ja"] = "\"Yu Gothic\", \"Noto Sans CJK JP\", sans-serif",
    ["ar"] = "\"Segoe UI\", Arial, \"Segoe UI\", Tahoma, \"Noto Sans Arabic\", sans-serif", ["hi"] = "\"Segoe UI\", Arial, \"Nirmala UI\", \"Noto Sans Devanagari\", sans-serif"
};
const string style = """
    @page { size: A4; margin: 20mm 20mm 18mm; @bottom-left { content: "TITLE"; font: 8pt FONT; color: #5B5F5D }
            @bottom-right { content: counter(page); font: 8pt FONT; color: #5B5F5D } }
    * { box-sizing: border-box }
    body { margin: 0; font: 10pt/1.4 FONT; color: #202222; -webkit-print-color-adjust: exact }
    h1 { font-size: 24pt; line-height: 1.25; color: #8C2525; margin: 0 0 10pt }
    h2 { font-size: 16pt; line-height: 1.25; color: #8C2525; margin: 16pt 0 8pt }
    h3 { font-size: 12pt; margin: 10pt 0 5pt }
    h2, h3, .before { break-after: avoid }
    p { margin: 0 0 6pt; orphans: 2; widows: 2 }
    ul, ol { margin: 0 0 8pt; padding-inline-start: 18pt }
    li { margin-bottom: 3pt } li::marker { color: #8C2525 }
    a { color: #1F5FA0; text-decoration: none }
    code { font-family: Consolas, "DejaVu Sans Mono", monospace; font-size: 0.93em; overflow-wrap: anywhere; unicode-bidi: isolate; direction: ltr }
    pre { font: 8pt/1.4 Consolas, "DejaVu Sans Mono", monospace; background: #F1F1F1; padding: 6pt; margin: 6pt 0 12pt; white-space: pre-wrap;
          overflow-wrap: anywhere; direction: ltr; text-align: left; break-inside: avoid }
    table { border-collapse: collapse; margin: 4pt 0 12pt; font-size: 8.5pt; line-height: 1.3 }
    th, td { border: 0.5pt solid #D0D2D1; padding: 4pt 6pt; text-align: start; vertical-align: top }
    th { background: #3F4E49; color: white } tr { break-inside: avoid } tr:nth-child(even) td { background: #F7F7F7 }
    figure { margin: 4pt 0 10pt; break-inside: avoid; text-align: center } img { width: 100% }
    figcaption { font-size: 8.5pt; color: #5B5F5D; margin-top: 3pt }
    nav { break-before: page; break-after: page } nav a { display: flex; color: inherit; margin-bottom: 3pt }
    nav i { flex: 1; border-bottom: 1px dotted #A0A4A2; margin: 0 5pt 3pt }
    blockquote { margin: 0 0 8pt; color: #5B5F5D; font-size: 9pt }
    """;

var here = Folder();
var program = Browser();
var pictures = Directory.CreateTempSubdirectory("guide-images-").FullName;
ConcurrentDictionary<string, Lazy<string>> small = new();
var isOther = args.Any(a => a.EndsWith(".md"));
var jobs = isOther ? args.Select(Other).ToArray() : [.. (args.Length > 0 ? args : [.. contentsNames.Keys]).SelectMany(Guides)];
try
{
    await Parallel.ForEachAsync(jobs, new ParallelOptions { MaxDegreeOfParallelism = 3 }, async (job, _) => Console.WriteLine(await BuildAsync(job)));
}
finally
{
    Directory.Delete(pictures, true);
}

IEnumerable<Job> Guides(string language)
{
    if (!contentsNames.ContainsKey(language)) throw new ArgumentException($"Unknown language: {language}");
    var folder = language == "en" ? here : Path.Combine(here, language);
    foreach (var name in new[] { "Installation", "UserGuide", "Guide" })
        yield return new(language, Path.Combine(folder, name + ".md"), Path.Combine(folder, (name == "Guide" && language == "en" ? "MCPSoftMaker_Guide_EN" : name) + ".pdf"));
}

Job Other(string source)
{
    source = Path.GetFullPath(source);
    var language = Path.GetFileName(Path.GetDirectoryName(source))!.ToLowerInvariant();
    return new(contentsNames.ContainsKey(language) ? language : "en", source, Path.ChangeExtension(source, ".pdf"));
}

static string Browser()
{
    var windows = new[] { "ProgramFiles(x86)", "ProgramFiles", "LOCALAPPDATA" }.Select(Environment.GetEnvironmentVariable).Where(f => !string.IsNullOrEmpty(f))
        .SelectMany(f => new[] { Path.Combine(f!, "Microsoft", "Edge", "Application", "msedge.exe"), Path.Combine(f!, "Google", "Chrome", "Application", "chrome.exe") });
    string[] mac = ["/Applications/Google Chrome.app/Contents/MacOS/Google Chrome", "/Applications/Microsoft Edge.app/Contents/MacOS/Microsoft Edge"];
    var linux = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator).SelectMany(f => new[] { "microsoft-edge", "google-chrome", "chromium", "chromium-browser" }.Select(n => Path.Combine(f, n)));
    return windows.Concat(mac).Concat(linux).FirstOrDefault(File.Exists) ?? throw new InvalidOperationException("Microsoft Edge, Chrome or Chromium was not found.");
}

static string Escape(string text, bool quotes = true)
{
    text = text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
    return quotes ? text.Replace("\"", "&quot;").Replace("'", "&#x27;") : text;
}

// Bold, code, line breaks and links. A link to another file keeps only its text.
static string Rich(string text)
{
    var parts = Regex.Split(text, "(`[^`]+`)");
    for (var i = 0; i < parts.Length; i++)
    {
        var part = parts[i];
        if (part.StartsWith('`') && part.Length > 2)
        {
            parts[i] = $"<code>{Escape(part[1..^1]).Replace("\\|", "|")}</code>";
            continue;
        }
        part = Escape(part, false).Replace("&lt;br&gt;", "<br>").Replace("\\|", "|");
        part = Regex.Replace(part, @"\*\*(.+?)\*\*", "<b>$1</b>");
        part = Regex.Replace(part, @"\[([^\]]+)\]\((https?://[^)]+)\)", "<a href=\"$2\">$1</a>");
        part = Regex.Replace(part, @"\[([^\]]+)\]\([^)]+\)", "<b>$1</b>");
        parts[i] = Regex.Replace(part, @"(?<![""\w>])(https?://[\w./-]+\w)", "<a href=\"$1\">$1</a>");
    }
    // Bold around code is opened and closed in two different parts.
    return Regex.Replace(string.Concat(parts), @"\*\*(.+?)\*\*", "<b>$1</b>");
}

static string Plain(string html) => WebUtility.HtmlDecode(Regex.Replace(html, "<[^>]+>", ""));

// The picture of a page is smaller than the one of the web, and drawn once for all the documents that show it.
string Small(string path) => small.GetOrAdd(path, _ => new(() =>
{
    var target = Path.Combine(pictures, Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(path)))[..16] + ".jpg");
    using var source = SKBitmap.Decode(path) ?? throw new InvalidOperationException($"This image cannot be read: {path}");
    var width = Math.Min(source.Width, 1300);
    using var surface = SKSurface.Create(new SKImageInfo(width, source.Height * width / source.Width));
    surface.Canvas.Clear(SKColors.White);
    using var image = SKImage.FromBitmap(source);
    surface.Canvas.DrawImage(image, new SKRect(0, 0, width, source.Height * width / source.Width), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
    using var drawn = surface.Snapshot();
    using var data = drawn.Encode(SKEncodedImageFormat.Jpeg, 82);
    using var file = File.Create(target);
    data.SaveTo(file);
    return new Uri(target).AbsoluteUri;
})).Value;

// The body of the guide, its title and its chapters.
(string Body, string Title, List<string> Chapters) Read(string source)
{
    var text = Regex.Replace(File.ReadAllText(source).Replace("\r\n", "\n"), "^</?div.*>$", "", RegexOptions.Multiline);
    // The choice of the language is for the web pages only.
    var lines = text.Split('\n').Where(l => !(l.Contains(" | ") && l.Contains("**") && Regex.Count(l, @"\]\(") == contentsNames.Count - 1)).ToArray();
    List<string> output = [], chapters = [];
    var (title, i) = ("", 0);
    while (i < lines.Length)
    {
        var line = lines[i];
        if (string.IsNullOrWhiteSpace(line)) i++;
        else if (line.StartsWith('#'))
        {
            var level = line.Length - line.TrimStart('#').Length;
            var html = Rich(line.TrimStart('#', ' '));
            if (level == 1) title = Plain(html);
            else if (level == 2)
            {
                chapters.Add(html);
                html = $"<span id=\"c{chapters.Count}\">{html}</span>";
            }
            output.Add((level == 2 && chapters.Count == 1 ? "<!--contents-->" : "") + $"<h{level}>{html}</h{level}>");
            i++;
        }
        else if (line.StartsWith("```"))
        {
            i++;
            output.Add($"<pre>{Escape(string.Join('\n', Block(l => !l.StartsWith("```"))))}</pre>");
            i++;
        }
        else if (line.StartsWith("> ")) output.Add($"<blockquote>{Rich(string.Join(' ', Block(l => l.StartsWith("> ")).Select(l => l[2..])))}</blockquote>");
        else if (line.StartsWith('|'))
        {
            var rows = Block(l => l.StartsWith('|')).Where(l => !Regex.IsMatch(l, @"^\|[ |:-]+\|$")).Select(l => Regex.Split(l.Trim()[1..^1], @"(?<!\\)\|").Select(c => Rich(c.Trim())).ToArray()).ToArray();
            output.Add($"<table><thead><tr>{string.Concat(rows[0].Select(c => $"<th>{c}</th>"))}</tr></thead><tbody>{string.Concat(rows.Skip(1).Select(r => $"<tr>{string.Concat(r.Select(c => $"<td>{c}</td>"))}</tr>"))}</tbody></table>");
        }
        else if (Regex.Match(line, @"^!\[([^\]]*)\]\(([^)]+)\)") is { Success: true } picture)
        {
            var address = Small(Path.GetFullPath(Path.Combine(Path.GetDirectoryName(source)!, picture.Groups[2].Value)));
            i++;
            while (i < lines.Length && string.IsNullOrWhiteSpace(lines[i])) i++;
            var caption = i < lines.Length && Regex.IsMatch(lines[i], @"^\*[^*].*\*$") ? $"<figcaption>{Rich(lines[i++].Trim('*'))}</figcaption>" : "";
            output.Add($"<figure><img src=\"{address}\" alt=\"{Escape(picture.Groups[1].Value)}\">{caption}</figure>");
        }
        else if (IsItem(line))
        {
            var tag = line[0] == '-' ? "ul" : "ol";
            output.Add($"<{tag}>{string.Concat(Block(IsItem).Select(l => $"<li>{Rich(Regex.Replace(l, "^(- |[0-9]+[.] )", ""))}</li>"))}</{tag}>");
        }
        else
        {
            var html = Rich(string.Join(' ', Block(l => !string.IsNullOrWhiteSpace(l) && !Regex.IsMatch(l, @"^(#|\||- |\d+\. |```|!\[)"))));
            output.Add($"<p{(Plain(html)[^1] is ':' or '：' ? " class=before" : "")}>{html}</p>");
        }
    }
    return (string.Join('\n', output), title, chapters);

    static bool IsItem(string line) => Regex.IsMatch(line, @"^(- |\d+\. )");

    string[] Block(Func<string, bool> test)
    {
        var start = i;
        while (i < lines.Length && test(lines[i])) i++;
        return lines[start..i];
    }
}

async Task<string> BuildAsync(Job job)
{
    var (body, title, chapters) = Read(job.Source);
    var look = style.Replace("TITLE", title.Replace("\"", "")).Replace("FONT", fonts.GetValueOrDefault(job.Language, "\"Segoe UI\", Arial, sans-serif"));
    var pages = new string[chapters.Count];
    var work = Directory.CreateTempSubdirectory("guide-").FullName;
    var (page, pdf, count) = (Path.Combine(work, "guide.html"), Path.Combine(work, "guide.pdf"), 0);
    try
    {
        // The first time finds the pages of the chapters, the second one writes them in the contents.
        for (var turn = 0; turn < 2; turn++)
        {
            var links = string.Concat(chapters.Select((chapter, n) => $"<a href=\"#c{n + 1}\"><span>{chapter}</span><i></i><span>{pages[n]}</span></a>"));
            await File.WriteAllTextAsync(page, $"<!DOCTYPE html><html lang=\"{job.Language}\" dir=\"{(job.Language == "ar" ? "rtl" : "ltr")}\"><head><meta charset=\"utf-8\"><title>{Escape(title)}</title><style>{look}</style></head><body>"
                + body.Replace("<!--contents-->", $"<nav><h2>{contentsNames[job.Language]}</h2>{links}</nav>") + "</body></html>");
            using var process = Process.Start(new ProcessStartInfo(program, ["--headless", "--disable-gpu", "--no-first-run", $"--user-data-dir={Path.Combine(work, "profile")}", "--no-pdf-header-footer",
                "--generate-pdf-document-outline", $"--print-to-pdf={pdf}", new Uri(page).AbsoluteUri]) { RedirectStandardOutput = true, RedirectStandardError = true })!;
            var (told, errors) = (process.StandardOutput.ReadToEndAsync(), process.StandardError.ReadToEndAsync());
            try
            {
                await process.WaitForExitAsync().WaitAsync(TimeSpan.FromMinutes(3));
            }
            finally
            {
                if (!process.HasExited) process.Kill(true);
            }
            if (process.ExitCode != 0 || !File.Exists(pdf)) throw new InvalidOperationException($"{job.Source}: the browser stopped with the code {process.ExitCode}.\n{await told}\n{await errors}");
            using var document = PdfDocument.Open(pdf);
            count = document.NumberOfPages;
            var places = document.TryGetBookmarks(out var bookmarks) ? bookmarks.Roots.SelectMany(r => r.Children).ToArray() is { Length: > 0 } inside ? inside : [.. bookmarks.Roots] : [];
            // The contents are the first heading of this level.
            if (places.Length != chapters.Count + 1) throw new InvalidOperationException($"{job.Source}: {places.Length} headings in the PDF, {chapters.Count} chapters");
            pages = [.. places.Skip(1).Select(p => p is DocumentBookmarkNode at ? $"{at.PageNumber}" : throw new InvalidOperationException($"{job.Source}: a chapter has no page"))];
        }
        // An antivirus or the search of Windows can hold a file for a moment.
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                File.Move(pdf, job.Target, true);
                break;
            }
            catch (Exception exception) when (attempt < 20 && (exception is IOException or UnauthorizedAccessException))
            {
                await Task.Delay(500);
            }
        }
    }
    finally
    {
        try
        {
            Directory.Delete(work, true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // The browser still closes its files: the temporary folder is cleaned later.
        }
    }
    return $"{Path.GetRelativePath(isOther ? Environment.CurrentDirectory : here, job.Target)}: {count} pages, {new FileInfo(job.Target).Length / 1024} KB";
}

static string Folder([CallerFilePath] string file = "") => Path.GetDirectoryName(file)!;

internal sealed record Job(string Language, string Source, string Target);
