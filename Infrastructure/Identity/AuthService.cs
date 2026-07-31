using Application.DTOs.Identity;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasherService _passwordHasher;

    public AuthService(
        ApplicationDbContext context,
        IJwtService jwtService,
        IPasswordHasherService passwordHasher)
    {
        _context = context;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user == null)
        {
            return null;
        }

        if (!user.IsActive)
        {
            return null;
        }

        var passwordValid = _passwordHasher.VerifyPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (!passwordValid)
        {
            return null;
        }

        var response = _jwtService.GenerateToken(user);

        var refreshToken = CreateRefreshToken();

        user.RefreshTokens.Add(refreshToken);

        await _context.SaveChangesAsync();

        response.RefreshToken = refreshToken.Token;
        response.RefreshTokenExpiresAt = refreshToken.ExpiresOn;

        return response;
    }

    public async Task<LoginResponse?> RefreshTokenAsync(
        RefreshTokenRequest request)
    {
        var refreshToken = await _context.RefreshTokens
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Token == request.RefreshToken);

        if (refreshToken == null)
        {
            return null;
        }

        if (refreshToken.RevokedOn.HasValue)
        {
            return null;
        }

        if (refreshToken.ExpiresOn <= DateTime.UtcNow)
        {
            return null;
        }

        if (!refreshToken.User.IsActive)
        {
            return null;
        }

        // Revoke the old refresh token
        refreshToken.RevokedOn = DateTime.UtcNow;

        var response = _jwtService.GenerateToken(
            refreshToken.User);

        // Generate a new refresh token
        var newRefreshToken = CreateRefreshToken();

        refreshToken.User.RefreshTokens.Add(newRefreshToken);

        await _context.SaveChangesAsync();

        response.RefreshToken = newRefreshToken.Token;
        response.RefreshTokenExpiresAt =
            newRefreshToken.ExpiresOn;

        return response;
    }

    private static RefreshToken CreateRefreshToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);

        return new RefreshToken
        {
            Token = Convert.ToBase64String(randomBytes),

            CreatedOn = DateTime.UtcNow,

            ExpiresOn = DateTime.UtcNow.AddDays(7)
        };
    }
    public async Task<bool> RegisterAsync(RegisterRequest request)
    {
        var usernameExists = await _context.Users
            .AnyAsync(u => u.Username == request.Username);

        if (usernameExists)
        {
            return false;
        }

        var user = new User
        {
            Username = request.Username,
            Role = "User",
            IsActive = true,
            CreatedOn = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            request.Password);

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        return true;
    }
}