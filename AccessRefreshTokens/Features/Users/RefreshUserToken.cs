using AccessRefreshTokens.Abstracts;
using AccessRefreshTokens.Database;
using AccessRefreshTokens.Options;
using Carter;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using static AccessRefreshTokens.Features.Users.UserExceptions;

namespace AccessRefreshTokens.Features.Users;

public static class RefreshUserToken
{
    public sealed record RefreshRequest(string Token);

    public static async Task<TokenResponse> Handle(RefreshRequest request,AppDbContext dbContext, IOptions<JwtOptions> options)
    {
        RefreshToken? token = await dbContext
                .Set<RefreshToken>()
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Token == request.Token)
            ?? throw new RefreshTokenNotFoundOrExpired();

        if(DateTime.UtcNow > token.ExpireOnUtc)
            throw new RefreshTokenNotFoundOrExpired();

        var accessToken = TokenGenerator.GetAccessToken(options, token.User);

        var refreshToken = TokenGenerator.GetRefreshToken();

        token.Token = refreshToken;

        token.ExpireOnUtc = DateTime.UtcNow.AddDays(1);

        dbContext.Set<RefreshToken>().Update(token);

        await dbContext.SaveChangesAsync();

        return new TokenResponse(accessToken, refreshToken);
    }

    public sealed class RefreshEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/refresh", async (RefreshRequest request, AppDbContext dbContext, IOptions<JwtOptions> options) =>
            {
                var result = await Handle(request, dbContext, options);

                ApiResponse<TokenResponse> response = new()
                {
                    Data = result,
                };

                return response;
            });
        }
    }
}
