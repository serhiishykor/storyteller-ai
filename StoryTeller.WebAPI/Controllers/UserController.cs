using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoryTeller.Models.Family;
using StoryTeller.Models.Entities.Family;
using StoryTeller.Services.Family;

namespace StoryTeller.WebAPI.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController(IUserService userService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<UserResponse>> Register(RegisterRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await userService.RegisterAsync(request.Name, request.Email, request.Password, cancellationToken);
                await SignIn(user);
                return Created("/api/users/profile", ToResponse(user));
            }
            catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await userService.LoginAsync(request.Email, request.Password, cancellationToken);
                await SignIn(user);
                return Ok(ToResponse(user));
            }
            catch (UnauthorizedAccessException ex) { return Unauthorized(new { message = ex.Message }); }
        }

        [Authorize, HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return NoContent();
        }

        [Authorize, HttpGet("profile")]
        public async Task<ActionResult<UserResponse>> GetProfile(CancellationToken cancellationToken)
        {
            var user = await userService.GetByIdAsync(GetUserId(), cancellationToken);
            return Ok(ToResponse(user));
        }

        [Authorize, HttpPut("profile")]
        public async Task<ActionResult<UserResponse>> UpdateProfile(UpdateProfileRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await userService.UpdateProfileAsync(GetUserId(), request.Name, request.Email, request.Password, cancellationToken);
                return Ok(ToResponse(user));
            }
            catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
        }

        private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        private async Task SignIn(User user)
        {
            var identity = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Name, user.Name), new Claim(ClaimTypes.Email, user.Email)], CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        }

        private static UserResponse ToResponse(User user) => new(user.Id, user.Name, user.Email);
    }
}
