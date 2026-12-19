using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Application.Features.Hosts.DTOs;

public sealed record HostProfileDto(
    Guid HostId,
    Guid UserId,
    string FullName,
    string Email,
    string? ProfileImageUrl,
    string? OrganizationName,
    string? Bio,
    string Country,
    string City,
    string? Address,
    string? LanguagesSpoken,
    string? GovernmentIdType,
    bool HasVerificationDocument,
    string ApprovalStatus,
    string? RejectionReason,
    decimal AverageRating,
    int TotalReviews,
    DateTime CreatedAt
);

public sealed record UpdateHostProfileRequest(
    string? OrganizationName,
    string? Bio,
    string Country,
    string City,
    string? Address,
    string? LanguagesSpoken,
    string? PhoneNumber
);

public sealed record ReviewHostRequest(
    bool Approve,
    string? RejectionReason
);

public sealed record VerificationDocumentUrlResponse(
    string Url,
    DateTime ExpiresAtUtc
);

public sealed record HostSummaryDto(
    Guid HostId,
    string FullName,
    string Email,
    string? OrganizationName,
    string Country,
    string City,
    string? GovernmentIdType,
    bool HasVerificationDocument,
    ApprovalStatus ApprovalStatus,
    DateTime CreatedAt
);
