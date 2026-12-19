using CulturalFestivals.Application.Features.Visitors.Commands;
using CulturalFestivals.Application.Features.Visitors.DTOs;
using CulturalFestivals.Application.Features.Visitors.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CulturalFestivals.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public sealed class VisitorsController(ISender sender) : ControllerBase
{
    [HttpGet("me")]
    [Authorize(Policy = "RequireVisitor")]
    [ProducesResponseType(typeof(VisitorProfileDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<VisitorProfileDto>> GetMyProfile(CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetVisitorProfileQuery(), cancellationToken));

    [HttpPut("me")]
    [Authorize(Policy = "RequireVisitor")]
    [ProducesResponseType(typeof(VisitorProfileDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<VisitorProfileDto>> UpdateMyProfile(
        [FromBody] UpdateVisitorProfileRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateVisitorProfileCommand(
            request.FirstName,
            request.LastName,
            request.PhoneNumber,
            request.PreferredCurrency,
            request.Nationality,
            request.PassportCountry,
            request.DateOfBirth,
            request.EmergencyContact);

        return Ok(await sender.Send(command, cancellationToken));
    }

    [HttpPost("reviews")]
    [Authorize(Policy = "RequireVisitor")]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<ReviewDto>> SubmitReview(
        [FromBody] SubmitReviewRequest request,
        CancellationToken cancellationToken)
    {
        var review = await sender.Send(
            new SubmitReviewCommand(request.BookingId, request.Rating, request.Comment),
            cancellationToken);
        return StatusCode(StatusCodes.Status201Created, review);
    }

    [HttpPost("disputes")]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    public async Task<IActionResult> RaiseDispute(
        [FromBody] RaiseDisputeRequest request,
        CancellationToken cancellationToken)
    {
        var disputeId = await sender.Send(
            new RaiseDisputeCommand(request.BookingId, request.Subject, request.Description),
            cancellationToken);
        return StatusCode(StatusCodes.Status201Created, new { disputeId });
    }
}
