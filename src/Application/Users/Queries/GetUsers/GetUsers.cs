using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Application.Common.Models;
using ProjectManagement.Application.Common.Security;

namespace ProjectManagement.Application.Users.Queries.GetUsers;

[Authorize]
public record GetUsersQuery : IRequest<IList<UserDto>>;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, IList<UserDto>>
{
    private readonly IIdentityService _identityService;

    public GetUsersQueryHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<IList<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        return await _identityService.GetUsersAsync();
    }
}
