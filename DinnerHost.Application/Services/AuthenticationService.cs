using DinnerHost.Application.Common.Interface.Authentication;

namespace DinnerHost.Application.Services;

public class AuthenticationService : IAuthenticationService
{

    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthenticationService(IJwtTokenGenerator jwtTokenGenerator)
    {
        _jwtTokenGenerator = jwtTokenGenerator;
    }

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
        
        var userId = Guid.NewGuid();

        var token = _jwtTokenGenerator.GenerateToken(userId, firstname, lastname);
        
        return new AuthenticationResult
        (
            Guid.NewGuid(),
            firstname,
            lastname,
            email,
            token
        );
    }
}