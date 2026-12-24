using System.ComponentModel.DataAnnotations;

namespace CartWise.Api.Dtos;

/// <summary>There is no Role here on purpose, so nobody can register themselves as an admin.</summary>
public class RegisterRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8), MaxLength(100)]
    public string Password { get; set; } = string.Empty;
}

public class LoginRequest
{
    [Required, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Password { get; set; } = string.Empty;
}

public record UserDto(int Id, string Name, string Email, string Role);

/// <summary>Returned after register and login. The client sends the token with later requests.</summary>
public record AuthResponse(string Token, DateTime ExpiresAt, UserDto User);
