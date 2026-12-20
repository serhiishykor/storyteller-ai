using System.Text.Json;
using StoryTeller.Llm.Tools;
using StoryTeller.Services.Character;
using StoryTeller.Services.Security;
using StoryTeller.Services.Story;

namespace StoryTeller.Services.Tools.Story;

public sealed class GetStoryTool(
    ICurrentUserService currentUser,
    IStoryService storyService,
    ICharacterService characterService,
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
            draftContext.MarkConversationResponse();
            draftContext.AddToolMessage("I could not identify that saved story.");
            return JsonSerializer.Serialize(new { status = "invalid_story_id" });
        }

        var story = await storyService.GetByIdAsync(ownerId, storyId, cancellationToken);
        if (story.ChildId != draftContext.ChildId)
        {
            draftContext.MarkConversationResponse();
            draftContext.AddToolMessage("That story is not available for the currently selected child.");
            return JsonSerializer.Serialize(new { status = "wrong_child" });
        }

        draftContext.LoadStory(story);
        draftContext.MarkDraftResponse();
        draftContext.AddToolMessage($"Loaded “{story.Name}” into the story draft.");
        var allCharacters = await characterService.GetByOwnerIdAsync(ownerId, cancellationToken);
        var storyCharacters = allCharacters
            .Where(character => story.CharacterIds.Contains(character.Id))
            .Select(character => new { character.Id, character.Name, character.Type, character.Description })
            .ToArray();
        return JsonSerializer.Serialize(new
        {
            story.Id,
            story.Name,
            story.Description,
            story.CreatedAtUtc,
            story.CharacterIds,
            characters = storyCharacters,
            content = story.GetContent()
        });
    }
}
