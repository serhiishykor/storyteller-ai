using System.Text.Json;
using StoryTeller.Llm.Tools;
using StoryTeller.Services.Security;
using StoryTeller.Services.Story;

namespace StoryTeller.Services.Tools.Story;

public sealed class GetStoryTool(
    ICurrentUserService currentUser,
    IStoryService storyService,
    StoryDraftContext draftContext) : ITool
{
    private static readonly ToolDefinition ToolDefinition = new()
    {
        Name = "get_saved_story",
        Description = "Load the full content of a saved story after the user has identified it. Only stories belonging to the active child can be loaded.",
        Parameters = JsonDocument.Parse("""{"type":"object","properties":{"storyId":{"type":"string","format":"uuid"}},"required":["storyId"],"additionalProperties":false}""").RootElement.Clone()
    };

    public string Name => ToolDefinition.Name;
    public string Description => ToolDefinition.Description;
    public ToolDefinition Definition => ToolDefinition;

    public async Task<string> ExecuteAsync(JsonElement arguments, CancellationToken cancellationToken)
    {
        var ownerId = currentUser.UserId;
        draftContext.EnsureOwner(ownerId);
        if (!Guid.TryParse(arguments.GetProperty("storyId").GetString(), out var storyId))
        {
            return JsonSerializer.Serialize(new { status = "invalid_story_id" });
        }

        var story = await storyService.GetByIdAsync(ownerId, storyId, cancellationToken);
        if (story.ChildId != draftContext.ChildId)
        {
            return JsonSerializer.Serialize(new { status = "wrong_child" });
        }

        draftContext.LoadStory(story);
        return JsonSerializer.Serialize(new
        {
            story.Id,
            story.Name,
            story.Description,
            story.CreatedAtUtc,
            story.CharacterIds,
            content = story.GetContent()
        });
    }
}
