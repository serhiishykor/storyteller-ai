namespace StoryTeller.Llm.Tools;

public sealed class ToolsRepository
{
    private readonly IReadOnlyDictionary<string, ITool> tools;

    public ToolsRepository(IEnumerable<ITool> tools)
    {
        ArgumentNullException.ThrowIfNull(tools);

        var toolMap = new Dictionary<string, ITool>(StringComparer.Ordinal);
        foreach (var tool in tools)
        {
            ArgumentNullException.ThrowIfNull(tool);
            if (string.IsNullOrWhiteSpace(tool.Name))
            {
                throw new ArgumentException("Tool names must not be empty.", nameof(tools));
            }

            if (!toolMap.TryAdd(tool.Name, tool))
            {
                throw new ArgumentException($"A tool named '{tool.Name}' is registered more than once.", nameof(tools));
            }
        }

        this.tools = toolMap;
    }

    public ITool Get(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return tools.TryGetValue(name, out var tool)
            ? tool
            : throw new KeyNotFoundException($"No tool named '{name}' is registered.");
    }

    public IReadOnlyCollection<ToolDefinition> GetDefinitions() =>
        tools.Values.Select(tool => tool.Definition).ToArray();
}
