using System.Text.Json;
using OmniAI.Core.Localization;

namespace OmniAI.Core.Creation;

/// <summary>Writes a created model as a standard .onnx file, that Python, C#, C++ or JavaScript can run.</summary>
public static class OnnxExport
{
    /// <summary>The notes inside the file: this program reads a text with them, another one can do the same.</summary>
    public const string KindNote = "omniai.kind", LettersNote = "omniai.letters", MemoryNote = "omniai.memory",
        NamesNote = "omniai.names", InputsNote = "omniai.inputs";

    public const string Letters = "letters", Scores = "scores", Cells = "cells", Shares = "shares", Nearness = "nearness", Values = "values", Prediction = "prediction";

    public static byte[] Write(CreatedModel model, string name)
    {
        var file = new OnnxFile();
        file.Note(KindNote, model.Kind);
        switch (model)
        {
            case TextWriterModel writer: Write(file, writer); break;
            case TextSorterModel sorter: Write(file, sorter); break;
            case GroupModel groups: Write(file, groups); break;
            case NumberModel numbers: Write(file, numbers); break;
            default: throw new NotSupportedException(UiText.T("This kind of model cannot become an ONNX file."));
        }

        return file.ToBytes(name);
    }

    private static void Write(OnnxFile file, TextWriterModel model)
    {
        file.Note(LettersNote, model.Letters);
        file.Note(MemoryNote, model.Memory.ToString());
        var letters = file.Input(Letters, OnnxFile.Whole, "length");
        var shapes = model.Shapes();
        var tables = model.Weights.Select((values, place) => file.Weights($"w{place}", values, shapes[place].Rows, shapes[place].Columns)).ToArray();
        var part = model.Width / TextWriterModel.Looks;
        var (first, zero, one) = (file.Wholes("first", 0), file.One("zero", 0L), file.One("one", 1L));
        var (rowAxis, tiny, root) = (file.Wholes("second", 1), file.One("tiny", 1e-5f), file.One("root", MathF.Sqrt(part)));
        var (split, join) = (file.Wholes("split", 0, TextWriterModel.Looks, part), file.Wholes("join", 0, model.Width));

        var length = file.Node("Shape", [letters]);
        var positions = file.Node("Slice", [tables[1], first, length, first]);
        var flow = file.Node("Add", [file.Node("Gather", [tables[0], letters]), positions]);

        // A letter only looks at those before it.
        var order = file.Node("Range", [zero, file.Node("Squeeze", [length, first]), one]);
        var later = file.Node("Greater", [file.Node("Unsqueeze", [order, first]), file.Node("Unsqueeze", [order, rowAxis])]);
        var mask = file.Node("Where", [later, file.One("never", -1e9f), file.One("nothing", 0f)]);

        for (var layer = 0; layer < model.Layers; layer++)
        {
            var t = tables[(2 + layer * 8)..(10 + layer * 8)];
            var settled = Settle(flow, t[0]);
            var query = Split(settled, t[1], 1, 0, 2);
            var key = Split(settled, t[2], 1, 2, 0);
            var value = Split(settled, t[3], 1, 0, 2);
            var looks = file.Node("Add", [file.Node("Div", [file.Node("MatMul", [query, key]), root]), mask]);
            var seen = file.Node("MatMul", [file.Node("Softmax", [looks], ("axis", -1)), value]);
            var joined = file.Node("Reshape", [file.Node("Transpose", [seen], ("perm", new long[] { 1, 0, 2 })), join]);
            flow = file.Node("Add", [flow, file.Node("MatMul", [joined, t[4]])]);
            var thought = file.Node("Relu", [file.Node("MatMul", [Settle(flow, t[5]), t[6]])]);
            flow = file.Node("Add", [flow, file.Node("MatMul", [thought, t[7]])]);
        }

        file.Node("MatMul", [Settle(flow, tables[^2]), tables[^1]], Scores, string.Empty);
        file.Output(Scores, OnnxFile.Float, "length", model.Letters.Length);

        string Split(string from, string table, params long[] perm) =>
            file.Node("Transpose", [file.Node("Reshape", [file.Node("MatMul", [from, table]), split])], ("perm", perm));

        string Settle(string from, string scale)
        {
            var flat = file.Node("Sub", [from, file.Node("ReduceMean", [from], ("axes", new long[] { -1 }))]);
            var spread = file.Node("Sqrt", [file.Node("Add", [file.Node("ReduceMean", [file.Node("Mul", [flat, flat])], ("axes", new long[] { -1 })), tiny])]);
            return file.Node("Mul", [file.Node("Div", [flat, spread]), scale]);
        }
    }

