using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Application.Features.Payments.DTOs;

public sealed record InitiatePaymentRequest(
    Guid BookingId,
    PaymentProvider Provider);

public sealed record InitiatePaymentResponse(
    Guid PaymentId,
    Guid BookingId,
    string BookingReference,
    PaymentProvider Provider,
    string ProviderOrderId,
    string? ClientSecret,
    string? PublicKey,
    decimal Amount,
    string Currency,
    decimal PlatformCommissionPercent,
    decimal PlatformCommissionAmount,
    decimal HostEarningsAmount);

public sealed record IssueRefundRequest(
    decimal RefundAmount,
    string Reason);

public sealed record RefundDto(
    Guid RefundId,
    Guid PaymentId,
    Guid BookingId,
    decimal RefundAmount,
    string Currency,
    string Status,
    string? ProviderRefundId,
    DateTime CreatedAt);
