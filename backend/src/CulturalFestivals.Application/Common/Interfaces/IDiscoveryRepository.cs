using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Discovery.DTOs;
using CulturalFestivals.Domain.Entities;

namespace CulturalFestivals.Application.Common.Interfaces;

public interface IDiscoveryRepository
{
    Task<PagedResult<Festival>> SearchPublishedFestivalsAsync(
        FestivalSearchFilter filter,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PopularDestinationDto>> GetPopularDestinationsAsync(
        int count,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Festival>> GetFeaturedFestivalsAsync(
        int count,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Festival>> GetUpcomingFestivalsAsync(
        int count,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TopHostDto>> GetTopRatedHostsAsync(
        int count,
        CancellationToken cancellationToken = default);
}
