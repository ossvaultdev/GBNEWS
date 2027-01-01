using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using GBNews_PRJ1.Tables;
using OmniAI.Core.Creation;
using OmniAI.Core.Domain;
using OmniAI.Core.DTOs;
using OmniAI.Core.Interfaces;
using static GBNews_PRJ1.Localization.UiText;

namespace GBNews_PRJ1.Ai;

/// <summary>What the assistant of the Transformation page asks.</summary>
/// <param name="Models">"own:Name", "ollama:name" or "server:name": one or several.</param>
/// <param name="Instruction">For the language models. {Field} is replaced by the value of the row.</param>
/// <param name="NewFields">One name, or several separated by commas for a language model.</param>
/// <param name="Replace">The answer replaces the first chosen field.</param>
/// <param name="Rows">The first rows only; 0 for all of them.</param>
public sealed record AiRequest(
    IReadOnlyList<string> Models, IReadOnlyList<string> Fields, string Instruction, string NewFields, bool Replace, bool AsNumber, bool Vote, int Rows);

/// <summary>The columns calculated by the models, before they are written in the table.</summary>
public sealed record AiColumns(IReadOnlyList<string> Names, IReadOnlyList<JsonElement[]> Values, int Rows, int Failures, string? Problem);

/// <summary>Uses the models on the rows of a table.</summary>
public static partial class TableAi
{
    private const int LongestAnswer = 2000;

    private sealed record Worker(IReadOnlyList<string> Columns, bool GivesNumbers, Func<Dictionary<string, JsonElement>, CancellationToken, Task<IReadOnlyList<string?>>> Ask);

    /// <summary>Calculates the columns without changing the table.</summary>
    public static async Task<AiColumns> CalculateAsync(
        AiWorkshop workshop, string userId, WorkTable table, AiRequest request, AiJob job, CancellationToken token)
    {
        var fields = request.Fields.Where(table.HasColumn).Distinct().ToArray();
        if (request.Models.Count == 0) throw new TableException(T("Choose at least one model."));
        if (request.Replace && (request.Models.Count > 1 || fields.Length == 0))
        {
            throw new TableException(T("To replace a field, choose one model and the field."));
        }
        var limit = request.Rows > 0 ? Math.Min(request.Rows, table.Rows.Count) : table.Rows.Count;
        if (limit == 0) throw new TableException(T("This table has no row."));

        var names = new List<string>();
        var values = new List<JsonElement[]>();
        var answers = new List<string?[]>();
        var (failures, problem) = (0, (string?)null);
        for (var index = 0; index < request.Models.Count; index++)
        {
            var key = request.Models[index];
            var shortName = ShortName(key);
            var worker = await WorkerAsync(workshop, userId, key, shortName, table, fields, request, token);
            var columns = worker.Columns.Select(_ => new JsonElement[limit]).ToArray();
            var first = new string?[limit];
            var known = new Dictionary<string, IReadOnlyList<string?>>(StringComparer.Ordinal);
            var inARow = 0;
            for (var row = 0; row < limit; row++)
            {
                token.ThrowIfCancellationRequested();
                job.Progress = (index + (double)row / limit) / request.Models.Count;
                job.Step = F("{0}: row {1} of {2}", shortName, row + 1, limit);
                IReadOnlyList<string?> answer;
                try
                {
                    // The same row is asked only once.
                    var question = string.Join('\u001f', table.Columns.Select(x => WorkTable.Text(table.Rows[row], x)));
                    if (!known.TryGetValue(question, out answer!)) known[question] = answer = await worker.Ask(table.Rows[row], token);
                    inARow = 0;
                }
                catch (Exception exception) when (exception is InvalidDataException or HttpRequestException { StatusCode: not null } || (exception is TaskCanceledException && !token.IsCancellationRequested))
                {
                    failures++;
                    problem ??= F("row {0}: {1}", row + 1, AiJobs.Explain(exception));
                    // A model that refuses every row is stopped early.
                    if (++inARow == 5 && row == 4 || limit <= 5 && inARow == limit) throw new TableException(AiJobs.Explain(exception));
                    answer = [];
                }
                for (var column = 0; column < columns.Length; column++)
                {
                    columns[column][row] = Value(answer.ElementAtOrDefault(column), worker.GivesNumbers || request.AsNumber);
                }
                first[row] = columns[0][row].ValueKind == JsonValueKind.Null ? null : columns[0][row].ToString();
            }
            answers.Add(first);
            values.AddRange(columns);
            names.AddRange(worker.Columns);
        }

        if (request.Vote && request.Models.Count > 1)
        {
            names.Add(FirstName(request.NewFields, "AI") + "_VOTE");
            values.Add(Enumerable.Range(0, limit).Select(row => Value(Vote(answers.Select(x => x[row])), request.AsNumber)).ToArray());
        }
        return new AiColumns(FreeNames(table, names, request.Replace ? fields[0] : null), values, limit, failures, problem);
    }