    private static void Write(OnnxFile file, TextSorterModel model)
    {
        file.Note(NamesNote, JsonSerializer.Serialize(model.Labels));
        var cells = file.Input(Cells, OnnxFile.Float, "texts", TextFeatures.Cells);
        var pushed = file.Node("MatMul", [cells, file.Weights("weights", model.Weights, TextFeatures.Cells, model.Labels.Length)]);
        var scores = file.Node("Add", [pushed, file.Weights("usual", model.Usual, model.Labels.Length)]);
        file.Node("Softmax", [scores], Shares, string.Empty, ("axis", -1));
        file.Output(Shares, OnnxFile.Float, "texts", model.Labels.Length);
    }

    private static void Write(OnnxFile file, GroupModel model)
    {
        file.Note(NamesNote, JsonSerializer.Serialize(model.Names));
        var cells = file.Input(Cells, OnnxFile.Float, "texts", TextFeatures.Cells);
        var weighed = file.Node("Mul", [cells, file.Weights("rarity", model.Rarity, TextFeatures.Cells)]);
        var length = file.Node("Add", [file.Node("ReduceL2", [weighed], ("axes", new long[] { -1 })), file.One("tiny", 1e-9f)]);
        var centers = file.Node("Transpose", [file.Weights("centers", model.Centers, model.Names.Length, TextFeatures.Cells)], ("perm", new long[] { 1, 0 }));
        file.Node("MatMul", [file.Node("Div", [weighed, length]), centers], Nearness, string.Empty);
        file.Output(Nearness, OnnxFile.Float, "texts", model.Names.Length);
    }

    private static void Write(OnnxFile file, NumberModel model)
    {
        file.Note(InputsNote, JsonSerializer.Serialize(model.Inputs));
        var values = file.Input(Values, OnnxFile.Float, "rows", model.Inputs.Length);

        // A model that learned nothing still answers its starting value.
        var trees = model.Trees.Length > 0 ? model.Trees : [[new TreeNode(0, 0, 0, 0, 0)]];
        var nodes = trees.SelectMany((tree, number) => tree.Select((node, place) => (Tree: (long)number, Place: (long)place, Node: node))).ToArray();
        var leaves = nodes.Where(n => n.Node.Left == 0).ToArray();
        file.Node(
            "TreeEnsembleRegressor", [values], Prediction, "ai.onnx.ml",
            ("n_targets", 1),
            ("aggregate_function", "SUM"),
            ("base_values", new[] { model.Start }),
            ("nodes_treeids", nodes.Select(n => n.Tree).ToArray()),
            ("nodes_nodeids", nodes.Select(n => n.Place).ToArray()),
            ("nodes_featureids", nodes.Select(n => (long)n.Node.Input).ToArray()),
            ("nodes_modes", nodes.Select(n => n.Node.Left == 0 ? "LEAF" : "BRANCH_LEQ").ToArray()),
            ("nodes_values", nodes.Select(n => n.Node.Limit).ToArray()),
            ("nodes_truenodeids", nodes.Select(n => (long)n.Node.Left).ToArray()),
            ("nodes_falsenodeids", nodes.Select(n => (long)n.Node.Right).ToArray()),
            ("target_treeids", leaves.Select(n => n.Tree).ToArray()),
            ("target_nodeids", leaves.Select(n => n.Place).ToArray()),
            ("target_ids", leaves.Select(_ => 0L).ToArray()),
            ("target_weights", leaves.Select(n => n.Node.Value).ToArray()));
        file.Output(Prediction, OnnxFile.Float, "rows", 1);
    }
}
