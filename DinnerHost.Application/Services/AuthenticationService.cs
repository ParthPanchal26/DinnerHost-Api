using DinnerHost.Application.Common.Interface.Authentication;
using DinnerHost.Application.Common.Interface.Persistance;
using DinnerHost.Domain.Entities;

namespace DinnerHost.Application.Services;

public class AuthenticationService : IAuthenticationService
{

    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IUserRepository _userRepository;

    public AuthenticationService(
        IJwtTokenGenerator jwtTokenGenerator, 
        IUserRepository userRepository)
    {
        _jwtTokenGenerator = jwtTokenGenerator;
        _userRepository = userRepository;
    }

    public async Task<AuthenticationResult> Login(string email, string password)
    {

        var user = await _userRepository.GetUserByEmail(email);

        if(user is null)
        {
            throw new Exception("User not found.");
        }

        if(user.Password != password)
        {
            throw new Exception("Invalid credentials");
        }

        var token = _jwtTokenGenerator.GenerateToken(user.Id, user.FirstName, user.LastName);

        return new AuthenticationResult
        (
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email,
            token
        );
    }

    public async Task<AuthenticationResult> Register(string firstname, string lastname, string email, string password)
    {

        if(await _userRepository.GetUserByEmail(email) is not null)
        {
            throw new Exception("User with same email already exists.");
        }

        var user = new User
        {
            FirstName = firstname,
            LastName = lastname,
            Email = email,
            Password = password
        };
        
        await _userRepository.Add(user);

        var token = _jwtTokenGenerator.GenerateToken(user.Id, firstname, lastname);
        
        return new AuthenticationResult
        (
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email,
            token
        );
    }
}