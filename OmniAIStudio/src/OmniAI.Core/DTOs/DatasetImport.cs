namespace OmniAI.Core.DTOs;

/// <summary>What to import into the datasets of a project, and how to prepare it.</summary>
/// <param name="SourcePath">A file or a folder.</param>
/// <param name="Collection">The folder that receives the files, inside the datasets.</param>
/// <param name="Extensions">For example ".txt;.md". Empty: every file.</param>
/// <param name="ChunkText">Also writes the texts cut into chunks, in chunks.jsonl.</param>
/// <param name="ValidationPercent">The share of files set aside to check a training.</param>
/// <param name="TestPercent">The share of files set aside for the final test.</param>
public sealed record DatasetImportOptions(
    string SourcePath,
    string Collection = "",
    string Description = "",
    bool IncludeSubfolders = true,
    string Extensions = "",
    bool SkipDuplicates = true,
    bool ChunkText = false,
    int ChunkSize = 1000,
    int ChunkOverlap = 100,
    int ValidationPercent = 0,
    int TestPercent = 0);

public sealed record DatasetImportResult(string Folder, int Imported, int Duplicates, int Chunks);
