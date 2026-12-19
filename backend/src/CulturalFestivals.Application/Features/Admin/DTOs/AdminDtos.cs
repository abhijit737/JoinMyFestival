namespace CulturalFestivals.Application.Features.Admin.DTOs;

public sealed record AdminDashboardOverviewDto(
    int TotalUsers,
    int TotalHosts,
    int PendingHostApprovals,
    int TotalFestivals,
    int PendingFestivalApprovals,
    int TotalBookings,
    int ConfirmedBookings,
    decimal GrossBookingVolume,
    decimal TotalPlatformRevenue,
    decimal CurrentCommissionPercent,
    int OpenDisputes,
    int PendingPayoutRequests);

public sealed record AdminUserDto(
    Guid UserId,
    string Email,
    string FullName,
    string Role,
    bool IsActive,
    bool IsSuspended,
    string? SuspendedReason,
    DateTime CreatedAt);

public sealed record DisputeDto(
    Guid Id,
    Guid BookingId,
    string BookingReference,
    string RaisedByEmail,
    string Subject,
    string Description,
    string Status,
    string? ResolutionNotes,
    DateTime CreatedAt);

public sealed record AdminPayoutDto(
    Guid Id,
    Guid HostId,
    string HostName,
    decimal RequestedAmount,
    string Currency,
    string PaymentProvider,
    string Status,
    DateTime RequestedAt);

public sealed record UpdateCommissionRequest(decimal CommissionPercent);

public sealed record SuspendUserRequest(bool Suspend, string? Reason);

public sealed record CreateCategoryRequest(string Name, string? Description, string? IconUrl, int DisplayOrder = 0);

public sealed record ResolveDisputeRequest(string ResolutionNotes);

public sealed record ProcessPayoutRequest(bool Approve, string? ProviderTransferId, string? AdminNotes);
