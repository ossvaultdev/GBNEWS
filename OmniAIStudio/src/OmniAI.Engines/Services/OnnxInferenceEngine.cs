using System.Globalization;
using System.Text;
using System.Text.Json;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using OmniAI.Core.Creation;
using OmniAI.Core.Interfaces;
using OmniAI.Core.Localization;

namespace OmniAI.Engines.Services;

/// <summary>Runs a .onnx file on the processor. The last model stays open: the next question is answered at once.</summary>
public sealed class OnnxInferenceEngine : IOnnxInferenceEngine, IDisposable
{
    private const int ShownValues = 20;
    private const int WrittenLetters = 300;
    private readonly SemaphoreSlim _one = new(1, 1);
    private InferenceSession? _session;
    private (string Path, DateTime Written) _opened;

    public Task<OnnxModelInfo> DescribeAsync(string modelPath, CancellationToken cancellationToken = default) =>
        UseAsync(modelPath, session => new OnnxModelInfo(
            session.InputMetadata.Select(Describe).ToArray(),
            session.OutputMetadata.Select(Describe).ToArray(),
            session.ModelMetadata.CustomMetadataMap.ContainsKey(OnnxExport.KindNote)), cancellationToken);

    public Task<string> AskAsync(string modelPath, string question, CancellationToken cancellationToken = default) =>
        UseAsync(modelPath, session => Ask(session, question, cancellationToken), cancellationToken);

    public void Dispose()
    {
        _session?.Dispose();
        _one.Dispose();
    }

