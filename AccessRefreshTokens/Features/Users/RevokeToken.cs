using AccessRefreshTokens.Abstracts;
using AccessRefreshTokens.Database;
using Carter;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AccessRefreshTokens.Features.Users;

public static class RevokeToken
{
    public static async Task Handle(Guid id, AppDbContext dbContext)
    {
        await dbContext.Set<RefreshToken>().Where(x => x.UserId == id).ExecuteDeleteAsync();
    }

    public sealed class RefreshEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/revoke", async (AppDbContext dbContext, ClaimsPrincipal principal) =>
            {
                var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                bool v = Guid.TryParse(userId, out Guid id);

                bool data = false;

                if (v)
                {
                    data = true;
                    await Handle(id, dbContext);
                }

                ApiResponse<bool> response = new()
                {
                    Data = data,
                    IsSuccess = data
                };

                return response;
            }).RequireAuthorization();
        }
    }
}
