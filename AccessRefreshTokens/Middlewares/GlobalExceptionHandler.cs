using AccessRefreshTokens.Abstracts;
using Microsoft.AspNetCore.Diagnostics;

namespace AccessRefreshTokens.Middlewares;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, 
        Exception exception, 
        CancellationToken cancellationToken)
    {
        string error = exception switch
        {
            Abstracts.ApplicationException => exception.Message,
            _ => "Something wrong has happened."
        };


        int statusCode = exception switch
        {
            Abstracts.ApplicationException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        ApiResponse response = new()
        {
            Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}",
            TraceId = httpContext.TraceIdentifier,
            RequestId = httpContext.Connection.Id,
            Status = statusCode,
            Error = error
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken: cancellationToken);

        return true;
    }
}
