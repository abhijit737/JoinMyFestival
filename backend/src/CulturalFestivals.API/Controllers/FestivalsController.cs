using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Festivals.Commands;
using CulturalFestivals.Application.Features.Festivals.DTOs;
using CulturalFestivals.Application.Features.Festivals.Queries;
using CulturalFestivals.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CulturalFestivals.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public sealed class FestivalsController(ISender sender) : ControllerBase
{
    [HttpGet("categories")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<CategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetCategories(CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetCategoriesQuery(), cancellationToken));

    [HttpGet("{festivalId:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(FestivalDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<FestivalDetailDto>> GetById(Guid festivalId, CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetFestivalByIdQuery(festivalId), cancellationToken));

    [HttpGet("my")]
    [Authorize(Policy = "RequireHost")]
    [ProducesResponseType(typeof(PagedResult<FestivalSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<FestivalSummaryDto>>> GetMyFestivals(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await sender.Send(new GetMyFestivalsQuery(pageNumber, pageSize), cancellationToken));

    [HttpPost]
    [Authorize(Policy = "RequireHost")]
    [ProducesResponseType(typeof(FestivalDetailDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<FestivalDetailDto>> Create(
        [FromBody] CreateFestivalRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateFestivalCommand(
            request.CategoryId,
            request.Name,
            request.Description,
            request.Country,
            request.State,
            request.City,
            request.CompleteAddress,
            request.Latitude,
            request.Longitude,
            request.PricePerPerson,
            request.Currency,
            request.AgeRestriction,
            request.LanguagesSupported,
            request.WhatsIncluded,
            request.WhatsExcluded,
            request.CancellationPolicy,
            request.FreeCancellationHours);

        var created = await sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { festivalId = created.Id }, created);
    }

    [HttpPut("{festivalId:guid}")]
    [Authorize(Policy = "RequireHost")]
    [ProducesResponseType(typeof(FestivalDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<FestivalDetailDto>> Update(
        Guid festivalId,
        [FromBody] CreateFestivalRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateFestivalCommand(
            festivalId,
            request.CategoryId,
            request.Name,
            request.Description,
            request.Country,
            request.State,
            request.City,
            request.CompleteAddress,
            request.Latitude,
            request.Longitude,
            request.PricePerPerson,
            request.Currency,
            request.AgeRestriction,
            request.LanguagesSupported,
            request.WhatsIncluded,
            request.WhatsExcluded,
            request.CancellationPolicy,
            request.FreeCancellationHours);

        return Ok(await sender.Send(command, cancellationToken));
    }

    [HttpPost("{festivalId:guid}/schedules")]
    [Authorize(Policy = "RequireHost")]
    [ProducesResponseType(typeof(FestivalScheduleDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<FestivalScheduleDto>> AddSchedule(
        Guid festivalId,
        [FromBody] AddScheduleRequest request,
        CancellationToken cancellationToken)
    {
        var schedule = await sender.Send(
            new AddFestivalScheduleCommand(festivalId, request.StartDate, request.EndDate, request.StartTime, request.EndTime, request.MaxCapacity),
            cancellationToken);
        return StatusCode(StatusCodes.Status201Created, schedule);
    }

    [HttpPost("{festivalId:guid}/media")]
    [Authorize(Policy = "RequireHost")]
    [RequestSizeLimit(50 * 1024 * 1024)]
    [ProducesResponseType(typeof(FestivalImageDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<FestivalImageDto>> UploadMedia(
        Guid festivalId,
        IFormFile file,
        [FromForm] MediaType mediaType = MediaType.Image,
        [FromForm] bool isPrimary = false,
        CancellationToken cancellationToken = default)
    {
        await using var stream = file.OpenReadStream();
        var media = await sender.Send(
            new UploadFestivalMediaCommand(festivalId, stream, file.FileName, file.ContentType, file.Length, mediaType, isPrimary),
            cancellationToken);
        return StatusCode(StatusCodes.Status201Created, media);
    }

    [HttpPost("{festivalId:guid}/submit")]
    [Authorize(Policy = "RequireHost")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Submit(Guid festivalId, CancellationToken cancellationToken)
    {
        await sender.Send(new SubmitFestivalCommand(festivalId), cancellationToken);
        return NoContent();
    }

    [HttpPost("{festivalId:guid}/publish")]
    [Authorize(Policy = "RequireHost")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Publish(Guid festivalId, CancellationToken cancellationToken)
    {
        await sender.Send(new PublishFestivalCommand(festivalId), cancellationToken);
        return NoContent();
    }

    [HttpPost("{festivalId:guid}/cancel")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Cancel(Guid festivalId, CancellationToken cancellationToken)
    {
        await sender.Send(new CancelFestivalCommand(festivalId), cancellationToken);
        return NoContent();
    }

    [HttpGet("pending")]
    [Authorize(Policy = "RequireSuperAdmin")]
    [ProducesResponseType(typeof(PagedResult<FestivalSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<FestivalSummaryDto>>> GetPending(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await sender.Send(new GetPendingFestivalsQuery(pageNumber, pageSize), cancellationToken));

    [HttpPost("{festivalId:guid}/review")]
    [Authorize(Policy = "RequireSuperAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Review(
        Guid festivalId,
        [FromBody] ReviewFestivalRequest request,
        CancellationToken cancellationToken)
    {
        await sender.Send(new ReviewFestivalCommand(festivalId, request.Approve, request.RejectionReason), cancellationToken);
        return NoContent();
    }
}
