using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CulturalFestivals.Infrastructure.Persistence.Repositories;

public sealed class PaymentRepository(ApplicationDbContext context) : IPaymentRepository
{
    public async Task<Booking?> GetBookingForPaymentAsync(Guid bookingId, CancellationToken cancellationToken = default)
        => await context.Bookings
            .Include(b => b.Visitor).ThenInclude(v => v.User)
            .Include(b => b.Festival)
            .FirstOrDefaultAsync(b => b.Id == bookingId, cancellationToken);

    public async Task<Payment?> GetByIdWithBookingAsync(Guid paymentId, CancellationToken cancellationToken = default)
        => await context.Payments
            .Include(p => p.Refunds)
            .Include(p => p.Booking).ThenInclude(b => b.Visitor).ThenInclude(v => v.User)
            .Include(p => p.Booking).ThenInclude(b => b.Festival)
            .FirstOrDefaultAsync(p => p.Id == paymentId, cancellationToken);

    public async Task<Payment?> GetByProviderOrderIdAsync(string providerOrderId, CancellationToken cancellationToken = default)
        => await context.Payments
            .Include(p => p.Booking).ThenInclude(b => b.Visitor).ThenInclude(v => v.User)
            .Include(p => p.Booking).ThenInclude(b => b.Festival)
            .FirstOrDefaultAsync(p => p.ProviderOrderId == providerOrderId, cancellationToken);

    public async Task<Payment?> GetByProviderPaymentIdAsync(string providerPaymentId, CancellationToken cancellationToken = default)
        => await context.Payments
            .Include(p => p.Booking).ThenInclude(b => b.Visitor).ThenInclude(v => v.User)
            .Include(p => p.Booking).ThenInclude(b => b.Festival)
            .FirstOrDefaultAsync(p => p.ProviderPaymentId == providerPaymentId, cancellationToken);

    public async Task<PlatformSetting> GetPlatformSettingsAsync(CancellationToken cancellationToken = default)
    {
        var setting = await context.PlatformSettings.FirstOrDefaultAsync(cancellationToken);
        return setting ?? new PlatformSetting { Id = 1, DefaultCommissionPercent = 10.00m };
    }
}
