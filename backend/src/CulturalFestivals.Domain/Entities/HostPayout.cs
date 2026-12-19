using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Domain.Entities;

public sealed class HostPayout
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HostId { get; set; }
    public decimal RequestedAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public PaymentProvider PaymentProvider { get; set; }
    public string? ProviderTransferId { get; set; }
    public PayoutStatus Status { get; set; } = PayoutStatus.Pending;
    public string? AdminNotes { get; set; }
    public Guid? ProcessedByAdminId { get; set; }
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }

    public HostProfile Host { get; set; } = null!;

    public void MarkPaid(Guid adminId, string? transferId, string? notes, DateTime utcNow)
    {
        if (Status is not (PayoutStatus.Pending or PayoutStatus.Processing))
        {
            throw new BusinessRuleException($"Cannot mark payout as Paid from '{Status}' status.");
        }

        Status = PayoutStatus.Paid;
        ProcessedByAdminId = adminId;
        ProviderTransferId = transferId;
        AdminNotes = notes;
        ProcessedAt = utcNow;
    }

    public void Reject(Guid adminId, string notes, DateTime utcNow)
    {
        if (Status != PayoutStatus.Pending)
        {
            throw new BusinessRuleException($"Cannot reject payout in '{Status}' status.");
        }

        Status = PayoutStatus.Rejected;
        ProcessedByAdminId = adminId;
        AdminNotes = notes;
        ProcessedAt = utcNow;
    }
}
