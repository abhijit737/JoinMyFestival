using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Domain.Entities;

public sealed class Festival : SoftDeletableEntity
{
    public Guid HostId { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? State { get; set; }
    public string City { get; set; } = string.Empty;
    public string CompleteAddress { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public decimal PricePerPerson { get; set; }
    public string Currency { get; set; } = "USD";
    public string? AgeRestriction { get; set; }
    public string LanguagesSupported { get; set; } = string.Empty;
    public string WhatsIncluded { get; set; } = "[]";
    public string WhatsExcluded { get; set; } = "[]";
    public string CancellationPolicy { get; set; } = string.Empty;
    public int FreeCancellationHours { get; set; } = 48;
    public FestivalStatus Status { get; set; } = FestivalStatus.Draft;
    public string? RejectionReason { get; set; }
    public Guid? ApprovedByAdminId { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public decimal AverageRating { get; set; }
    public int TotalReviews { get; set; }

    public HostProfile Host { get; set; } = null!;
    public FestivalCategory Category { get; set; } = null!;
    public ICollection<FestivalImage> Images { get; set; } = new List<FestivalImage>();
    public ICollection<FestivalSchedule> Schedules { get; set; } = new List<FestivalSchedule>();

    public void SubmitForApproval()
    {
        if (Status is not (FestivalStatus.Draft or FestivalStatus.Rejected))
        {
            throw new BusinessRuleException($"Only Draft or Rejected festivals can be submitted for approval. Current status: {Status}.");
        }

        if (Schedules.Count == 0)
        {
            throw new BusinessRuleException("Add at least one schedule before submitting for approval.");
        }

        Status = FestivalStatus.PendingApproval;
        RejectionReason = null;
    }

    public void Approve(Guid adminId)
    {
        if (Status != FestivalStatus.PendingApproval)
        {
            throw new BusinessRuleException($"Only PendingApproval festivals can be approved. Current status: {Status}.");
        }

        Status = FestivalStatus.Approved;
        RejectionReason = null;
        ApprovedByAdminId = adminId;
        ApprovedAt = DateTime.UtcNow;
    }

    public void Reject(Guid adminId, string reason)
    {
        if (Status != FestivalStatus.PendingApproval)
        {
            throw new BusinessRuleException($"Only PendingApproval festivals can be rejected. Current status: {Status}.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new BusinessRuleException("A rejection reason is required.");
        }

        Status = FestivalStatus.Rejected;
        RejectionReason = reason.Trim();
        ApprovedByAdminId = adminId;
        ApprovedAt = DateTime.UtcNow;
    }

    public void Publish()
    {
        if (Status != FestivalStatus.Approved)
        {
            throw new BusinessRuleException("Festival must be approved by an admin before publishing.");
        }

        Status = FestivalStatus.Published;
    }

    public void Cancel()
    {
        if (Status is FestivalStatus.Completed or FestivalStatus.Cancelled)
        {
            throw new BusinessRuleException($"Cannot cancel a festival in '{Status}' status.");
        }

        Status = FestivalStatus.Cancelled;
    }
}
