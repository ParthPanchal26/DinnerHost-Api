namespace DinnerHost.Application.Services;

public class AuthenticationService : IAuthenticationService
{
    public async Task<AuthenticationResult> Login(string email, string password)
    {
        return new AuthenticationResult
        (
            Guid.NewGuid(),
            "firstname",
            "lastname",
            email,
            "token"
        );
    }

    public async Task<AuthenticationResult> Register(string firstname, string lastname, string email, string password)
    {
        return new AuthenticationResult
        (
            Guid.NewGuid(),
            firstname,
            lastname,
            email,
            "token"
        );
    }
}