using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Domain.Entities;

public sealed class Payment : BaseEntity
{
    public Guid BookingId { get; set; }
    public PaymentProvider PaymentProvider { get; set; }
    public string? ProviderOrderId { get; set; }
    public string? ProviderPaymentId { get; set; }
    public string IdempotencyKey { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public decimal PlatformCommissionPercent { get; set; }
    public decimal PlatformCommissionAmount { get; set; }
    public decimal HostEarningsAmount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string? FailureReason { get; set; }
    public DateTime? PaidAt { get; set; }
    public string? RawWebhookPayload { get; set; }

    public Booking Booking { get; set; } = null!;
    public ICollection<Refund> Refunds { get; set; } = new List<Refund>();

    public static (decimal CommissionAmount, decimal HostEarnings) CalculateSplit(
        decimal totalAmount,
        decimal commissionPercent)
    {
        var commission = Math.Round(totalAmount * (commissionPercent / 100m), 2, MidpointRounding.AwayFromZero);
        var hostEarnings = totalAmount - commission;
        return (commission, hostEarnings);
    }

    public void MarkSucceeded(string providerPaymentId, string? rawPayload, DateTime utcNow)
    {
        if (Status == PaymentStatus.Succeeded)
        {
            return;
        }

        ProviderPaymentId = providerPaymentId;
        Status = PaymentStatus.Succeeded;
        PaidAt = utcNow;
        RawWebhookPayload = rawPayload;
        FailureReason = null;
    }

    public void MarkFailed(string reason, string? rawPayload)
    {
        if (Status == PaymentStatus.Succeeded)
        {
            return;
        }

        Status = PaymentStatus.Failed;
        FailureReason = reason;
        RawWebhookPayload = rawPayload;
    }
}
