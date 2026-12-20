using System.Text.Json;

namespace StoryTeller.Llm.Tools;

public interface ITool
{
    string Name { get; }

    string Description { get; }

    ToolDefinition Definition { get; }

    Task<string> ExecuteAsync(JsonElement arguments, CancellationToken cancellationToken);
}
