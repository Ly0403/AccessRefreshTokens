using ApplicationException = AccessRefreshTokens.Abstracts.ApplicationException;

namespace AccessRefreshTokens.Features.Users;

public sealed class UserExceptions
{
    public sealed class EmailAlreadyRegisteredException(string Email) 
        : ApplicationException($"{Email} email is aready registered");
    public sealed class EmailOrPasswordInvalid(string Email)
        : ApplicationException($"{Email} email or password entered is not valid");
    public sealed class EmailNotValidated(string Email)
        : ApplicationException($"{Email} email is not validated");
    public sealed class RefreshTokenNotFoundOrExpired()
        : ApplicationException($"The refresh token provided is not valid or expired");
}
