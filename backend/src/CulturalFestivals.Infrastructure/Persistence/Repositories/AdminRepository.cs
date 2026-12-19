using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Admin.DTOs;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CulturalFestivals.Infrastructure.Persistence.Repositories;

public sealed class AdminRepository(ApplicationDbContext context) : IAdminRepository
{
    public async Task<AdminDashboardOverviewDto> GetOverviewAsync(CancellationToken cancellationToken = default)
    {
        var totalUsers = await context.Users.CountAsync(cancellationToken);
        var totalHosts = await context.HostProfiles.CountAsync(cancellationToken);
        var pendingHosts = await context.HostProfiles.CountAsync(h => h.ApprovalStatus == ApprovalStatus.Pending, cancellationToken);
        var totalFestivals = await context.Festivals.CountAsync(cancellationToken);
        var pendingFestivals = await context.Festivals.CountAsync(f => f.Status == FestivalStatus.PendingApproval, cancellationToken);
        var totalBookings = await context.Bookings.CountAsync(cancellationToken);
        var confirmedBookings = await context.Bookings.CountAsync(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Completed, cancellationToken);

        var paymentTotals = await context.Payments
            .Where(p => p.Status == PaymentStatus.Succeeded || p.Status == PaymentStatus.PartiallyRefunded)
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Gross = g.Sum(p => p.Amount),
                Revenue = g.Sum(p => p.PlatformCommissionAmount)
            })
            .FirstOrDefaultAsync(cancellationToken);

        var setting = await context.PlatformSettings.FirstOrDefaultAsync(cancellationToken);
        var openDisputes = await context.Disputes.CountAsync(d => d.Status == DisputeStatus.Open || d.Status == DisputeStatus.UnderReview, cancellationToken);
        var pendingPayouts = await context.HostPayouts.CountAsync(p => p.Status == PayoutStatus.Pending, cancellationToken);

        return new AdminDashboardOverviewDto(
            totalUsers,
            totalHosts,
            pendingHosts,
            totalFestivals,
            pendingFestivals,
            totalBookings,
            confirmedBookings,
            paymentTotals?.Gross ?? 0m,
            paymentTotals?.Revenue ?? 0m,
            setting?.DefaultCommissionPercent ?? 10.00m,
            openDisputes,
            pendingPayouts);
    }

    public async Task<PagedResult<AdminUserDto>> GetUsersAsync(
        string? role,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.Users
            .AsNoTracking()
            .Include(u => u.Role)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(role))
        {
            query = query.Where(u => u.Role.Name == role);
        }

        query = query.OrderByDescending(u => u.CreatedAt);
        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new AdminUserDto(
                u.Id,
                u.Email,
                u.FirstName + " " + u.LastName,
                u.Role.Name,
                u.IsActive,
                u.IsSuspended,
                u.SuspendedReason,
                u.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<AdminUserDto>(items, pageNumber, pageSize, total);
    }

    public async Task<PagedResult<DisputeDto>> GetDisputesAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.Disputes
            .AsNoTracking()
            .Include(d => d.Booking)
            .Include(d => d.RaisedByUser)
            .OrderByDescending(d => d.CreatedAt);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new DisputeDto(
                d.Id,
                d.BookingId,
                d.Booking.BookingReference,
                d.RaisedByUser.Email,
                d.Subject,
                d.Description,
                d.Status.ToString(),
                d.ResolutionNotes,
                d.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<DisputeDto>(items, pageNumber, pageSize, total);
    }

    public async Task<PagedResult<AdminPayoutDto>> GetPendingPayoutsAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.HostPayouts
            .AsNoTracking()
            .Include(p => p.Host).ThenInclude(h => h.User)
            .Where(p => p.Status == PayoutStatus.Pending || p.Status == PayoutStatus.Processing)
            .OrderBy(p => p.RequestedAt);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new AdminPayoutDto(
                p.Id,
                p.HostId,
                p.Host.OrganizationName ?? (p.Host.User.FirstName + " " + p.Host.User.LastName),
                p.RequestedAmount,
                p.Currency,
                p.PaymentProvider.ToString(),
                p.Status.ToString(),
                p.RequestedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<AdminPayoutDto>(items, pageNumber, pageSize, total);
    }

    public Task<Dispute?> GetDisputeByIdAsync(Guid disputeId, CancellationToken cancellationToken = default)
        => context.Disputes.FirstOrDefaultAsync(d => d.Id == disputeId, cancellationToken);

    public Task<HostPayout?> GetPayoutByIdAsync(Guid payoutId, CancellationToken cancellationToken = default)
        => context.HostPayouts.FirstOrDefaultAsync(p => p.Id == payoutId, cancellationToken);
}
