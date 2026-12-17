using EcommerceApi.Domain.Entities;

namespace EcommerceApi.Application.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
    (string Secret, string QrCodeUri) GenerateTwoFactorSetup(string userEmail);
    bool ValidateTwoFactorCode(string secret, string code);
}
