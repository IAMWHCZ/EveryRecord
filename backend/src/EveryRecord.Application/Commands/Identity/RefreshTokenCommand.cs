namespace EveryRecord.Application.Commands.Identity;

public record RefreshTokenCommand(
    string AccessToken,
    string RefreshToken
    ):ICommand<AuthenticationResult>;