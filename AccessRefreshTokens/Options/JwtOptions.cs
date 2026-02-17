using Microsoft.Extensions.Options;

namespace AccessRefreshTokens.Options;

public sealed class JwtOptions
{
    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string ExpireMinutes { get; set; } = string.Empty;
}
public sealed class JwtOptionsSetup(IConfiguration configuration) 
    : IConfigureOptions<JwtOptions>
{
    public void Configure(JwtOptions options)
    {
        configuration.GetSection("JwtOptions").Bind(options);
    }
}

