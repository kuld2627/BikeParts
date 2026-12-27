using BikeParts.Application.Common.Exceptions;
using BikeParts.Application.Common.Interfaces;
using BikeParts.Application.Common.Models;
using MediatR;

namespace BikeParts.Application.Features.Auth.Queries.GetCurrentUser;

public record GetCurrentUserQuery(Guid UserId) : IRequest<UserDto>;

public class GetCurrentUserQueryHandler(IUserRepository users)
    : IRequestHandler<GetCurrentUserQuery, UserDto>
{
    public async Task<UserDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new AppException("User not found.", 404);

        return new UserDto(user.Id, user.FullName, user.Email, user.PhoneNumber);
    }
}
