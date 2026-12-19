using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Hosts.Commands;
using CulturalFestivals.Application.Features.Hosts.DTOs;
using CulturalFestivals.Application.Features.Hosts.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CulturalFestivals.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public sealed class HostsController(ISender sender) : ControllerBase
{
    [HttpGet("me")]
    [Authorize(Policy = "RequireHost")]
    [ProducesResponseType(typeof(HostProfileDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<HostProfileDto>> GetMyProfile(CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetMyHostProfileQuery(), cancellationToken));

    [HttpPut("me")]
    [Authorize(Policy = "RequireHost")]
    [ProducesResponseType(typeof(HostProfileDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<HostProfileDto>> UpdateMyProfile(
        [FromBody] UpdateHostProfileRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateHostProfileCommand(
            request.OrganizationName,
            request.Bio,
            request.Country,
            request.City,
            request.Address,
            request.LanguagesSpoken,
            request.PhoneNumber);

        return Ok(await sender.Send(command, cancellationToken));
    }

    [HttpPost("me/profile-image")]
    [Authorize(Policy = "RequireHost")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public async Task<IActionResult> UploadProfileImage(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        var url = await sender.Send(
            new UploadHostProfileImageCommand(stream, file.FileName, file.ContentType, file.Length),
            cancellationToken);

        return Ok(new { profileImageUrl = url });
    }

    [HttpPost("me/verification-document")]
    [Authorize(Policy = "RequireHost")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UploadVerificationDocument(
        IFormFile file,
        [FromForm] string governmentIdType,
        CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        await sender.Send(
            new UploadHostVerificationDocumentCommand(stream, file.FileName, file.ContentType, file.Length, governmentIdType),
            cancellationToken);

        return NoContent();
    }

    [HttpGet("{hostId:guid}/verification-document-url")]
    [Authorize]
    [ProducesResponseType(typeof(VerificationDocumentUrlResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<VerificationDocumentUrlResponse>> GetVerificationDocumentUrl(
        Guid hostId,
        CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetHostVerificationDocumentUrlQuery(hostId), cancellationToken));

    [HttpGet("pending")]
    [Authorize(Policy = "RequireSuperAdmin")]
    [ProducesResponseType(typeof(PagedResult<HostSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<HostSummaryDto>>> GetPendingHosts(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await sender.Send(new GetPendingHostsQuery(pageNumber, pageSize), cancellationToken));

    [HttpPost("{hostId:guid}/review")]
    [Authorize(Policy = "RequireSuperAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ReviewHost(
        Guid hostId,
        [FromBody] ReviewHostRequest request,
        CancellationToken cancellationToken)
    {
        await sender.Send(new ReviewHostCommand(hostId, request.Approve, request.RejectionReason), cancellationToken);
        return NoContent();
    }

    [HttpGet("me/dashboard")]
    [Authorize(Policy = "RequireHost")]
    [ProducesResponseType(typeof(HostDashboardDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<HostDashboardDto>> GetMyDashboard(CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetHostDashboardQuery(), cancellationToken));

    [HttpGet("me/payouts")]
    [Authorize(Policy = "RequireHost")]
    [ProducesResponseType(typeof(PagedResult<HostPayoutDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<HostPayoutDto>>> GetMyPayouts(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await sender.Send(new GetMyPayoutsQuery(pageNumber, pageSize), cancellationToken));

    [HttpPost("me/payouts")]
    [Authorize(Policy = "RequireHost")]
    [ProducesResponseType(typeof(HostPayoutDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<HostPayoutDto>> RequestPayout(
        [FromBody] RequestPayoutRequest request,
        CancellationToken cancellationToken)
    {
        var payout = await sender.Send(
            new RequestPayoutCommand(request.Amount, request.Currency, request.PaymentProvider),
            cancellationToken);
        return StatusCode(StatusCodes.Status201Created, payout);
    }

    [HttpPost("me/reviews/{reviewId:guid}/respond")]
    [Authorize(Policy = "RequireHost")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RespondToReview(
        Guid reviewId,
        [FromBody] RespondToReviewRequest request,
        CancellationToken cancellationToken)
    {
        await sender.Send(new RespondToReviewCommand(reviewId, request.Response), cancellationToken);
        return NoContent();
    }
}
