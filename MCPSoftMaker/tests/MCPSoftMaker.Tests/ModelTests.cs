using MCPSoftMaker.Core.Portable;

namespace MCPSoftMaker.Tests;

public class ModelTests
{
    /// <summary>Compares the computed gradient with a measured one: a wrong formula would still learn, but badly.</summary>
    [Fact]
    public void The_training_follows_the_real_slope()
    {
        var model = new TextGenerator("abcdefg", 8, 2, 8);
        TextGeneratorTrainer.Initialize(model, new Random(3));
        var pass = new TextGeneratorTrainer.Pass(model);
        int[] tokens = [0, 3, 2, 6, 1, 1, 5, 4, 0];
        pass.Run(tokens, learn: true);
        var random = new Random(4);
        for (var i = 0; i < 1000; i++)
        {
            var at = random.Next(model.Weights.Length);
            var (before, change) = (model.Weights[at], 0.0005f);
            model.Weights[at] = before + change;
            var above = pass.Run(tokens, learn: false).Loss;
            model.Weights[at] = before - change;
            var below = pass.Run(tokens, learn: false).Loss;
            model.Weights[at] = before;
            Assert.Equal((above - below) / (2 * change), pass.Gradient[at], 0.0015);
        }
    }

    [Fact]
    public void A_text_generator_learns_and_travels_in_a_file()
    {
        var text = string.Concat(Enumerable.Repeat("the cat sits on the mat. the dog runs in the park. ", 100));
        var trained = TextGeneratorTrainer.Train(text, new TextGeneratorOptions(32, 1, 32, 8) { MaximumSteps = 250, Duration = TimeSpan.FromMinutes(1) });
        Assert.True(trained.Accuracy > 0.85, $"{trained.Accuracy:P0} after {trained.Steps} steps, loss {trained.Loss:0.00}");
        Assert.True(trained.Baseline < 0.3);

        using var file = new MemoryStream();
        trained.Model.Save(file);
        file.Position = 0;
        var loaded = TextGenerator.Load(file);
        var answer = loaded.Generate("the cat ", 100, 0);
        Assert.Equal(trained.Model.Generate("the cat ", 100, 0), answer);
        Assert.StartsWith("sits on the mat.", answer);
        Assert.Equal(100, answer.Length);
        Assert.Throws<InvalidDataException>(() => TextGenerator.Load(new MemoryStream(new byte[100])));
    }

    [Fact]
    public void Stopping_the_training_keeps_a_model()
    {
        using var stop = new CancellationTokenSource(300);
        var trained = TextGeneratorTrainer.Train(new string('a', 3000) + new string('b', 3000), new TextGeneratorOptions(16, 1, 16, 4), null, stop.Token);
        Assert.Equal(5, trained.Model.Generate("a", 5).Length);
    }

    [Fact]
    public void A_text_classifier_recognizes_new_texts()
    {
        string[] good = ["great", "excellent", "wonderful", "perfect"], bad = ["awful", "terrible", "horrible", "broken"], things = ["phone", "film", "hotel", "book", "meal", "game", "car", "song"];
        var examples = things.SelectMany(t => good.Select(g => new LabeledText($"This {t} is {g}!", "good")).Concat(bad.Select(b => new LabeledText($"What a {b} {t}.", "bad"))));
        var trained = TextClassifier.Train(examples);
        Assert.True(trained.Accuracy >= 0.9, $"{trained.Accuracy:P0}");

        using var file = new MemoryStream();
        trained.Model.Save(file);
        file.Position = 0;
        var loaded = TextClassifier.Load(file);
        Assert.Equal("good", loaded.Predict("An EXCELLENT laptop").Label);
        Assert.Equal("bad", loaded.Predict("a terrible laptop").Label);
        Assert.Throws<InvalidOperationException>(() => TextClassifier.Train([new("a", "b")]));
    }
}
