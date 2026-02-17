using AccessRefreshTokens.Abstracts;
using AccessRefreshTokens.Database;
using AccessRefreshTokens.Options;
using Carter;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using static AccessRefreshTokens.Features.Users.UserExceptions;

namespace AccessRefreshTokens.Features.Users;

public static class LoginUser
{
    public sealed record LoginRequest(string Email, string Password);

    public static async Task<TokenResponse> Handle(LoginRequest request,AppDbContext dbContext, IOptions<JwtOptions> options)
    {
        User? user = await dbContext.Set<User>().FirstOrDefaultAsync(x => x.Email == request.Email)
            ?? throw new EmailOrPasswordInvalid(request.Email);

        var passwordHash = PasswordHasher.HashValue(request.Password);

        if(passwordHash != user.PasswordHash)
            throw new EmailOrPasswordInvalid(request.Email);

        if (!user.EmailVerified)
            throw new EmailNotValidated(request.Email);

        var accessToken = TokenGenerator.GetAccessToken(options, user);

        var refreshToken = TokenGenerator.GetRefreshToken();

        RefreshToken newRefreshToken = new()
        {
            Id = Guid.CreateVersion7(),
            Token = refreshToken,
            UserId = user.Id
        };

        dbContext.Set<RefreshToken>().Add(newRefreshToken);

        await dbContext.SaveChangesAsync();

        return new TokenResponse(accessToken, refreshToken);
    }

    public sealed class LoginEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/login", async (LoginRequest request, AppDbContext dbContext, IOptions<JwtOptions> options) =>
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
