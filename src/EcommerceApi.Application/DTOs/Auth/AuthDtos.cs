using EcommerceApi.Domain.Enums;

namespace EcommerceApi.Application.DTOs.Auth;

public record RegisterRequest(
    string FullName,
    string Email,
    string Password,
    UserRole Role = UserRole.Customer);

public record LoginRequest(
    string Email,
    string Password,
    string? TwoFactorCode = null);

public record RefreshTokenRequest(string RefreshToken);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    bool RequiresTwoFactor = false);

public record TwoFactorSetupResponse(
    string SecretKey,
    string QrCodeUri);
