
using BlogApi.DTOs;
using BlogApi.Entities;
using BlogApi.Interfaces;

namespace BlogApi.Application.Services;

// SRP: Only auth business logic. DIP: depends on abstractions.
public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly IJwtService _jwt;

    public AuthService(IUnitOfWork uow, IJwtService jwt)
    {
        _uow = uow;
        _jwt = jwt;
    }

    public async Task<AuthResultDto?> RegisterAsync(RegisterRequest request)
    {
        var existing = await _uow.Users.FindAsync(u => u.Email == request.Email);
        if (existing.Any()) return null; // Email taken

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        await _uow.Users.AddAsync(user);
        await _uow.SaveChangesAsync();

        return new AuthResultDto(_jwt.GenerateToken(user), user.Username, user.Email);
    }

    public async Task<AuthResultDto?> LoginAsync(LoginRequest request)
    {
        var users = await _uow.Users.FindAsync(u => u.Email == request.Email);
        var user = users.FirstOrDefault();

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return null;

        return new AuthResultDto(_jwt.GenerateToken(user), user.Username, user.Email);
    }
}