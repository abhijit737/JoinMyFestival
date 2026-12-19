using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Hosts.DTOs;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CulturalFestivals.Infrastructure.Persistence.Repositories;

public sealed class HostRepository(ApplicationDbContext context) : IHostRepository
{
    public async Task<HostProfile?> GetByUserIdWithUserAsync(Guid userId, CancellationToken cancellationToken = default)
        => await context.HostProfiles
            .Include(h => h.User)
            .FirstOrDefaultAsync(h => h.UserId == userId, cancellationToken);

    public async Task<HostProfile?> GetByIdWithUserAsync(Guid hostId, CancellationToken cancellationToken = default)
        => await context.HostProfiles
            .Include(h => h.User)
            .FirstOrDefaultAsync(h => h.Id == hostId, cancellationToken);

    public async Task<PagedResult<HostProfile>> GetByApprovalStatusAsync(
        ApprovalStatus status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.HostProfiles
            .AsNoTracking()
            .Include(h => h.User)
            .Where(h => h.ApprovalStatus == status)
            .OrderBy(h => h.CreatedAt);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<HostProfile>(items, pageNumber, pageSize, totalCount);
    }

    public async Task<HostDashboardDto> GetDashboardAsync(Guid hostId, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var totalFestivals = await context.Festivals.CountAsync(f => f.HostId == hostId, cancellationToken);
        var activeFestivals = await context.Festivals.CountAsync(f => f.HostId == hostId && f.Status == FestivalStatus.Published, cancellationToken);
        var totalBookings = await context.Bookings.CountAsync(b => b.Festival.HostId == hostId, cancellationToken);
        var upcomingEvents = await context.FestivalSchedules.CountAsync(
            s => s.Festival.HostId == hostId && s.Festival.Status == FestivalStatus.Published && s.IsActive && s.EndDate >= today,
            cancellationToken);

        var paymentSummary = await context.Payments
            .Where(p => p.Booking.Festival.HostId == hostId &&
                        (p.Status == PaymentStatus.Succeeded || p.Status == PaymentStatus.PartiallyRefunded))
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Gross = g.Sum(p => p.Amount),
                Commission = g.Sum(p => p.PlatformCommissionAmount),
                Net = g.Sum(p => p.HostEarningsAmount)
            })
            .FirstOrDefaultAsync(cancellationToken);

        var pendingPayouts = await context.HostPayouts
            .Where(p => p.HostId == hostId && (p.Status == PayoutStatus.Pending || p.Status == PayoutStatus.Processing))
            .SumAsync(p => (decimal?)p.RequestedAmount, cancellationToken) ?? 0m;

        var paidPayouts = await context.HostPayouts
            .Where(p => p.HostId == hostId && p.Status == PayoutStatus.Paid)
            .SumAsync(p => (decimal?)p.RequestedAmount, cancellationToken) ?? 0m;

        var netEarnings = paymentSummary?.Net ?? 0m;
        var available = Math.Max(0m, netEarnings - pendingPayouts - paidPayouts);

        return new HostDashboardDto(
            totalFestivals,
            activeFestivals,
            totalBookings,
            upcomingEvents,
            paymentSummary?.Gross ?? 0m,
            paymentSummary?.Commission ?? 0m,
            netEarnings,
            pendingPayouts,
            available);
    }

    public async Task<decimal> GetAvailablePayoutBalanceAsync(Guid hostId, CancellationToken cancellationToken = default)
    {
        var dashboard = await GetDashboardAsync(hostId, cancellationToken);
        return dashboard.AvailableForPayout;
    }

    public async Task<PagedResult<HostPayoutDto>> GetPayoutsByHostIdAsync(
        Guid hostId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.HostPayouts
            .AsNoTracking()
            .Where(p => p.HostId == hostId)
            .OrderByDescending(p => p.RequestedAt);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new HostPayoutDto(
                p.Id,
                p.RequestedAmount,
                p.Currency,
                p.PaymentProvider.ToString(),
                p.Status.ToString(),
                p.AdminNotes,
                p.RequestedAt,
                p.ProcessedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<HostPayoutDto>(items, pageNumber, pageSize, total);
    }

    public Task<Review?> GetReviewWithFestivalAsync(Guid reviewId, CancellationToken cancellationToken = default)
        => context.Reviews
            .Include(r => r.Festival).ThenInclude(f => f.Host)
            .FirstOrDefaultAsync(r => r.Id == reviewId, cancellationToken);
}
