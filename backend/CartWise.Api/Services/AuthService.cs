using CartWise.Api.Dtos;
using CartWise.Api.Entities;
using CartWise.Api.Exceptions;
using CartWise.Api.Repositories;
using Microsoft.AspNetCore.Identity;

namespace CartWise.Api.Services;

public class AuthService(
    IUserRepository users,
    IPasswordHasher<User> passwordHasher,
    ITokenService tokens) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var email = NormalizeEmail(request.Email);

        if (await users.GetByEmailAsync(email) is not null)
            throw new ConflictException("An account with this email already exists.");

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = email,
            Role = UserRoles.User,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        users.Add(user);
        await users.SaveChangesAsync();
        return CreateResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await users.GetByEmailAsync(NormalizeEmail(request.Email));

        // Same message for both cases, so the login form does not reveal which emails are registered.
        if (user is null || !IsPasswordCorrect(user, request.Password))
            throw new UnauthorizedException("Incorrect email or password.");

        return CreateResponse(user);
    }

    public async Task<UserDto> GetUserAsync(int userId)
    {
        // The token can still be valid after the account is deleted.
        var user = await users.GetByIdAsync(userId)
            ?? throw new UnauthorizedException("This account no longer exists.");

        return ToDto(user);
    }

    private bool IsPasswordCorrect(User user, string password) =>
        passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;

    private AuthResponse CreateResponse(User user)
    {
        var (token, expiresAt) = tokens.CreateToken(user);
        return new AuthResponse(token, expiresAt, ToDto(user));
    }

    private static UserDto ToDto(User user) => new(user.Id, user.Name, user.Email, user.Role);

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