    /// <summary>Writes the columns. The rows that were not calculated keep their value, or stay empty.</summary>
    public static void Write(WorkTable table, AiColumns columns)
    {
        for (var column = 0; column < columns.Names.Count; column++)
        {
            table.AddColumn(columns.Names[column]);
            for (var row = 0; row < columns.Rows; row++) table.Rows[row][columns.Names[column]] = columns.Values[column][row];
        }
    }

    /// <summary>The answer given by most models; the first model decides between equals.</summary>
    public static string? Vote(IEnumerable<string?> answers) => answers
        .Where(x => !string.IsNullOrWhiteSpace(x))
        .GroupBy(x => x!.Trim(), StringComparer.OrdinalIgnoreCase)
        .MaxBy(x => x.Count())?.Key;

    public static string ShortName(string key) => key[(key.IndexOf(':') + 1)..];

    private static string FirstName(string names, string other) => Names(names).FirstOrDefault() ?? other;

    private static string[] Names(string names) => names.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

    // A name that exists already gets a number: an assistant must never overwrite a column by surprise.
    private static List<string> FreeNames(WorkTable table, List<string> names, string? replaced)
    {
        var used = new HashSet<string>(table.Columns, StringComparer.OrdinalIgnoreCase);
        return names.Select((name, index) =>
        {
            if (index == 0 && replaced is not null) return replaced;
            name = name.Length > TableFunctions.NameLimit - 4 ? name[..(TableFunctions.NameLimit - 4)] : name;
            var free = name;
            for (var number = 2; !used.Add(free); number++) free = $"{name}_{number}";
            return free;
        }).ToList();
    }

    private static async Task<Worker> WorkerAsync(
        AiWorkshop workshop, string userId, string key, string shortName, WorkTable table, string[] fields, AiRequest request, CancellationToken token)
    {
        // With several models, each column also holds the name of its model.
        var name = FirstName(request.NewFields, request.Models.Count > 1 ? "AI" : shortName) + (request.Models.Count > 1 ? "_" + shortName : string.Empty);
        if (key.StartsWith(AiWorkshop.OwnPrefix, StringComparison.Ordinal))
        {
            var store = workshop.Store(userId);
            var card = store.Find(shortName);
            switch (card.Kind)
            {
                case CreationKind.Specialist:
                    RequireFields(fields);
                    var engine = card.Engine.StartsWith(AiWorkshop.ServerPrefix, StringComparison.Ordinal) ? card.Engine : AiWorkshop.OllamaPrefix + card.Engine;
                    var history = card.Examples.SelectMany(x => new[] { new OllamaChatMessage("user", x.Text), new OllamaChatMessage("assistant", x.Label) }).ToArray();
                    return new Worker([name], false, async (row, stop) =>
                        [Clean(await ChatAsync(workshop, userId, engine, RowText(row, fields), card.Role, history, stop))]);
                case CreationKind.Onnx:
                    return await OnnxAsync(workshop.Onnx, store.OnnxPath(card.Name), name, fields, token);
                case CreationKind.Combined:
                    throw new TableException(T("A combined model is used in OmniAI Studio only."));
                default:
                    var model = store.Load(card);
                    if (model is NumberModel numbers)
                    {
                        var missing = numbers.Inputs.Select(x => x.Column).Distinct().Where(x => !table.Columns.Contains(x, StringComparer.OrdinalIgnoreCase)).ToArray();
                        if (missing.Length == numbers.Inputs.Select(x => x.Column).Distinct().Count())
                        {
                            throw new TableException(F("This model needs these fields: {0}", string.Join(", ", missing)));
                        }
                        return new Worker([name], true, (row, _) =>
                        {
                            var known = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                            foreach (var column in table.Columns) known.TryAdd(column, WorkTable.Text(row, column));
                            return Answer(numbers.Predict(numbers.Inputs, known).ToString("0.######", CultureInfo.InvariantCulture));
                        });
                    }
                    RequireFields(fields);
                    return new Worker([name], false, (row, _) => RowText(row, fields) is { Length: > 0 } text ? Answer(model.Ask(text)) : Answer(null));
            }
        }

        // A language model, with the instruction of the user.
        if (string.IsNullOrWhiteSpace(request.Instruction)) throw new TableException(T("Write the instruction for the language model."));
        var wanted = Names(request.NewFields);
        if (request.Replace || wanted.Length < 2)
        {
            return new Worker([name], false, async (row, stop) =>
                [Clean(await ChatAsync(workshop, userId, key, Prompt(request.Instruction, row, table.Columns, fields), OneAnswer, [], stop))]);
        }
        return new Worker(
            wanted.Select(x => request.Models.Count > 1 ? $"{x}_{shortName}" : x).ToArray(), false, async (row, stop) =>
                ReadObject(await ChatAsync(workshop, userId, key, Prompt(request.Instruction, row, table.Columns, fields),
                    $"{OneAnswer} Answer with one JSON object that has exactly these keys: {JsonSerializer.Serialize(wanted)}.", [], stop), wanted));

        static Task<IReadOnlyList<string?>> Answer(string? text) => Task.FromResult<IReadOnlyList<string?>>([text]);
    }

