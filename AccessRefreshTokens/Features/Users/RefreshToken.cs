namespace AccessRefreshTokens.Features.Users;

public sealed class RefreshToken
{
    public Guid Id { get; set; }
    public string Token { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public User User { get; set; }
    public DateTime ExpireOnUtc { get; set; } = DateTime.UtcNow.AddDays(1);
}
