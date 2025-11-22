using EveryRecord.Domain.Entities.Identity;

namespace EveryRecord.Application.Interfaces.Identity;

public interface ITokenService
{
    /// <summary>
    /// 生成访问令牌
    /// </summary>
    /// <param name="user">用户实体</param>
    /// <returns>访问令牌字符串</returns>
    string GenerateAccessToken(User user);
    
    /// <summary>
    /// 生成刷新令牌
    /// </summary>
    /// <param name="user">用户实体</param>
    /// <returns>刷新令牌字符串</returns>
    string GenerateRefreshToken(User user);
    
    /// <summary>
    /// 使用刷新令牌获取新的访问令牌
    /// </summary>
    /// <param name="refreshToken">刷新令牌</param>
    /// <param name="user">用户实体</param>
    /// <returns>新的访问令牌字符串</returns>
    string RefreshAccessToken(string refreshToken, User user);
    
    /// <summary>
    /// 验证令牌的有效性
    /// </summary>
    /// <param name="token">令牌字符串</param>
    /// <returns>验证结果</returns>
    bool ValidateToken(string token);
    
    /// <summary>
    /// 从令牌中提取用户ID
    /// </summary>
    /// <param name="token">令牌字符串</param>
    /// <returns>用户ID</returns>
    BaseUser? GetUserBaseFromToken(string token);
}