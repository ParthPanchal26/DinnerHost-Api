namespace DinnerHost.Application.Services;

public interface IAuthenticationService
{
    Task<AuthenticationResult> Login(string email, string password);
    Task<AuthenticationResult> Register(string firstname, string lastname, string email, string password);

}