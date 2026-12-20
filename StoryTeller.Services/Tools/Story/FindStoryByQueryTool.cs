using System.Text.Json;
using StoryTeller.Llm.Tools;
using StoryTeller.Services.Security;
using StoryTeller.Services.Story;

namespace StoryTeller.Services.Tools.Story;

public sealed class FindStoryByQueryTool(
    ICurrentUserService currentUser,
    IStoryService storyService,
    StoryDraftContext draftContext) : ITool
{
    private static readonly ToolDefinition ToolDefinition = new()
    {
        Name = "find_story_by_query",
        Description = "Find saved stories for the currently selected child by a remembered title, plot, character, or other story detail. Returns matching story IDs and snippets. If exactly one story matches the user's request, call continue_saved_story with its ID; if several match, ask which one they mean.",
        Parameters = JsonDocument.Parse("""{"type":"object","properties":{"query":{"type":"string","description":"A title, plot description, character name, or other remembered detail from the story"}},"required":["query"],"additionalProperties":false}""").RootElement.Clone()
    };

    public string Name => ToolDefinition.Name;
    public string Description => ToolDefinition.Description;
    public ToolDefinition Definition => ToolDefinition;

    public async Task<string> ExecuteAsync(JsonElement arguments, CancellationToken cancellationToken)
    {
        var ownerId = currentUser.UserId;
        draftContext.EnsureOwner(ownerId);
        var query = arguments.GetProperty("query").GetString()?.Trim();
        if (string.IsNullOrWhiteSpace(query))
        {
            draftContext.MarkConversationResponse();
            draftContext.AddToolMessage("Tell me a title, plot detail, or character from the story you want to continue.");
            return JsonSerializer.Serialize(new { status = "query_required" });
        }

        var matches = await storyService.SearchByOwnerAndChildAsync(ownerId, draftContext.ChildId, query, cancellationToken);
        draftContext.MarkConversationResponse();
        draftContext.AddToolMessage(matches.Count switch
        {
            0 => $"I could not find a saved story matching “{query}”.",
            1 => $"I found a saved story that may match “{query}”: {matches[0].Name}.",
            _ => $"I found several stories that may match “{query}”: {string.Join(", ", matches.Select(match => match.Name))}."
        });

        return JsonSerializer.Serialize(new
        {
            status = matches.Count == 0 ? "not_found" : matches.Count == 1 ? "one_match" : "multiple_matches",
            stories = matches.Select(match => new
            {
                match.Id,
                match.Name,
                match.Description,
                match.CreatedAtUtc,
                match = match.Match.Length > 320 ? match.Match[..320] : match.Match
            })
        });
    }
}
