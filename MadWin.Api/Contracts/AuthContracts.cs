using System.ComponentModel.DataAnnotations;

namespace MadWin.Api.Contracts;

public sealed class LoginRequest
{
    [Required, StringLength(100)]
    public string UserName { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 4)]
    public string Password { get; set; } = string.Empty;
}

public sealed record LoginResponse(string AccessToken, string TokenType, DateTimeOffset ExpiresAt, int UserId, string FullName);

public sealed record CurrentUserDto(int UserId, string UserName, string FullName);
