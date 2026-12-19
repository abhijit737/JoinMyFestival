using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Discovery.DTOs;
using CulturalFestivals.Application.Features.Festivals.Commands;
using CulturalFestivals.Application.Features.Festivals.DTOs;
using MediatR;

namespace CulturalFestivals.Application.Features.Discovery.Queries;

public sealed record SearchFestivalsQuery(FestivalSearchFilter Filter) : IRequest<PagedResult<FestivalSummaryDto>>;

public sealed class SearchFestivalsQueryHandler(IDiscoveryRepository discoveryRepository)
    : IRequestHandler<SearchFestivalsQuery, PagedResult<FestivalSummaryDto>>
{
    public async Task<PagedResult<FestivalSummaryDto>> Handle(
        SearchFestivalsQuery request,
        CancellationToken cancellationToken)
    {
        var sanitized = request.Filter with
        {
            PageNumber = Math.Max(1, request.Filter.PageNumber),
            PageSize = Math.Clamp(request.Filter.PageSize, 1, 50)
        };

        var paged = await discoveryRepository.SearchPublishedFestivalsAsync(sanitized, cancellationToken);
        return new PagedResult<FestivalSummaryDto>(
            paged.Items.Select(FestivalMapper.ToSummaryDto).ToList(),
            paged.PageNumber,
            paged.PageSize,
            paged.TotalCount);
    }
}

public sealed record GetHomeDiscoveryQuery : IRequest<HomeDiscoveryResponse>;

public sealed class GetHomeDiscoveryQueryHandler(
    IFestivalRepository festivalRepository,
    IDiscoveryRepository discoveryRepository)
    : IRequestHandler<GetHomeDiscoveryQuery, HomeDiscoveryResponse>
{
    public async Task<HomeDiscoveryResponse> Handle(GetHomeDiscoveryQuery request, CancellationToken cancellationToken)
    {
        var categories = await festivalRepository.GetActiveCategoriesAsync(cancellationToken);
        var destinations = await discoveryRepository.GetPopularDestinationsAsync(6, cancellationToken);
        var featured = await discoveryRepository.GetFeaturedFestivalsAsync(8, cancellationToken);
        var upcoming = await discoveryRepository.GetUpcomingFestivalsAsync(8, cancellationToken);
        var topHosts = await discoveryRepository.GetTopRatedHostsAsync(6, cancellationToken);

        return new HomeDiscoveryResponse(
            categories.Select(c => new CategoryDto(c.Id, c.Name, c.Slug, c.Description, c.IconUrl)).ToList(),
            destinations,
            featured.Select(FestivalMapper.ToSummaryDto).ToList(),
            upcoming.Select(FestivalMapper.ToSummaryDto).ToList(),
            topHosts);
    }
}
