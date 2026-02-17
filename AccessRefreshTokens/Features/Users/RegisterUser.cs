using AccessRefreshTokens.Abstracts;
using AccessRefreshTokens.Database;
using Carter;
using Microsoft.EntityFrameworkCore;
using static AccessRefreshTokens.Features.Users.UserExceptions;

namespace AccessRefreshTokens.Features.Users;

public static class RegisterUser
{
    public sealed record RegisterRequest(string Email, string Password);

    public static async Task<Guid> Handle(RegisterRequest request,AppDbContext dbContext)
    {
        User? user = await dbContext.Set<User>().FirstOrDefaultAsync(x => x.Email == request.Email);
        if (user is not null)
            throw new EmailAlreadyRegisteredException(request.Email);

        User newUser = new()
        {
            Id = Guid.CreateVersion7(),
            Email = request.Email,
            PasswordHash = PasswordHasher.HashValue(request.Password)
        };

        dbContext.Set<User>().Add(newUser);
        await dbContext.SaveChangesAsync();
        return newUser.Id;
    }

    public sealed class RegisterEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/register", async (RegisterRequest request, AppDbContext dbContext) =>
            {
                var result = await Handle(request, dbContext);

                ApiResponse<Guid> response = new()
                {
                    Data = result,
                };

                return response;
            });
        }
    }
}
