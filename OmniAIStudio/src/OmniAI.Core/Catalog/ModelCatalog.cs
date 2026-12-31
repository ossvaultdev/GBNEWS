namespace OmniAI.Core.Catalog;

/// <summary>A model file that the program can download. Sizes and checksums are those of the publisher.</summary>
/// <param name="Family">The folder of the project that receives the file.</param>
/// <param name="Description">An English text, translated by the interface.</param>
/// <param name="MemoryInGigabytes">The memory to expect, for the model and an ordinary conversation.</param>
public sealed record CatalogModel(
    string Name,
    string Publisher,
    string Family,
    string Description,
    string License,
    double MemoryInGigabytes,
    Uri Source,
    long SizeInBytes,
    string Sha256)
{
    public string FileName => Path.GetFileName(Source.LocalPath);

    /// <summary>The page of the publisher, with the licence and the instructions.</summary>
    public Uri Page => new(Source.AbsoluteUri[..Source.AbsoluteUri.IndexOf("/resolve/", StringComparison.Ordinal)]);

    /// <summary>The name of the model once added to Ollama.</summary>
    public string OllamaName => Path.GetFileNameWithoutExtension(FileName).ToLowerInvariant();
}

/// <summary>A model that Ollama downloads by itself.</summary>
public sealed record OllamaSuggestion(string Name, string Publisher, string Description, bool ReadsImages = false);

public static class ModelCatalog
{
    private static CatalogModel Hub(
        string name, string publisher, string family, string license, double memory,
        string repository, string file, long size, string sha256, string description) =>
        new(name, publisher, family, description, license, memory,
            new Uri($"https://huggingface.co/{repository}/resolve/main/{file}"), size, sha256);

