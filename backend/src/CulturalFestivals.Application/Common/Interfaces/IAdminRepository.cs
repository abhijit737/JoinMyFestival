using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Admin.DTOs;
using CulturalFestivals.Domain.Entities;

namespace CulturalFestivals.Application.Common.Interfaces;

public interface IAdminRepository
{
    Task<AdminDashboardOverviewDto> GetOverviewAsync(CancellationToken cancellationToken = default);
    Task<PagedResult<AdminUserDto>> GetUsersAsync(string? role, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<PagedResult<DisputeDto>> GetDisputesAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<PagedResult<AdminPayoutDto>> GetPendingPayoutsAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<Dispute?> GetDisputeByIdAsync(Guid disputeId, CancellationToken cancellationToken = default);
    Task<HostPayout?> GetPayoutByIdAsync(Guid payoutId, CancellationToken cancellationToken = default);
}
