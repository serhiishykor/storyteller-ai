using System.Text.Json;
using StoryTeller.Llm.Tools;
using StoryTeller.Services.Character;
using StoryTeller.Services.Security;
using StoryTeller.Services.Story;

namespace StoryTeller.Services.Tools.Story;

public sealed class AddStoryCharacterTool(
    ICurrentUserService currentUser,
    ICharacterService characterService,
    StoryDraftContext draftContext) : ITool
{
    private static readonly ToolDefinition ToolDefinition = new()
    {
        Name = "add_story_character",
        Description = "Find an existing character in the user's character library by name and add the unique match to the active story draft. Never create a character. If the name is missing or ambiguous, return candidates without changing the draft.",
        Parameters = JsonDocument.Parse("""{"type":"object","properties":{"name":{"type":"string","description":"Name of the existing character to add"},"characterId":{"type":"string","format":"uuid","description":"Use this only after the user selected a candidate from an earlier result"}},"required":["name"],"additionalProperties":false}""").RootElement.Clone()
    };

    public string Name => ToolDefinition.Name;
    public string Description => ToolDefinition.Description;
    public ToolDefinition Definition => ToolDefinition;

    public async Task<string> ExecuteAsync(JsonElement arguments, CancellationToken cancellationToken)
    {
        var ownerId = currentUser.UserId;
        draftContext.EnsureOwner(ownerId);
        var name = arguments.GetProperty("name").GetString()?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            draftContext.MarkConversationResponse();
            draftContext.AddToolMessage("I need the name of the character you want to add.");
            return JsonSerializer.Serialize(new { status = "name_required" });
        }

        var characters = await characterService.GetByOwnerIdAsync(ownerId, cancellationToken);
        var matches = arguments.TryGetProperty("characterId", out var idElement) && Guid.TryParse(idElement.GetString(), out var id)
            ? characters.Where(character => character.Id == id).ToArray()
            : characters.Where(character => string.Equals(character.Name, name, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (matches.Length != 1)
        {
            var candidates = matches.Length > 1
                ? matches
                : characters.Where(character => character.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToArray();
            draftContext.MarkConversationResponse();
            draftContext.AddToolMessage(candidates.Length == 0
                ? $"I could not find “{name}” in the character library."
                : $"I found multiple characters matching “{name}”. I will ask which one the user means.");
            return JsonSerializer.Serialize(new
            {
                status = candidates.Length == 0 ? "not_found" : "ambiguous",
                candidates = candidates.Select(character => new { character.Id, character.Name, character.Type, character.Description })
            });
        }

        var selected = matches[0];
        var added = draftContext.AddCharacter(selected.Id);
        draftContext.MarkDraftResponse();
        draftContext.AddToolMessage(added
            ? $"Added “{selected.Name}” to the story draft."
            : $"“{selected.Name}” is already in the story draft.");
        return JsonSerializer.Serialize(new
        {
            status = added ? "added" : "already_selected",
            selected.Id,
            selected.Name,
            selected.Type,
            selected.Description
        });
    }
}
