using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Application.Features.Hosts.DTOs;

public sealed record HostDashboardDto(
    int TotalFestivals,
    int ActiveFestivals,
    int TotalBookings,
    int UpcomingEvents,
    decimal GrossRevenue,
    decimal TotalPlatformCommission,
    decimal TotalNetEarnings,
    decimal PendingPayouts,
    decimal AvailableForPayout);

public sealed record HostPayoutDto(
    Guid Id,
    decimal RequestedAmount,
    string Currency,
    string PaymentProvider,
    string Status,
    string? AdminNotes,
    DateTime RequestedAt,
    DateTime? ProcessedAt);

public sealed record RequestPayoutRequest(
    decimal Amount,
    string Currency,
    PaymentProvider PaymentProvider);

public sealed record RespondToReviewRequest(string Response);
