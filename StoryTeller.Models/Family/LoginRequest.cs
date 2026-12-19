using System.ComponentModel.DataAnnotations;

namespace StoryTeller.Models.Family
{
    public record LoginRequest(
        [Required, EmailAddress] string Email,
        [Required] string Password);
}