    private async Task<T> UseAsync<T>(string path, Func<InferenceSession, T> use, CancellationToken cancellationToken)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(UiText.F("The file was not found: {0}", path));
        }

        await _one.WaitAsync(cancellationToken);
        try
        {
            return await Task.Run(() =>
            {
                var wanted = (Path.GetFullPath(path), File.GetLastWriteTimeUtc(path));
                if (_session is null || _opened != wanted)
                {
                    _session?.Dispose();
                    _session = null;

                    // Read here, so the file is not locked and the model can be replaced or deleted. A second file of weights needs the path.
                    _session = File.Exists(path + ".data") || File.Exists(path + "_data") || new FileInfo(path).Length > 1_000_000_000
                        || Directory.EnumerateFiles(Path.GetDirectoryName(wanted.Item1)!, "*data").Any()
                        ? new InferenceSession(path)
                        : new InferenceSession(File.ReadAllBytes(path));
                    _opened = wanted;
                }

                return use(_session);
            }, cancellationToken);
        }
        catch (OnnxRuntimeException exception)
        {
            throw new InvalidDataException(UiText.F("This model does not run: {0}", exception.Message), exception);
        }
        finally
        {
            _one.Release();
        }
    }

    private static OnnxValue Describe(KeyValuePair<string, NodeMetadata> value) => value.Value.IsTensor
        ? new OnnxValue(value.Key, value.Value.IsString ? "String" : value.Value.ElementDataType.ToString(), value.Value.Dimensions)
        : new OnnxValue(value.Key, value.Value.OnnxValueType.ToString(), []);

    private static string Ask(InferenceSession session, string question, CancellationToken cancellationToken)
    {
        var notes = session.ModelMetadata.CustomMetadataMap;
        switch (notes.GetValueOrDefault(OnnxExport.KindNote))
        {
            case CreationKind.Writer:
                return question + Write(session, question, notes[OnnxExport.LettersNote], int.Parse(notes[OnnxExport.MemoryNote], CultureInfo.InvariantCulture), cancellationToken);
            case CreationKind.Sorter or CreationKind.Groups:
                var names = JsonSerializer.Deserialize<string[]>(notes[OnnxExport.NamesNote])!;
                var values = Floats(session, OnnxExport.Cells, new DenseTensor<float>(TextFeatures.Dense(question), [1, TextFeatures.Cells]));
                return names[Highest(values)];
            case CreationKind.Numbers:
                var inputs = JsonSerializer.Deserialize<NumberInput[]>(notes[OnnxExport.InputsNote])!;
                var row = NumberModel.Read(inputs, NumberModel.Parse(question));
                return Floats(session, OnnxExport.Values, new DenseTensor<float>(row, [1, row.Length]))[0].ToString("0.######", CultureInfo.InvariantCulture);
        }

        using var results = session.Run(Read(session, question));
        return string.Join('\n', results.Select(Show));
    }

    private static string Write(InferenceSession session, string beginning, string letters, int memory, CancellationToken cancellationToken)
    {
        var read = beginning.ReplaceLineEndings("\n").Select(letter => (long)letters.IndexOf(letter)).Where(place => place >= 0).DefaultIfEmpty(0).ToList();
        var written = new StringBuilder();
        while (written.Length < WrittenLetters)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var seen = read.TakeLast(memory).ToArray();
            var scores = Floats(session, OnnxExport.Letters, new DenseTensor<long>(seen, [seen.Length])).AsSpan(^letters.Length..);
            var next = Draw(scores, 0.7);
            read.Add(next);
            written.Append(letters[next]);
        }

        return written.ToString();
    }

    private static int Draw(ReadOnlySpan<float> scores, double temperature)
    {
        var highest = scores[Highest(scores)];
        var shares = new double[scores.Length];
        for (var i = 0; i < shares.Length; i++)
        {
            shares[i] = Math.Exp((scores[i] - highest) / temperature);
        }

        var draw = Random.Shared.NextDouble() * shares.Sum();
        for (var i = 0; i < shares.Length; i++)
        {
            if ((draw -= shares[i]) <= 0)
            {
                return i;
            }
        }

        return Highest(scores);
    }

    private static int Highest(ReadOnlySpan<float> values)
    {
        var place = 0;
        for (var i = 1; i < values.Length; i++)
        {
            place = values[i] > values[place] ? i : place;
        }

        return place;
    }

    private static float[] Floats<T>(InferenceSession session, string input, DenseTensor<T> values)
    {
        using var results = session.Run([NamedOnnxValue.CreateFromTensor(input, values)]);
        return results[0].AsEnumerable<float>().ToArray();
    }

    /// <summary>Reads "1, 2, 3", or "first = 1, 2; second = 3" when the model has several inputs.</summary>
    private static List<NamedOnnxValue> Read(InferenceSession session, string question)
    {
        var parts = question.Split([';', '\n'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(part => part.IndexOf('=') is var place and > 0 ? (Name: part[..place].Trim(), Values: part[(place + 1)..].Trim()) : (Name: string.Empty, Values: part))
            .ToArray();
        return session.InputMetadata.Select((input, place) =>
        {
            var given = parts.Where(p => p.Name == input.Key || (p.Name.Length == 0 && parts.Length == session.InputMetadata.Count && parts[place] == p)).ToArray();
            if (given.Length == 0)
            {
                throw new InvalidDataException(UiText.F("Give the values of “{0}”, for example: {0} = 1, 2, 3", input.Key));
            }

            var type = input.Value.IsTensor ? input.Value.ElementDataType : TensorElementType.DataTypeMax;
            if (type == TensorElementType.String)
            {
                return NamedOnnxValue.CreateFromTensor(input.Key, new DenseTensor<string>(new[] { given[0].Values }, Shape(input, 1)));
            }

            var numbers = given[0].Values.Split([',', ' ', '\t'], StringSplitOptions.RemoveEmptyEntries)
                .Select(text => double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
                    ? number
                    : throw new InvalidDataException(UiText.F("“{0}” is not a number. Separate the numbers with commas and write 1.5, not 1,5.", text)))
                .ToArray();
            var shape = Shape(input, numbers.Length);
            return type switch
            {
                TensorElementType.Float => NamedOnnxValue.CreateFromTensor(input.Key, new DenseTensor<float>(numbers.Select(n => (float)n).ToArray(), shape)),
                TensorElementType.Double => NamedOnnxValue.CreateFromTensor(input.Key, new DenseTensor<double>(numbers, shape)),
                TensorElementType.Int64 => NamedOnnxValue.CreateFromTensor(input.Key, new DenseTensor<long>(numbers.Select(n => (long)n).ToArray(), shape)),
                TensorElementType.Int32 => NamedOnnxValue.CreateFromTensor(input.Key, new DenseTensor<int>(numbers.Select(n => (int)n).ToArray(), shape)),
                TensorElementType.Bool => NamedOnnxValue.CreateFromTensor(input.Key, new DenseTensor<bool>(numbers.Select(n => n != 0).ToArray(), shape)),
                _ => throw new NotSupportedException(UiText.F("The input “{0}” is of a kind that this program cannot fill.", input.Key))
            };
        }).ToList();
    }

    /// <summary>The last size that can change takes the number of values, the others are 1.</summary>
    private static int[] Shape(KeyValuePair<string, NodeMetadata> input, int count)
    {
        var shape = input.Value.Dimensions.ToArray();
        var known = shape.Where(size => size > 0).Aggregate(1L, (a, b) => a * b);
        var free = Array.FindLastIndex(shape, size => size <= 0);
        for (var i = 0; i < shape.Length; i++)
        {
            shape[i] = i == free ? (int)(count / known) : shape[i] <= 0 ? 1 : shape[i];
        }

        return shape.Aggregate(1L, (a, b) => a * b) == count
            ? shape
            : throw new InvalidDataException(UiText.F("“{0}” needs {1} values and received {2}.", input.Key, known, count));
    }

    private static string Show(DisposableNamedOnnxValue result)
    {
        if (result.Value is not (Tensor<float> or Tensor<double> or Tensor<long> or Tensor<int> or Tensor<bool> or Tensor<string>))
        {
            return $"{result.Name}: {UiText.T("(a kind of value that this program does not show)")}";
        }

        var values = ((System.Collections.IEnumerable)result.Value).Cast<object>().Take(ShownValues + 1).Select(value => Convert.ToString(value, CultureInfo.InvariantCulture)).ToArray();
        return $"{result.Name}: {string.Join(", ", values.Take(ShownValues))}{(values.Length > ShownValues ? ", …" : string.Empty)}";
    }
}
