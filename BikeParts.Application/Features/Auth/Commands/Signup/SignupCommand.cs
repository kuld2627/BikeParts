using BikeParts.Application.Common.Exceptions;
using BikeParts.Application.Common.Interfaces;
using BikeParts.Application.Common.Models;
using BikeParts.Application.Common.Validation;
using BikeParts.Domain.Entities;
using MediatR;

namespace BikeParts.Application.Features.Auth.Commands.Signup;

public record SignupCommand(string FullName, string Email, string PhoneNumber, string Password)
    : IRequest<AuthResponse>;

public class SignupCommandHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService) : IRequestHandler<SignupCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(SignupCommand request, CancellationToken cancellationToken)
    {
        var fullName = request.FullName?.Trim() ?? string.Empty;
        var email = request.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        var phone = request.PhoneNumber?.Trim() ?? string.Empty;

        if (fullName.Length < 3)
        {
            throw new AppException("Enter your full name (at least 3 letters).");
        }

        if (!IsValidEmail(email))
        {
            throw new AppException("Enter a valid email address.");
        }

        if (!phone.All(char.IsAsciiDigit) || phone.Length != 10)
        {
            throw new AppException("Enter a 10 digit mobile number.");
        }

        if (!PasswordRules.IsStrong(request.Password))
        {
            throw new AppException("Use 8 or more characters with letters and numbers.");
        }

        if (await users.EmailExistsAsync(email, cancellationToken))
        {
            throw new AppException("This email is already registered. Log in instead.", 409);
        }

        var user = new User
        {
            FullName = fullName,
            Email = email,
            PhoneNumber = phone,
            PasswordHash = passwordHasher.Hash(request.Password!)
        };

        await users.AddAsync(user, cancellationToken);

        var token = jwtTokenService.CreateToken(user);

        return new AuthResponse(
            token.Token,
            token.ExpiresUtc,
            new UserDto(user.Id, user.FullName, user.Email, user.PhoneNumber));
    }

    private static bool IsValidEmail(string email)
    {
        var at = email.IndexOf('@');
        return at > 0
            && at < email.Length - 3
            && email.IndexOf('.', at) > at + 1
            && !email.Contains(' ');
    }
}
