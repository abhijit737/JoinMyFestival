using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Application.Common.Interfaces;

public sealed record GatewayOrderResult(
    string ProviderOrderId,
    string? ClientSecret,
    string? PublicKey);

public sealed record GatewayWebhookEvent(
    bool IsValid,
    bool IsPaymentSucceeded,
    bool IsPaymentFailed,
    string? ProviderOrderId,
    string? ProviderPaymentId,
    string? FailureReason);

public interface IPaymentGateway
{
    PaymentProvider Provider { get; }

    Task<GatewayOrderResult> CreateOrderOrIntentAsync(
        decimal amount,
        string currency,
        string bookingReference,
        string idempotencyKey,
        CancellationToken cancellationToken = default);

    Task<string> RefundAsync(
        string providerPaymentId,
        decimal amount,
        string currency,
        string reason,
        CancellationToken cancellationToken = default);

    GatewayWebhookEvent ParseAndVerifyWebhook(string rawBody, string signatureHeader);
}

public interface IPaymentGatewayFactory
{
    IPaymentGateway GetGateway(PaymentProvider provider);
}

public interface IPaymentRepository
{
    Task<Booking?> GetBookingForPaymentAsync(Guid bookingId, CancellationToken cancellationToken = default);
    Task<Payment?> GetByIdWithBookingAsync(Guid paymentId, CancellationToken cancellationToken = default);
    Task<Payment?> GetByProviderOrderIdAsync(string providerOrderId, CancellationToken cancellationToken = default);
    Task<Payment?> GetByProviderPaymentIdAsync(string providerPaymentId, CancellationToken cancellationToken = default);
    Task<PlatformSetting> GetPlatformSettingsAsync(CancellationToken cancellationToken = default);
}
