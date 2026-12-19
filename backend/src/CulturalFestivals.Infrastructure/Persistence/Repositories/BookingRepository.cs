using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CulturalFestivals.Infrastructure.Persistence.Repositories;

public sealed class BookingRepository(ApplicationDbContext context) : IBookingRepository
{
    public async Task<VisitorProfile?> GetVisitorProfileByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => await context.VisitorProfiles.FirstOrDefaultAsync(v => v.UserId == userId, cancellationToken);

    public async Task<FestivalSchedule?> GetScheduleWithFestivalForUpdateAsync(Guid scheduleId, CancellationToken cancellationToken = default)
        => await context.FestivalSchedules
            .FromSql($"SELECT * FROM dbo.FestivalSchedules WITH (UPDLOCK, ROWLOCK) WHERE Id = {scheduleId}")
            .Include(s => s.Festival)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<Booking?> GetByIdWithDetailsAsync(Guid bookingId, CancellationToken cancellationToken = default)
        => await context.Bookings
            .Include(b => b.Visitor)
            .Include(b => b.Festival).ThenInclude(f => f.Host)
            .Include(b => b.Schedule)
            .Include(b => b.Attendees)
            .FirstOrDefaultAsync(b => b.Id == bookingId, cancellationToken);

    public async Task<BookingAttendee?> GetAttendeeByTicketCodeAsync(string ticketCode, CancellationToken cancellationToken = default)
        => await context.BookingAttendees
            .Include(a => a.Booking).ThenInclude(b => b.Festival).ThenInclude(f => f.Host)
            .FirstOrDefaultAsync(a => a.TicketCode == ticketCode, cancellationToken);

    public async Task<PagedResult<Booking>> GetByVisitorIdAsync(
        Guid visitorId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.Bookings
            .AsNoTracking()
            .Include(b => b.Festival)
            .Include(b => b.Schedule)
            .Include(b => b.Attendees)
            .Where(b => b.VisitorId == visitorId)
            .OrderByDescending(b => b.CreatedAt);

        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<Booking>(items, pageNumber, pageSize, total);
    }

    public async Task<PagedResult<Booking>> GetByFestivalIdAsync(
        Guid festivalId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.Bookings
            .AsNoTracking()
            .Include(b => b.Festival)
            .Include(b => b.Schedule)
            .Include(b => b.Attendees)
            .Where(b => b.FestivalId == festivalId)
            .OrderByDescending(b => b.CreatedAt);

        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<Booking>(items, pageNumber, pageSize, total);
    }
}
