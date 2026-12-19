using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Domain.Entities;

public sealed class HostProfile : BaseEntity
{
    public Guid UserId { get; set; }
    public string? OrganizationName { get; set; }
    public string? Bio { get; set; }
    public string Country { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? LanguagesSpoken { get; set; }
    public string? VerificationDocUrl { get; set; }
    public string? GovernmentIdType { get; set; }
    public ApprovalStatus ApprovalStatus { get; set; } = ApprovalStatus.Pending;
    public string? RejectionReason { get; set; }
    public Guid? VerifiedByAdminId { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public string? StripeAccountId { get; set; }
    public string? RazorpayAccountId { get; set; }
    public string? BankDetailsJson { get; set; }
    public decimal AverageRating { get; set; }
    public int TotalReviews { get; set; }

    public User User { get; set; } = null!;

    public void UpdateDetails(
        string? organizationName,
        string? bio,
        string country,
        string city,
        string? address,
        string? languagesSpoken)
    {
        OrganizationName = organizationName?.Trim();
        Bio = bio?.Trim();
        Country = country.Trim();
        City = city.Trim();
        Address = address?.Trim();
        LanguagesSpoken = languagesSpoken?.Trim();
    }

    public void AttachVerificationDocument(string blobPath, string governmentIdType)
    {
        VerificationDocUrl = blobPath;
        GovernmentIdType = governmentIdType.Trim();
        ApprovalStatus = ApprovalStatus.Pending;
        RejectionReason = null;
        VerifiedByAdminId = null;
        VerifiedAt = null;
    }

    public void Approve(Guid adminId)
    {
        if (string.IsNullOrWhiteSpace(VerificationDocUrl))
        {
            throw new BusinessRuleException("Host must upload a verification document before approval.");
        }

        ApprovalStatus = ApprovalStatus.Approved;
        RejectionReason = null;
        VerifiedByAdminId = adminId;
        VerifiedAt = DateTime.UtcNow;
    }

    public void Reject(Guid adminId, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new BusinessRuleException("A rejection reason is required.");
        }

        ApprovalStatus = ApprovalStatus.Rejected;
        RejectionReason = reason.Trim();
        VerifiedByAdminId = adminId;
        VerifiedAt = DateTime.UtcNow;
    }
}
