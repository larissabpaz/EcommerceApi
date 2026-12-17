using EcommerceApi.Application.DTOs.Auth;
using EcommerceApi.Application.Interfaces;
using EcommerceApi.Domain.Entities;
using EcommerceApi.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Application.Services;

public class AuthService(IAppDbContext context, ITokenService tokenService)
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var emailExists = await context.Users.AnyAsync(u => u.Email == request.Email.ToLower().Trim(), ct);
        if (emailExists)
            throw new DomainException("Este e-mail já está cadastrado.");

        var passwordHash = tokenService.HashPassword(request.Password);
        var user = new User(request.FullName, request.Email, passwordHash, request.Role);

        context.Users.Add(user);
        return await GenerateTokensForUserAsync(user, ct);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == request.Email.ToLower().Trim(), ct)
            ?? throw new DomainException("E-mail ou senha inválidos.");

        if (!tokenService.VerifyPassword(request.Password, user.PasswordHash))
            throw new DomainException("E-mail ou senha inválidos.");

        if (user.TwoFactorEnabled)
        {
            if (string.IsNullOrWhiteSpace(request.TwoFactorCode))
                return new AuthResponse(string.Empty, string.Empty, DateTime.MinValue, RequiresTwoFactor: true);

            if (!tokenService.ValidateTwoFactorCode(user.TwoFactorSecret!, request.TwoFactorCode))
                throw new DomainException("Código 2FA inválido.");
        }

        return await GenerateTokensForUserAsync(user, ct);
    }

    public async Task<AuthResponse> RefreshTokenAsync(string token, CancellationToken ct = default)
    {
        var storedToken = await context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == token, ct)
            ?? throw new DomainException("Refresh token inválido.");

        if (!storedToken.IsActive || storedToken.User is null)
            throw new DomainException("Refresh token expirado ou revogado.");

        storedToken.Revoke();
        return await GenerateTokensForUserAsync(storedToken.User, ct);
    }

    public async Task<TwoFactorSetupResponse> SetupTwoFactorAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw new DomainException("Usuário não encontrado.");

        var (secret, qrCodeUri) = tokenService.GenerateTwoFactorSetup(user.Email);
        user.EnableTwoFactor(secret);
        await context.SaveChangesAsync(ct);

        return new TwoFactorSetupResponse(secret, qrCodeUri);
    }

    private async Task<AuthResponse> GenerateTokensForUserAsync(User user, CancellationToken ct)
    {
        var accessToken = tokenService.GenerateAccessToken(user);
        var refreshTokenString = tokenService.GenerateRefreshToken();
        var expiresAt = DateTime.UtcNow.AddHours(2);

        var refreshToken = new RefreshToken(user.Id, refreshTokenString, DateTime.UtcNow.AddDays(7));
        context.RefreshTokens.Add(refreshToken);

        await context.SaveChangesAsync(ct);

        return new AuthResponse(accessToken, refreshTokenString, expiresAt);
    }
}
