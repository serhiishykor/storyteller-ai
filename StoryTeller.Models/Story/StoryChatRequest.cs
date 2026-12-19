using System.ComponentModel.DataAnnotations;

namespace StoryTeller.Models.Story
{
    public record StoryChatRequest(
        [Required] Guid ChildId,
        [Required] List<Guid> CharacterIds,
        [Required, StringLength(160, MinimumLength = 1)] string StoryTitle,
        [Required, StringLength(12000, MinimumLength = 1)] string Request);
}
