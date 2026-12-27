using BikeParts.Application.Common.Models;
using BikeParts.Domain.Entities;

namespace BikeParts.Application.Common.Interfaces;

public interface IJwtTokenService
{
    JwtToken CreateToken(User user);
}
