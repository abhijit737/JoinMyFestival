using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Hosts.DTOs;
using CulturalFestivals.Domain.Common;
using MediatR;

namespace CulturalFestivals.Application.Features.Hosts.Queries;

public sealed record GetHostDashboardQuery : IRequest<HostDashboardDto>;

public sealed class GetHostDashboardQueryHandler(
    ICurrentUserService currentUserService,
    IHostRepository hostRepository)
    : IRequestHandler<GetHostDashboardQuery, HostDashboardDto>
{
    public async Task<HostDashboardDto> Handle(GetHostDashboardQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();
        var host = await hostRepository.GetByUserIdWithUserAsync(userId, cancellationToken)
            ?? throw new NotFoundException("HostProfile", userId);

        return await hostRepository.GetDashboardAsync(host.Id, cancellationToken);
    }
}

public sealed record GetMyPayoutsQuery(int PageNumber = 1, int PageSize = 20)
    : IRequest<PagedResult<HostPayoutDto>>;

public sealed class GetMyPayoutsQueryHandler(
    ICurrentUserService currentUserService,
    IHostRepository hostRepository)
    : IRequestHandler<GetMyPayoutsQuery, PagedResult<HostPayoutDto>>
{
    public async Task<PagedResult<HostPayoutDto>> Handle(GetMyPayoutsQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();
        var host = await hostRepository.GetByUserIdWithUserAsync(userId, cancellationToken)
            ?? throw new NotFoundException("HostProfile", userId);

        return await hostRepository.GetPayoutsByHostIdAsync(
            host.Id, Math.Max(1, request.PageNumber), Math.Clamp(request.PageSize, 1, 100), cancellationToken);
    }
}
