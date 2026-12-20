using System.Text.Json;

namespace StoryTeller.Llm.Tools;

public sealed class ToolDefinition
{
    public required string Name { get; init; }

    public required string Description { get; init; }

    public required JsonElement Parameters { get; init; }
}
