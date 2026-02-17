namespace AccessRefreshTokens.Features.Users;

public sealed record TokenResponse(string AccessToken, string RefreshToken);