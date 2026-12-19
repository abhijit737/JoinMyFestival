using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Admin.DTOs;
using MediatR;

namespace CulturalFestivals.Application.Features.Admin.Queries;

public sealed record GetAdminOverviewQuery : IRequest<AdminDashboardOverviewDto>;

public sealed class GetAdminOverviewQueryHandler(IAdminRepository adminRepository)
    : IRequestHandler<GetAdminOverviewQuery, AdminDashboardOverviewDto>
{
    public Task<AdminDashboardOverviewDto> Handle(GetAdminOverviewQuery request, CancellationToken cancellationToken)
        => adminRepository.GetOverviewAsync(cancellationToken);
}

public sealed record GetAdminUsersQuery(string? Role = null, int PageNumber = 1, int PageSize = 20)
    : IRequest<PagedResult<AdminUserDto>>;

public sealed class GetAdminUsersQueryHandler(IAdminRepository adminRepository)
    : IRequestHandler<GetAdminUsersQuery, PagedResult<AdminUserDto>>
{
    public Task<PagedResult<AdminUserDto>> Handle(GetAdminUsersQuery request, CancellationToken cancellationToken)
        => adminRepository.GetUsersAsync(request.Role, Math.Max(1, request.PageNumber), Math.Clamp(request.PageSize, 1, 100), cancellationToken);
}

public sealed record GetDisputesQuery(int PageNumber = 1, int PageSize = 20)
    : IRequest<PagedResult<DisputeDto>>;

public sealed class GetDisputesQueryHandler(IAdminRepository adminRepository)
    : IRequestHandler<GetDisputesQuery, PagedResult<DisputeDto>>
{
    public Task<PagedResult<DisputeDto>> Handle(GetDisputesQuery request, CancellationToken cancellationToken)
        => adminRepository.GetDisputesAsync(Math.Max(1, request.PageNumber), Math.Clamp(request.PageSize, 1, 100), cancellationToken);
}

public sealed record GetPendingPayoutsQuery(int PageNumber = 1, int PageSize = 20)
    : IRequest<PagedResult<AdminPayoutDto>>;

public sealed class GetPendingPayoutsQueryHandler(IAdminRepository adminRepository)
    : IRequestHandler<GetPendingPayoutsQuery, PagedResult<AdminPayoutDto>>
{
    public Task<PagedResult<AdminPayoutDto>> Handle(GetPendingPayoutsQuery request, CancellationToken cancellationToken)
        => adminRepository.GetPendingPayoutsAsync(Math.Max(1, request.PageNumber), Math.Clamp(request.PageSize, 1, 100), cancellationToken);
}
