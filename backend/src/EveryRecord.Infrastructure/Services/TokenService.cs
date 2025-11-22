using EveryRecord.Application.Interfaces.Identity;
using EveryRecord.Infrastructure.Identity;
using EveryRecord.Shared.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EveryRecord.Application.DTOs;
using EveryRecord.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace EveryRecord.Infrastructure.Services;

public class TokenService(
    IOptions<JwtSettings> jwtSettingsOptions
) : ITokenService
{
    private readonly JwtSettings _jwtSettings = jwtSettingsOptions.Value;
    private readonly Dictionary<string, string> _refreshTokens = new();

    public string GenerateAccessToken(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName!),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("nickname", user.Nickname ?? string.Empty)
        };

        if (user.Claims.Count > 0)
        {
            user.Claims.ToList().ForEach(claim => { claims.Add(claim.ToClaim()); });
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken(User user)
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        var refreshToken = Convert.ToBase64String(randomNumber);

        // 在实际应用中，应该将刷新令牌存储在数据库中，这里简化为内存存储
        _refreshTokens[refreshToken] = user.Id.ToString();

        return refreshToken;
    }

    public string RefreshAccessToken(string refreshToken, User user)
    {
        // 验证刷新令牌是否有效
        if (!_refreshTokens.TryGetValue(refreshToken, out var value) || value != user.Id.ToString())
        {
            throw new SecurityTokenException("Invalid refresh token");
        }

        // 生成新的访问令牌
        return GenerateAccessToken(user);
    }

    public bool ValidateToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

        try
        {
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _jwtSettings.Issuer,
                ValidAudience = _jwtSettings.Audience,
                IssuerSigningKey = key
            }, out _);

            return true;
        }
        catch
        {
            return false;
        }
    }

    public BaseUser? GetUserBaseFromToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();

        try
        {
            var jwtToken = tokenHandler.ReadJwtToken(token);
            var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return new BaseUser(userId,
                    jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value ?? string.Empty,
                    jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Email)?.Value ??
                    string.Empty);
            }

            return null;
        }
        catch
        {
            return null;
        }
    }
}