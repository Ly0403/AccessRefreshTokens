using AccessRefreshTokens.Abstracts;
using Carter;
using System.Security.Claims;

namespace AccessRefreshTokens.Features.Users;

public static class GetUserById
{

    public static async Task<Dictionary<string, string>> Handle(ClaimsPrincipal principal) => 
        principal.Claims.ToDictionary(x => x.Type, x => x.Value);  

    public sealed class GetUserByIdEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/me", async (ClaimsPrincipal principal) =>
            {
                var result = await Handle(principal);

                ApiResponse<Dictionary<string,string>> response = new()
                {
                    Data = result,
                };

                return response;
            }).RequireAuthorization();
        }
    }
}
