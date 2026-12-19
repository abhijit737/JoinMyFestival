using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Domain.Entities;

namespace CulturalFestivals.Application.Common.Interfaces;

public interface IBookingRepository
{
    Task<VisitorProfile?> GetVisitorProfileByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FestivalSchedule?> GetScheduleWithFestivalForUpdateAsync(Guid scheduleId, CancellationToken cancellationToken = default);
    Task<Booking?> GetByIdWithDetailsAsync(Guid bookingId, CancellationToken cancellationToken = default);
    Task<BookingAttendee?> GetAttendeeByTicketCodeAsync(string ticketCode, CancellationToken cancellationToken = default);
    Task<PagedResult<Booking>> GetByVisitorIdAsync(Guid visitorId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<PagedResult<Booking>> GetByFestivalIdAsync(Guid festivalId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}
