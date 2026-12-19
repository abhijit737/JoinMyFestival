using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Application.Features.Auth.DTOs;

public sealed record AuthResponse(
    Guid UserId,
    string Email,
    string FullName,
    string Role,
    string PreferredCurrency,
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshTokenExpiresAtUtc,
    string? HostApprovalStatus = null
);

public sealed record UserProfileResponse(
    Guid UserId,
    string Email,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string? ProfileImageUrl,
    string PreferredCurrency,
    string Role,
    bool IsEmailVerified,
    Guid? HostProfileId,
    string? HostApprovalStatus,
    Guid? VisitorProfileId
);

public sealed record RegisterRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    UserRole Role,
    string? PhoneNumber,
    string PreferredCurrency = "USD",
    string? Country = null,
    string? City = null,
    string? OrganizationName = null
);

public sealed record LoginRequest(string Email, string Password);

public sealed record RefreshTokenRequest(string RefreshToken);

public sealed record RevokeTokenRequest(string RefreshToken);
