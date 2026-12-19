using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Domain.Entities;

public sealed class Refund : BaseEntity
{
    public Guid PaymentId { get; set; }
    public Guid BookingId { get; set; }
    public string? ProviderRefundId { get; set; }
    public decimal RefundAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public string Reason { get; set; } = string.Empty;
    public RefundStatus Status { get; set; } = RefundStatus.Pending;
    public Guid InitiatedByUserId { get; set; }
    public DateTime? ProcessedAt { get; set; }

    public Payment Payment { get; set; } = null!;
    public Booking Booking { get; set; } = null!;

    public void MarkSucceeded(string providerRefundId, DateTime utcNow)
    {
        ProviderRefundId = providerRefundId;
        Status = RefundStatus.Succeeded;
        ProcessedAt = utcNow;
    }

    public void MarkFailed(DateTime utcNow)
    {
        Status = RefundStatus.Failed;
        ProcessedAt = utcNow;
    }
}
