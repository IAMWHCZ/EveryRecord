namespace EveryRecord.Application.DTOs;

public record AuthenticationResult(string AccessToken, string RefreshToken, int ExpiresIn);