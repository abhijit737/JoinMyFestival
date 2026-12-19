namespace CulturalFestivals.Application.Features.Visitors.DTOs;

public sealed record VisitorProfileDto(
    Guid VisitorId,
    Guid UserId,
    string Email,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string PreferredCurrency,
    string? Nationality,
    string? PassportCountry,
    DateOnly? DateOfBirth,
    string? EmergencyContact);

public sealed record UpdateVisitorProfileRequest(
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string PreferredCurrency,
    string? Nationality,
    string? PassportCountry,
    DateOnly? DateOfBirth,
    string? EmergencyContact);

public sealed record SubmitReviewRequest(Guid BookingId, int Rating, string? Comment);

public sealed record ReviewDto(
    Guid Id,
    Guid BookingId,
    Guid FestivalId,
    int Rating,
    string? Comment,
    DateTime CreatedAt);

public sealed record RaiseDisputeRequest(Guid BookingId, string Subject, string Description);
