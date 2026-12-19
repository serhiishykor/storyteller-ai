using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoryTeller.Models.Family;
using StoryTeller.Services.Family;

namespace StoryTeller.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/children")]
    public class ChildController(IChildService childService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ChildProfileResponse>>> GetChildren(CancellationToken cancellationToken)
        {
            var children = await childService.GetByParentIdAsync(GetUserId(), cancellationToken);
            return Ok(children.Select(ToResponse).ToList());
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ChildProfileResponse>> GetChild(Guid id, CancellationToken cancellationToken)
        {
            try { return Ok(ToResponse(await childService.GetByIdAsync(GetUserId(), id, cancellationToken))); }
            catch (KeyNotFoundException) { return NotFound(); }
        }

        [HttpPost]
        public async Task<ActionResult<ChildProfileResponse>> CreateChild(ChildProfileRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var child = await childService.CreateAsync(GetUserId(), request.Name, request.Gender, request.Birthday, request.FavoriteTopics, request.FavoriteCharacters, cancellationToken);
                return CreatedAtAction(nameof(GetChild), new { id = child.Id }, ToResponse(child));
            }
            catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ChildProfileResponse>> UpdateChild(Guid id, ChildProfileRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var child = await childService.UpdateAsync(GetUserId(), id, request.Name, request.Gender, request.Birthday, request.FavoriteTopics, request.FavoriteCharacters, cancellationToken);
                return Ok(ToResponse(child));
            }
            catch (KeyNotFoundException) { return NotFound(); }
            catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        }

        private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private static ChildProfileResponse ToResponse(Models.Entities.Family.Child child) => new(child.Id, child.Name, child.Gender, child.Birthday, child.FavoriteTopics, child.FavoriteCharacters);
    }
}
