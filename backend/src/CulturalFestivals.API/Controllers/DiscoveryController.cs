using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Discovery.DTOs;
using CulturalFestivals.Application.Features.Discovery.Queries;
using CulturalFestivals.Application.Features.Festivals.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CulturalFestivals.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[AllowAnonymous]
public sealed class DiscoveryController(ISender sender) : ControllerBase
{
    [HttpGet("home")]
    [ProducesResponseType(typeof(HomeDiscoveryResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<HomeDiscoveryResponse>> GetHome(CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetHomeDiscoveryQuery(), cancellationToken));

    [HttpGet("festivals")]
    [ProducesResponseType(typeof(PagedResult<FestivalSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<FestivalSummaryDto>>> SearchFestivals(
        [FromQuery] string? searchTerm,
        [FromQuery] string? country,
        [FromQuery] string? city,
        [FromQuery] int? categoryId,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] decimal? minRating,
        [FromQuery] string? sortBy = "upcoming",
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        var filter = new FestivalSearchFilter(
            searchTerm,
            country,
            city,
            categoryId,
            fromDate,
            toDate,
            minPrice,
            maxPrice,
            minRating,
            sortBy,
            pageNumber,
            pageSize);

        return Ok(await sender.Send(new SearchFestivalsQuery(filter), cancellationToken));
    }
}
