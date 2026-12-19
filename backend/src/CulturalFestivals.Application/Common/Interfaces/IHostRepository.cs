using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Hosts.DTOs;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Application.Common.Interfaces;

public interface IHostRepository
{
    Task<HostProfile?> GetByUserIdWithUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<HostProfile?> GetByIdWithUserAsync(Guid hostId, CancellationToken cancellationToken = default);
    Task<PagedResult<HostProfile>> GetByApprovalStatusAsync(
        ApprovalStatus status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<HostDashboardDto> GetDashboardAsync(Guid hostId, CancellationToken cancellationToken = default);
    Task<decimal> GetAvailablePayoutBalanceAsync(Guid hostId, CancellationToken cancellationToken = default);
    Task<PagedResult<HostPayoutDto>> GetPayoutsByHostIdAsync(Guid hostId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<Review?> GetReviewWithFestivalAsync(Guid reviewId, CancellationToken cancellationToken = default);
}
