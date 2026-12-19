using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Domain.Entities;

public sealed class Dispute
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BookingId { get; set; }
    public Guid RaisedByUserId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DisputeStatus Status { get; set; } = DisputeStatus.Open;
    public string? ResolutionNotes { get; set; }
    public Guid? ResolvedByAdminId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }

    public Booking Booking { get; set; } = null!;
    public User RaisedByUser { get; set; } = null!;

    public void Resolve(Guid adminId, string resolutionNotes, DateTime utcNow)
    {
        if (Status is DisputeStatus.Resolved or DisputeStatus.Closed)
        {
            throw new BusinessRuleException("This dispute is already resolved.");
        }

        Status = DisputeStatus.Resolved;
        ResolutionNotes = resolutionNotes.Trim();
        ResolvedByAdminId = adminId;
        ResolvedAt = utcNow;
    }
}
