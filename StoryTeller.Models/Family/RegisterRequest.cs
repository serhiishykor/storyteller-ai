using System.ComponentModel.DataAnnotations;

namespace StoryTeller.Models.Family
{
    public record RegisterRequest(
        [Required, StringLength(100, MinimumLength = 1)] string Name,
        [Required, EmailAddress, StringLength(320)] string Email,
        [Required, MinLength(8)] string Password);
}
