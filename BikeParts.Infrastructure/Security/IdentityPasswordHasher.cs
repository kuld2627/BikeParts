using BikeParts.Application.Common.Interfaces;
using BikeParts.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace BikeParts.Infrastructure.Security;

public class IdentityPasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(new User(), password);

    public bool Verify(string passwordHash, string password) =>
        _hasher.VerifyHashedPassword(new User(), passwordHash, password) != PasswordVerificationResult.Failed;
}
