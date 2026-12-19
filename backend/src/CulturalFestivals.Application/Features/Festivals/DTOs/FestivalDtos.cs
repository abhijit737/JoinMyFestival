using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Application.Features.Festivals.DTOs;

public sealed record CategoryDto(int Id, string Name, string Slug, string? Description, string? IconUrl);

public sealed record FestivalImageDto(Guid Id, string MediaUrl, MediaType MediaType, bool IsPrimary, int DisplayOrder);

public sealed record FestivalScheduleDto(
    Guid Id,
    DateOnly StartDate,
    DateOnly EndDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int MaxCapacity,
    int AvailableSeats,
    bool IsActive);

public sealed record FestivalDetailDto(
    Guid Id,
    Guid HostId,
    string HostName,
    string? HostOrganization,
    int CategoryId,
    string CategoryName,
    string Name,
    string Slug,
    string Description,
    string Country,
    string? State,
    string City,
    string CompleteAddress,
    decimal Latitude,
    decimal Longitude,
    decimal PricePerPerson,
    string Currency,
    string? AgeRestriction,
    string LanguagesSupported,
    IReadOnlyList<string> WhatsIncluded,
    IReadOnlyList<string> WhatsExcluded,
    string CancellationPolicy,
    int FreeCancellationHours,
    string Status,
    string? RejectionReason,
    decimal AverageRating,
    int TotalReviews,
    IReadOnlyList<FestivalImageDto> Images,
    IReadOnlyList<FestivalScheduleDto> Schedules,
    DateTime CreatedAt);

public sealed record FestivalSummaryDto(
    Guid Id,
    string Name,
    string Slug,
    string CategoryName,
    string Country,
    string City,
    decimal PricePerPerson,
    string Currency,
    string Status,
    string? PrimaryImageUrl,
    decimal AverageRating,
    int TotalReviews,
    DateOnly? NextScheduleDate);

public sealed record CreateFestivalRequest(
    int CategoryId,
    string Name,
    string Description,
    string Country,
    string? State,
    string City,
    string CompleteAddress,
    decimal Latitude,
    decimal Longitude,
    decimal PricePerPerson,
    string Currency,
    string? AgeRestriction,
    string LanguagesSupported,
    IReadOnlyList<string> WhatsIncluded,
    IReadOnlyList<string> WhatsExcluded,
    string CancellationPolicy,
    int FreeCancellationHours = 48);

public sealed record AddScheduleRequest(
    DateOnly StartDate,
    DateOnly EndDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int MaxCapacity);

public sealed record ReviewFestivalRequest(bool Approve, string? RejectionReason);
