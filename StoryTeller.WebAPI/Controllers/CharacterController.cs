using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoryTeller.Models.Character;
using StoryTeller.Models.Entities.Character;
using StoryTeller.Services.Character;

namespace StoryTeller.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/characters")]
    public class CharacterController(ICharacterService characterService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<CharacterResponse>>> GetCharacters(CancellationToken cancellationToken)
        {
            var characters = await characterService.GetByOwnerIdAsync(GetUserId(), cancellationToken);
            return Ok(characters.Select(ToResponse).ToList());
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CharacterResponse>> GetCharacter(Guid id, CancellationToken cancellationToken)
        {
            try { return Ok(ToResponse(await characterService.GetByIdAsync(GetUserId(), id, cancellationToken))); }
            catch (KeyNotFoundException) { return NotFound(); }
        }

        [HttpPost]
        public async Task<ActionResult<CharacterResponse>> CreateCharacter(CharacterRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var character = await characterService.CreateAsync(GetUserId(), request.Name, request.Type, request.Icon, request.Description, cancellationToken);
                return CreatedAtAction(nameof(GetCharacter), new { id = character.Id }, ToResponse(character));
            }
            catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<CharacterResponse>> UpdateCharacter(Guid id, CharacterRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var character = await characterService.UpdateAsync(GetUserId(), id, request.Name, request.Type, request.Icon, request.Description, cancellationToken);
                return Ok(ToResponse(character));
            }
            catch (KeyNotFoundException) { return NotFound(); }
            catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        }

        private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private static CharacterResponse ToResponse(StoryCharacter character) => new(character.Id, character.Name, character.Type, character.Icon, character.Description);
    }
}
