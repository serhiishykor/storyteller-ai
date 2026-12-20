using System.Globalization;
using System.Text.Json;
using StoryTeller.Llm.Tools;
using StoryTeller.Services.Security;
using StoryTeller.Services.Story;

namespace StoryTeller.Services.Tools.Story;

public sealed class FindStoryByDateTool(
    ICurrentUserService currentUser,
    IStoryService storyService,
    StoryDraftContext draftContext) : ITool
{
    private static readonly ToolDefinition ToolDefinition = new()
    {
        Name = "find_story_by_date",
        Description = "Find saved stories created on a calendar date for the currently selected child. Use an ISO date (YYYY-MM-DD). If exactly one story matches the user's request, call continue_saved_story with its ID; if several match, ask which one they mean.",
        Parameters = JsonDocument.Parse("""{"type":"object","properties":{"date":{"type":"string","format":"date","description":"Creation date in YYYY-MM-DD format, interpreted as UTC"},"titleContains":{"type":"string","description":"Optional title text to narrow matches"}},"required":["date"],"additionalProperties":false}""").RootElement.Clone()
    };

    public string Name => ToolDefinition.Name;
    public string Description => ToolDefinition.Description;
    public ToolDefinition Definition => ToolDefinition;

    public async Task<string> ExecuteAsync(JsonElement arguments, CancellationToken cancellationToken)
    {
        var ownerId = currentUser.UserId;
        draftContext.EnsureOwner(ownerId);
        var dateText = arguments.GetProperty("date").GetString();
        if (!DateOnly.TryParseExact(dateText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            draftContext.MarkConversationResponse();
            draftContext.AddToolMessage("I could not interpret the requested story date.");
            return JsonSerializer.Serialize(new { status = "invalid_date" });
        }

        var stories = await storyService.GetByOwnerAndChildIdAsync(ownerId, draftContext.ChildId, cancellationToken);
        var titleContains = arguments.TryGetProperty("titleContains", out var titleElement) ? titleElement.GetString()?.Trim() : null;
        var matches = stories
            .Where(story => DateOnly.FromDateTime(story.CreatedAtUtc) == date)
            .Where(story => string.IsNullOrWhiteSpace(titleContains) || story.Name.Contains(titleContains, StringComparison.OrdinalIgnoreCase))
            .Select(story => new { story.Id, story.Name, story.CreatedAtUtc })
            .ToArray();

        draftContext.MarkConversationResponse();
        var message = matches.Length switch
        {
            0 => $"I could not find a saved story created on {date:yyyy-MM-dd}.",
            1 => $"Found one saved story created on {date:yyyy-MM-dd}: {matches[0].Name}.",
            _ => $"Found several saved stories created on {date:yyyy-MM-dd}: {string.Join(", ", matches.Select(story => story.Name))}."
        };
        draftContext.AddToolMessage(message);
        return JsonSerializer.Serialize(new
        {
            status = matches.Length == 0 ? "not_found" : matches.Length == 1 ? "one_match" : "multiple_matches",
            date,
            stories = matches
        });
    }
}
