using CulturalFestivals.Application.Features.Festivals.DTOs;

namespace CulturalFestivals.Application.Features.Discovery.DTOs;

public sealed record FestivalSearchFilter(
    string? SearchTerm = null,
    string? Country = null,
    string? City = null,
    int? CategoryId = null,
    DateOnly? FromDate = null,
    DateOnly? ToDate = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    decimal? MinRating = null,
    string? SortBy = "upcoming",
    int PageNumber = 1,
    int PageSize = 12);

public sealed record PopularDestinationDto(
    string Country,
    string City,
    int FestivalCount,
    string? CoverImageUrl);

public sealed record TopHostDto(
    Guid HostId,
    string FullName,
    string? OrganizationName,
    string Country,
    string City,
    string? ProfileImageUrl,
    decimal AverageRating,
    int TotalReviews);

public sealed record HomeDiscoveryResponse(
    IReadOnlyList<CategoryDto> Categories,
    IReadOnlyList<PopularDestinationDto> PopularDestinations,
    IReadOnlyList<FestivalSummaryDto> FeaturedFestivals,
    IReadOnlyList<FestivalSummaryDto> UpcomingFestivals,
    IReadOnlyList<TopHostDto> TopHosts);