    private const string OneAnswer =
        "You process one row of a table. Answer with the result only: no explanation, no quotation marks, no Markdown. When the answer is not in the data, answer with an empty text.";

    private static void RequireFields(string[] fields)
    {
        if (fields.Length == 0) throw new TableException(T("Choose at least one field for the model to read."));
    }

    private static async Task<string> ChatAsync(
        AiWorkshop workshop, string userId, string key, string prompt, string role, OllamaChatMessage[] history, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(prompt)) return string.Empty;
        IChatClient client = key.StartsWith(AiWorkshop.OllamaPrefix, StringComparison.Ordinal)
            ? workshop.Ollama()
            : key.StartsWith(AiWorkshop.ServerPrefix, StringComparison.Ordinal)
                ? workshop.ServerClient(userId) ?? throw new TableException(T("The other server is not set: enter its address in AI MODELS."))
                : throw new TableException(T("Choose at least one model."));
        // The same row must give the same answer.
        var answer = await client.GenerateAsync(
            new OllamaGenerationRequest(ShortName(key), prompt, null, history, new ChatOptions(role, Temperature: 0, MaximumTokens: 800)), token);
        return answer.Response;
    }

    /// <summary>Puts the values of the row in the instruction. Without any {Field}, the chosen fields follow it.</summary>
    public static string Prompt(string instruction, Dictionary<string, JsonElement> row, IReadOnlyList<string> columns, IReadOnlyList<string> fields)
    {
        var used = false;
        var text = Braces().Replace(instruction, match =>
        {
            var column = columns.FirstOrDefault(x => x.Equals(match.Groups[1].Value.Trim(), StringComparison.OrdinalIgnoreCase));
            if (column is null) return match.Value;
            used = true;
            return WorkTable.Text(row, column);
        });
        return used ? text : $"{text.Trim()}\n\n{string.Join('\n', (fields.Count > 0 ? fields : columns).Select(x => $"{x}: {WorkTable.Text(row, x)}"))}";
    }

    private static string RowText(Dictionary<string, JsonElement> row, string[] fields) =>
        string.Join(' ', fields.Select(x => WorkTable.Text(row, x).Trim()).Where(x => x.Length > 0));

    /// <summary>Removes the reasoning, the quotation marks and the code marks that some models add.</summary>
    public static string? Clean(string answer)
    {
        var text = Thinking().Replace(answer, string.Empty).Trim();
        if (Fence().Match(text) is { Success: true } fence) text = fence.Groups[1].Value.Trim();
        if (text.Length > 1 && (text[0], text[^1]) is ('"', '"') or ('“', '”') or ('«', '»')) text = text[1..^1].Trim();
        return text.Length == 0 ? null : text.Length > LongestAnswer ? text[..LongestAnswer] : text;
    }

    /// <summary>Reads the JSON object of an answer, even when the model writes a sentence around it.</summary>
    public static IReadOnlyList<string?> ReadObject(string answer, IReadOnlyList<string> keys)
    {
        var text = Thinking().Replace(answer, string.Empty);
        var (start, end) = (text.IndexOf('{'), text.LastIndexOf('}'));
        try
        {
            if (start < 0 || end < start) throw new JsonException();
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var property in JsonElement.Parse(text[start..(end + 1)]).EnumerateObject()) values[property.Name] = property.Value.ToString();
            return keys.Select(key => values.TryGetValue(key, out var value) ? Clean(value) : null).ToArray();
        }
        catch (JsonException)
        {
            throw new InvalidDataException(F("The model did not give the expected fields: {0}", Clean(answer) is { } shown ? shown[..Math.Min(shown.Length, 120)] : "…"));
        }
    }

    private static async Task<Worker> OnnxAsync(IOnnxInferenceEngine engine, string path, string name, string[] fields, CancellationToken token)
    {
        var info = await engine.DescribeAsync(path, token);
        RequireFields(fields);
        // A model made by OmniAI Studio says what it receives.
        if (info.ReadsText)
        {
            var readsNumbers = info.Inputs[0].Name == OnnxExport.Values;
            return new Worker([name], readsNumbers, async (row, stop) =>
            {
                var question = readsNumbers ? string.Join("; ", fields.Select(x => $"{x} = {OneLine(WorkTable.Text(row, x))}")) : RowText(row, fields);
                return question.Length == 0 ? [null] : [await engine.AskAsync(path, question, stop)];
            });
        }

        if (info.Inputs.Count > 1 && info.Inputs.Count != fields.Length)
        {
            throw new TableException(F("This model has {0} inputs ({1}): choose as many fields, in the same order.", info.Inputs.Count, string.Join(", ", info.Inputs.Select(x => x.Name))));
        }
        var shown = info.Outputs.Index().Where(x => x.Item.Type is "Float" or "Double" or "Int64" or "Int32" or "Boolean" or "Bool" or "String").ToArray();
        if (shown.Length == 0) throw new TableException(T("This model gives no value that a table can hold."));
        var columns = shown.Select((x, place) => place == 0 ? name : $"{name}_{x.Item.Name}").ToArray();
        return new Worker(columns, false, async (row, stop) =>
        {
            var texts = fields.Select(x => WorkTable.Text(row, x).Trim()).ToArray();
            var question = info.Inputs.Count == 1
                ? info.Inputs[0].Type == "String" ? $"{info.Inputs[0].Name} = {OneLine(string.Join(' ', texts))}" : string.Join(", ", texts.Select(Number))
                : string.Join("; ", info.Inputs.Zip(texts, (input, text) => $"{input.Name} = {(input.Type == "String" ? OneLine(text) : Number(text))}"));
            var lines = (await engine.AskAsync(path, question, stop)).Split('\n');
            return shown.Select(x => lines[x.Index][(x.Item.Name.Length + 2)..]).ToArray();
        });

        static string OneLine(string text) => text.ReplaceLineEndings(" ").Replace(';', ',');
        static string Number(string text) => text.ToLowerInvariant() is "true" ? "1" : text.ToLowerInvariant() is "false" ? "0"
            : TableFunctions.TryNumber(text, out var number) ? number.ToString("R", CultureInfo.InvariantCulture)
            : throw new InvalidDataException(F("“{0}” is not a number, and this model only reads numbers.", text));
    }

    private static JsonElement Value(string? text, bool asNumber)
    {
        if (string.IsNullOrWhiteSpace(text)) return WorkTable.Null;
        if (!asNumber) return TableFunctions.TryNumber(text, out var plain) && PlainNumber().IsMatch(text) ? JsonSerializer.SerializeToElement(plain) : JsonSerializer.SerializeToElement(text);
        // "about 12.5 kg" gives 12.5.
        return FirstNumber().Match(text) is { Success: true } found && TableFunctions.TryNumber(found.Value.Replace(',', '.'), out var number)
            ? JsonSerializer.SerializeToElement(number)
            : WorkTable.Null;
    }

    // --- The datasets ---

    /// <summary>A cell read from a file: a number when it is written like one, otherwise a text.</summary>
    public static JsonElement Cell(string text) => Value(text, false);

    /// <summary>Adds a field that says which rows serve to learn, to check and to test. The same table gives the same split.</summary>
    public static void Split(WorkTable table, string field, int validation, int test)
    {
        if (validation < 0 || test < 0 || validation + test is 0 or > 90)
        {
            throw new TableException(T("Validation and test together take from 1 to 90 % of the rows."));
        }
        var order = Enumerable.Range(0, table.Rows.Count).ToArray();
        new Random(7).Shuffle(order);
        var tests = (int)Math.Round(order.Length * test / 100d);
        var validations = (int)Math.Round(order.Length * validation / 100d);
        var target = FreeNames(table, [string.IsNullOrWhiteSpace(field) ? "SPLIT" : field.Trim()], null)[0];
        table.AddColumn(target);
        for (var i = 0; i < order.Length; i++)
        {
            table.Rows[order[i]][target] = JsonSerializer.SerializeToElement(i < tests ? "test" : i < tests + validations ? "validation" : "train");
        }
    }

    /// <summary>Cuts the long texts of a field: one row for each chunk. The other fields are repeated.</summary>
    public static WorkTable Chunk(WorkTable table, string field, int size, int overlap)
    {
        if (!table.HasColumn(field)) throw new TableException(T("Choose a field of the table."));
        if (size < 50 || overlap < 0 || overlap > size / 2)
        {
            throw new TableException(T("A chunk needs at least 50 characters, and the overlap at most half of it."));
        }
        var output = new WorkTable { Name = table.Name };
        foreach (var column in table.Columns) output.AddColumn(column);
        var part = FreeNames(table, ["CHUNK"], null)[0];
        output.AddColumn(part);
        foreach (var row in table.Rows)
        {
            var number = 0;
            foreach (var chunk in TextChunker.Split(WorkTable.Text(row, field), size, overlap))
            {
                if (output.Rows.Count >= TableFunctions.RowLimit) throw new TableException(F("The result exceeds the limit of {0} rows.", TableFunctions.RowLimit));
                output.Rows.Add(new Dictionary<string, JsonElement>(row, StringComparer.Ordinal)
                {
                    [field] = JsonSerializer.SerializeToElement(chunk), [part] = JsonSerializer.SerializeToElement(++number)
                });
            }
        }
        return output;
    }

    /// <summary>Gives a value to the empty cells: a text, or the average of the column.</summary>
    public static int FillEmpty(WorkTable table, string field, string method, string? value)
    {
        if (!table.HasColumn(field)) throw new TableException(T("Choose a field of the table."));
        var texts = table.Rows.Select(row => WorkTable.Text(row, field)).ToArray();
        JsonElement filling;
        if (method == "average")
        {
            var numbers = texts.Where(x => TableFunctions.TryNumber(x, out _)).Select(x => double.Parse(x, CultureInfo.InvariantCulture)).ToArray();
            filling = numbers.Length == 0 ? throw new TableException(T("This field holds no number.")) : JsonSerializer.SerializeToElement(numbers.Average());
        }
        else if (method == "frequent")
        {
            var most = texts.Where(x => !string.IsNullOrWhiteSpace(x)).CountBy(x => x).MaxBy(x => x.Value).Key;
            filling = most is null ? throw new TableException(T("This field is empty.")) : Value(most, false);
        }
        else
        {
            filling = Value(value, false);
            if (filling.ValueKind == JsonValueKind.Null) throw new TableException(T("Enter the value to write."));
        }
        var count = 0;
        for (var row = 0; row < texts.Length; row++)
        {
            if (!string.IsNullOrWhiteSpace(texts[row])) continue;
            table.Rows[row][field] = filling;
            count++;
        }
        return count;
    }

    /// <summary>The table in the form that the training of OmniAI Studio reads.</summary>
    public static DataTable ToTraining(WorkTable table) =>
        new([.. table.Columns], table.Rows.Select(row => table.Columns.Select(column => WorkTable.Text(row, column)).ToArray()).ToArray());

    [GeneratedRegex(@"\{([^{}]+)\}")]
    private static partial Regex Braces();

    [GeneratedRegex(@"<think>.*?(</think>|$)", RegexOptions.Singleline | RegexOptions.IgnoreCase)]
    private static partial Regex Thinking();

    [GeneratedRegex(@"^```\w*\s*\n(.*?)\n?```$", RegexOptions.Singleline)]
    private static partial Regex Fence();

    [GeneratedRegex(@"[-+]?\d+(?:[.,]\d+)?(?:[eE][-+]?\d+)?")]
    private static partial Regex FirstNumber();

    // "007" and "+41" are codes: they stay texts.
    [GeneratedRegex(@"^-?(0|[1-9]\d*)(\.\d+)?([eE][-+]?\d+)?$")]
    private static partial Regex PlainNumber();
}
