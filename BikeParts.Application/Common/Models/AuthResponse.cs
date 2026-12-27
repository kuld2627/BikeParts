namespace BikeParts.Application.Common.Models;

public record AuthResponse(string Token, DateTime ExpiresUtc, UserDto User);
