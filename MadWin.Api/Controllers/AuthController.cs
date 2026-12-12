using System.Security.Claims;
using MadWin.Api.Auth;
using MadWin.Api.Contracts;
using MadWin.Application.DTOs.Account;
using MadWin.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace MadWin.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IUserService _users;
    private readonly TokenService _tokens;

    public AuthController(IUserService users, TokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    /// <summary>ورود با نام کاربری/رمز و دریافت توکن JWT.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var result = await _users.LoginAsync(new LoginResultDto
        {
            UserName = request.UserName,
            Password = request.Password
        });

        if (result is null)
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "ورود ناموفق",
                Detail = "نام کاربری یا رمز عبور درست نیست."
            });
        }

        var (token, expiresAt) = _tokens.Create(result);

        return Ok(new LoginResponse(token, "Bearer", expiresAt, result.Id, result.FullName));
    }

    /// <summary>اطلاعات کاربری که توکن فعلی به آن تعلق دارد.</summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType<CurrentUserDto>(StatusCodes.Status200OK)]
    public ActionResult<CurrentUserDto> Me()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Ok(new CurrentUserDto(
            int.TryParse(id, out var userId) ? userId : 0,
            User.Identity?.Name ?? string.Empty,
            User.FindFirstValue("fullName") ?? string.Empty));
    }
}
