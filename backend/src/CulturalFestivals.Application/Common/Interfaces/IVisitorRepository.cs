using CulturalFestivals.Domain.Entities;

namespace CulturalFestivals.Application.Common.Interfaces;

public interface IVisitorRepository
{
    Task<VisitorProfile?> GetByUserIdWithUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Booking?> GetBookingForReviewOrDisputeAsync(Guid bookingId, CancellationToken cancellationToken = default);
    Task<bool> ReviewExistsForBookingAsync(Guid bookingId, CancellationToken cancellationToken = default);
    Task RecalculateFestivalAndHostRatingsAsync(Guid festivalId, Guid hostId, CancellationToken cancellationToken = default);
}
