using DinnerHost.Application.Services;
using DinnerHost.Contract.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace DinnerHost.Api.Controllers;

[ApiController]
[Route("/api/auth")]
public class AuthenticationController : ControllerBase
{
    
    private readonly IAuthenticationService _authenticationService;

    public AuthenticationController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    #region POST

    [HttpPost("register")]
    public async Task<ActionResult<AuthenticationResponse>> Register(RegisterRequest request)
    {
        var result = await _authenticationService.Register(request.FirstName, request.LastName, request.Email, request.Password);

        var authResult = new AuthenticationResponse(
            result.Id,
            result.FirstName,
            result.LastName,
            result.Email,
            result.Token
        );

        return Ok(authResult);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthenticationResponse>> Login(LoginRequest request)
    {
        var result = await _authenticationService.Login(request.Email, request.Password);

        var authResult = new AuthenticationResponse(
            result.Id,
            result.FirstName,
            result.LastName,
            result.Email,
            result.Token
        );

        return Ok(authResult);
    }

    #endregion


}