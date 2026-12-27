using System.Security.Claims;
using BikeParts.Application.Common.Models;
using BikeParts.Application.Features.Auth.Commands.Login;
using BikeParts.Application.Features.Auth.Commands.Signup;
using BikeParts.Application.Features.Auth.Queries.GetCurrentUser;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BikeParts.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(ISender sender) : ControllerBase
{
    /// <summary>Creates a new account and returns a JWT.</summary>
    [HttpPost("signup")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AuthResponse>> Signup(SignupRequest request, CancellationToken cancellationToken)
    {
        var response = await sender.Send(
            new SignupCommand(request.FullName, request.Email, request.PhoneNumber, request.Password),
            cancellationToken);

        return Ok(response);
    }

    /// <summary>Logs in with email and password and returns a JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var response = await sender.Send(
            new LoginCommand(request.Email, request.Password),
            cancellationToken);

        return Ok(response);
    }

    /// <summary>Returns the user of the current token.</summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<UserDto>> Me(CancellationToken cancellationToken)
    {
        var id = User.FindFirstValue("sub");

        if (!Guid.TryParse(id, out var userId))
        {
            return Unauthorized();
        }

        return Ok(await sender.Send(new GetCurrentUserQuery(userId), cancellationToken));
    }
}

public record SignupRequest(string FullName, string Email, string PhoneNumber, string Password);

public record LoginRequest(string Email, string Password);
