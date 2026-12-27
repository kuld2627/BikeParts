namespace BikeParts.Application.Common.Models;

public record JwtToken(string Token, DateTime ExpiresUtc);
