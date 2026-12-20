using System.ComponentModel.DataAnnotations;

namespace StoryTeller.Models.Story
{
    public record StoryChatRequest(
        [Required] Guid ChildId,
        [Required] List<Guid> CharacterIds,
        [StringLength(160)] string StoryTitle,
        [Required, StringLength(12000, MinimumLength = 1)] string Request,
        Guid? StoryId = null);
}
