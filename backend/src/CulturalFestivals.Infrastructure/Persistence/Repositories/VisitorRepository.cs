using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CulturalFestivals.Infrastructure.Persistence.Repositories;

public sealed class VisitorRepository(ApplicationDbContext context) : IVisitorRepository
{
    public Task<VisitorProfile?> GetByUserIdWithUserAsync(Guid userId, CancellationToken cancellationToken = default)
        => context.VisitorProfiles
            .Include(v => v.User)
            .FirstOrDefaultAsync(v => v.UserId == userId, cancellationToken);

    public Task<Booking?> GetBookingForReviewOrDisputeAsync(Guid bookingId, CancellationToken cancellationToken = default)
        => context.Bookings
            .Include(b => b.Visitor)
            .Include(b => b.Festival).ThenInclude(f => f.Host)
            .FirstOrDefaultAsync(b => b.Id == bookingId, cancellationToken);

    public Task<bool> ReviewExistsForBookingAsync(Guid bookingId, CancellationToken cancellationToken = default)
        => context.Reviews.AnyAsync(r => r.BookingId == bookingId, cancellationToken);

    public async Task RecalculateFestivalAndHostRatingsAsync(
        Guid festivalId,
        Guid hostId,
        CancellationToken cancellationToken = default)
    {
        var festStats = await context.Reviews
            .Where(r => r.FestivalId == festivalId && r.IsVisible)
            .GroupBy(_ => 1)
            .Select(g => new { Avg = g.Average(r => (decimal)r.Rating), Count = g.Count() })
            .FirstOrDefaultAsync(cancellationToken);

        var festival = await context.Festivals.FirstOrDefaultAsync(f => f.Id == festivalId, cancellationToken);
        if (festival is not null && festStats is not null)
        {
            festival.AverageRating = Math.Round(festStats.Avg, 2);
            festival.TotalReviews = festStats.Count;
        }

        var hostStats = await context.Reviews
            .Where(r => r.Festival.HostId == hostId && r.IsVisible)
            .GroupBy(_ => 1)
            .Select(g => new { Avg = g.Average(r => (decimal)r.Rating), Count = g.Count() })
            .FirstOrDefaultAsync(cancellationToken);

        var host = await context.HostProfiles.FirstOrDefaultAsync(h => h.Id == hostId, cancellationToken);
        if (host is not null && hostStats is not null)
        {
            host.AverageRating = Math.Round(hostStats.Avg, 2);
            host.TotalReviews = hostStats.Count;
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
