using BikeParts.Application.Common.Exceptions;
using BikeParts.Application.Common.Interfaces;
using BikeParts.Application.Common.Models;
using MediatR;

namespace BikeParts.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;

public class LoginCommandHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService) : IRequestHandler<LoginCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email?.Trim().ToLowerInvariant() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new AppException("Enter your email and password.");
        }

        var user = await users.GetByEmailAsync(email, cancellationToken);

        if (user is null || !passwordHasher.Verify(user.PasswordHash, request.Password))
        {
            throw new AppException("Email or password is not correct.", 401);
        }

        var token = jwtTokenService.CreateToken(user);

        return new AuthResponse(
            token.Token,
            token.ExpiresUtc,
            new UserDto(user.Id, user.FullName, user.Email, user.PhoneNumber));
    }
}
