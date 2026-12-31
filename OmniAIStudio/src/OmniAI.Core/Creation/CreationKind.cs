using OmniAI.Core.Localization;

namespace OmniAI.Core.Creation;

/// <summary>A kind of model that the user can create. The texts are in English and translated when they are shown.</summary>
/// <param name="Learns">It learns from the files of the user.</param>
/// <param name="ExportsOnnx">Other programs can use it through a standard .onnx file.</param>
/// <param name="Limits">What must be known before trusting it.</param>
public sealed record CreationKind(
    string Id, string Name, string Description, bool Learns, bool ExportsOnnx, string Input, string Output, string Limits)
{
    public const string Writer = "writer";
    public const string Sorter = "sorter";
    public const string Answers = "answers";
    public const string Numbers = "numbers";
    public const string Groups = "groups";
    public const string Specialist = "specialist";
    public const string Onnx = "onnx";
    public const string Combined = "combined";

    public static IReadOnlyList<CreationKind> All { get; } =
    [
        new(Writer, "Text writer (small LM)",
            "A small language model that writes in the style of your texts. It learns from zero, on this computer.",
            true, true, "The beginning of a text", "The text that follows",
            "It imitates the style of its texts. It knows no fact and can write false sentences: read what it writes before you use it."),
        new(Sorter, "Text sorter",
            "Puts a text in a category: spam or not, positive or negative, subject of a message.",
            true, true, "A text", "Its category, with a confidence",
            "It only knows the categories that it learned: a text about something else also receives one of them. Look at the confidence."),
        new(Answers, "Questions and answers",
            "Answers with the sentences of your own list, and says that it does not know when no question is near enough.",
            true, false, "A question", "The answer of the nearest known question",
            "It never invents an answer. A question asked with completely different words is not recognized: add it to the list and train again."),
        new(Numbers, "Number prediction",
            "Predicts a number from the other columns of a table: a price, a duration, a quantity.",
            true, true, "The other columns, such as Surface = 80; Rooms = 3", "A number",
            "It answers between the values that it has seen and cannot continue a trend beyond them."),
        new(Groups, "Text groups",
            "Finds the groups of your texts by itself, without any category prepared by you.",
            true, true, "A text", "The words that describe its group",
            "The groups come from the words, not from the meaning. Read a few texts of each group, then change their number."),
        new(Specialist, "Specialist of a large model (LLM)",
            "Gives a role and examples to a large or micro model of Ollama, also to those that read images (multimodal). It can become a real model of Ollama.",
            false, false, "A question, and an image for the models that read them", "A text",
            "It can make mistakes and invent facts. Give it one precise role and a few examples, and check what matters."),
        new(Onnx, "Existing ONNX model",
            "Adds a .onnx file made here or by another program, shows what it receives and runs it.",
            false, false, "Numbers, or a text when the model accepts one", "The values that it calculates",
            "The program shows the values as they are: read the page of its publisher to know what they mean."),
        new(Combined, "Combined model (several models)",
            "Joins several models of the project: the answer of one goes to the next, or chooses which one answers, or they vote.",
            false, false, "A text", "The answer of its last box",
            "It is as good as its weakest model: evaluate each one first.")
    ];

    public static CreationKind Find(string id) =>
        All.FirstOrDefault(kind => kind.Id == id)
        ?? throw new InvalidDataException(UiText.F("This kind of model is not known: {0}", id));

    public string Title => UiText.T(Name);

    public string Explanation => UiText.T(Description);
}
