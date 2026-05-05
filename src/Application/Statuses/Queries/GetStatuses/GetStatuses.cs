using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Application.Common.Security;

namespace ProjectManagement.Application.Statuses.Queries.GetStatuses;

[Authorize]
public record GetStatusesQuery : IRequest<List<StatusDto>>;

public class GetStatusesQueryHandler : IRequestHandler<GetStatusesQuery, List<StatusDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetStatusesQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<StatusDto>> Handle(GetStatusesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Statuses
            .AsNoTracking()
            .ProjectTo<StatusDto>(_mapper.ConfigurationProvider)
            .OrderBy(s => s.Order)
            .ToListAsync(cancellationToken);
    }
}
