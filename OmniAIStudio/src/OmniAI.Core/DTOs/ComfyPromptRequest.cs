using System.Text.Json;

namespace OmniAI.Core.DTOs;

public sealed record ComfyPromptRequest(JsonElement Workflow);
