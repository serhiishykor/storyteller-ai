using System.Text.Json;

namespace StoryTeller.Llm.Tools;

public sealed class ToolCall
{
    public ToolCall(string id, string name, JsonElement arguments)
    {
        Id = id;
        Name = name;
        Arguments = arguments.Clone();
    }

    public string Id { get; }

    public string Name { get; }

    public JsonElement Arguments { get; }
}
