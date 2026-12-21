using Microsoft.Extensions.DependencyInjection;

namespace StoryTeller.Llm.Tools;

public sealed class ToolsRepository
{
    private readonly Lazy<IReadOnlyDictionary<string, ITool>> tools;

    public ToolsRepository(IServiceProvider serviceProvider)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        tools = new Lazy<IReadOnlyDictionary<string, ITool>>(() => CreateToolMap(serviceProvider));
    }

    public ITool Get(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return tools.Value.TryGetValue(name, out var tool)
            ? tool
            : throw new KeyNotFoundException($"No tool named '{name}' is registered.");
    }

    public IReadOnlyCollection<ToolDefinition> GetDefinitions() =>
        tools.Value.Values.Select(tool => tool.Definition).ToArray();

    private static IReadOnlyDictionary<string, ITool> CreateToolMap(IServiceProvider serviceProvider)
    {
        var toolMap = new Dictionary<string, ITool>(StringComparer.Ordinal);
        foreach (var tool in serviceProvider.GetServices<ITool>())
        {
            if (string.IsNullOrWhiteSpace(tool.Name))
            {
                throw new ArgumentException("Tool names must not be empty.", "tools");
            }

            if (!toolMap.TryAdd(tool.Name, tool))
            {
                throw new ArgumentException($"A tool named '{tool.Name}' is registered more than once.", "tools");
            }
        }

        return toolMap;
    }
}