    public static IReadOnlyList<CatalogModel> Files { get; } =
    [
        Hub("Phi-4 mini instruct", "Microsoft", "llm", "MIT", 4,
            "bartowski/microsoft_Phi-4-mini-instruct-GGUF", "microsoft_Phi-4-mini-instruct-Q4_K_M.gguf",
            2491874688, "01999f17c39cc3074afae5e9c539bc82d45f2dd7faa3917c66cbef76fce8c0c2",
            "The recommended Microsoft micro model: questions, summaries and code, in many languages."),
        Hub("Phi-4 mini reasoning", "Microsoft", "llm", "MIT", 4,
            "unsloth/Phi-4-mini-reasoning-GGUF", "Phi-4-mini-reasoning-Q4_K_M.gguf",
            2491875232, "81878401a2f8160473649af89560a7fc0932f3623e4f6e58143d5dcbf71d6480",
            "Reasons step by step before it answers: mathematics and logic. Slower than the others."),
        Hub("Phi-3.5 mini instruct", "Microsoft", "llm", "MIT", 4,
            "bartowski/Phi-3.5-mini-instruct-GGUF", "Phi-3.5-mini-instruct-Q4_K_M.gguf",
            2393232672, "e4165e3a71af97f1b4820da61079826d8752a2088e313af0c7d346796c38eff5",
            "The previous micro model of Microsoft, comfortable with long documents."),
        Hub("Phi-3 mini 4K instruct", "Microsoft", "llm", "MIT", 4,
            "microsoft/Phi-3-mini-4k-instruct-gguf", "Phi-3-mini-4k-instruct-q4.gguf",
            2393231072, "8a83c7fb9049a9b2e92266fa7ad04933bb53aa1e85136b7b30f1b8000ff2edef",
            "The file published by Microsoft itself, for short conversations, mostly in English."),
        Hub("Phi-4 (14B)", "Microsoft", "llm", "MIT", 12,
            "microsoft/phi-4-gguf", "phi-4-Q4_K.gguf",
            9053114560, "5652b9be0ea4ae2842130d04fe31bc869fcb99a2b7106c53b4e754a343fd688f",
            "The large Phi model, much more accurate. For a computer with at least 16 GB of memory."),
        Hub("Qwen2.5 0.5B instruct", "Alibaba", "llm", "Apache 2.0", 1,
            "Qwen/Qwen2.5-0.5B-Instruct-GGUF", "qwen2.5-0.5b-instruct-q4_k_m.gguf",
            491400032, "74a4da8c9fdbcd15bd1f6d01d621410d31c6fc00986f5eb687824e7b93d7a9db",
            "Very small and fast: ideal to try the program or for an old computer."),
        Hub("Qwen2.5 1.5B instruct", "Alibaba", "llm", "Apache 2.0", 2,
            "Qwen/Qwen2.5-1.5B-Instruct-GGUF", "qwen2.5-1.5b-instruct-q4_k_m.gguf",
            1117320736, "6a1a2eb6d15622bf3c96857206351ba97e1af16c30d7a74ee38970e434e9407e",
            "A good compromise between speed and quality, in many languages."),
        Hub("Qwen2.5 Coder 1.5B", "Alibaba", "llm", "Apache 2.0", 2,
            "Qwen/Qwen2.5-Coder-1.5B-Instruct-GGUF", "qwen2.5-coder-1.5b-instruct-q4_k_m.gguf",
            1117320768, "cc324af070c2ecbfd324a30884d2f951a7ff756aba85cb811a6ec436933bb046",
            "Specialized in programming: writes, explains and corrects code."),
        Hub("Qwen3 1.7B", "Alibaba", "llm", "Apache 2.0", 3,
            "Qwen/Qwen3-1.7B-GGUF", "Qwen3-1.7B-Q8_0.gguf",
            1834426016, "061b54daade076b5d3362dac252678d17da8c68f07560be70818cace6590cb1a",
            "A recent small model that can reason before it answers."),
        Hub("Llama 3.2 1B instruct", "Meta", "llm", "Llama 3.2 Community", 2,
            "bartowski/Llama-3.2-1B-Instruct-GGUF", "Llama-3.2-1B-Instruct-Q4_K_M.gguf",
            807694464, "6f85a640a97cf2bf5b8e764087b1e83da0fdb51d7c9fab7d0fece9385611df83",
            "A light model of Meta for summaries and rewriting."),
        Hub("Llama 3.2 3B instruct", "Meta", "llm", "Llama 3.2 Community", 4,
            "bartowski/Llama-3.2-3B-Instruct-GGUF", "Llama-3.2-3B-Instruct-Q4_K_M.gguf",
            2019377696, "6c1a2b41161032677be168d354123594c0e6e67d2b9227c84f296ad037c728ff",
            "A versatile model of Meta for everyday conversations."),
        Hub("Gemma 3 1B instruct", "Google", "llm", "Gemma", 2,
            "ggml-org/gemma-3-1b-it-GGUF", "gemma-3-1b-it-Q4_K_M.gguf",
            806058240, "8ccc5cd1f1b3602548715ae25a66ed73fd5dc68a210412eea643eb20eb75a135",
            "The small model of Google, at ease with many languages."),
        Hub("SmolLM2 1.7B instruct", "Hugging Face", "llm", "Apache 2.0", 2,
            "bartowski/SmolLM2-1.7B-Instruct-GGUF", "SmolLM2-1.7B-Instruct-Q4_K_M.gguf",
            1055609824, "77665ea4815999596525c636fbeb56ba8b080b46ae85efef4f0d986a139834d7",
            "A small open model, mostly for English."),
        Hub("Whisper tiny", "OpenAI", "audio", "MIT", 0.5,
            "ggerganov/whisper.cpp", "ggml-tiny.bin",
            77691713, "be07e048e1e599ad46341c8d2a135645097a538221678b7acdd1b1919c6e1b21",
            "Transcription, the fastest: for a first try or a clear voice."),
        Hub("Whisper base", "OpenAI", "audio", "MIT", 0.5,
            "ggerganov/whisper.cpp", "ggml-base.bin",
            147951465, "60ed5bc3dd14eea856493d334349b405782ddcaf0028d4b5df4088345fba2efe",
            "Transcription, light and more reliable than tiny."),
        Hub("Whisper small", "OpenAI", "audio", "MIT", 1,
            "ggerganov/whisper.cpp", "ggml-small.bin",
            487601967, "1be3a9b2063867b937e64e2ec7483364a79917e157fa98c5d94b5c1fffea987b",
            "Transcription, recommended for French and the other languages."),
        Hub("Whisper large v3 turbo", "OpenAI", "audio", "MIT", 2,
            "ggerganov/whisper.cpp", "ggml-large-v3-turbo-q5_0.bin",
            574041195, "394221709cd5ad1f40c46e6031ca61bce88931e6e088c188294c6d5a55ffa7e2",
            "Transcription, the most accurate; slower without a graphics card."),
        Hub("Nomic Embed Text v1.5", "Nomic AI", "embeddings", "Apache 2.0", 0.5,
            "nomic-ai/nomic-embed-text-v1.5-GGUF", "nomic-embed-text-v1.5.Q8_0.gguf",
            146146432, "3e24342164b3d94991ba9692fdc0dd08e3fd7362e0aacc396a9a5c54a544c3b7",
            "Turns texts into vectors, to search in the chunks of a dataset with your own programs.")
    ];

    public static IReadOnlyList<OllamaSuggestion> Ollama { get; } =
    [
        new("phi4-mini", "Microsoft", "The recommended Microsoft micro model: questions, summaries and code, in many languages."),
        new("phi4-mini-reasoning", "Microsoft", "Reasons step by step before it answers: mathematics and logic. Slower than the others."),
        new("phi3.5", "Microsoft", "The previous micro model of Microsoft, comfortable with long documents."),
        new("phi4", "Microsoft", "The large Phi model, much more accurate. For a computer with at least 16 GB of memory."),
        new("qwen2.5:0.5b", "Alibaba", "Very small and fast: ideal to try the program or for an old computer."),
        new("qwen3:1.7b", "Alibaba", "A recent small model that can reason before it answers."),
        new("llama3.2", "Meta", "A versatile model of Meta for everyday conversations."),
        new("gemma3:1b", "Google", "The small model of Google, at ease with many languages."),
        new("gemma3:4b", "Google", "Understands texts and images.", ReadsImages: true),
        new("moondream", "Moondream", "The lightest model to describe an image.", ReadsImages: true),
        new("llava", "LLaVA", "Answers questions about an image.", ReadsImages: true),
        new("mistral", "Mistral AI", "A solid general model, comfortable in French.")
    ];
}
