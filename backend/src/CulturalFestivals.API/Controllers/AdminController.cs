using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Admin.Commands;
using CulturalFestivals.Application.Features.Admin.DTOs;
using CulturalFestivals.Application.Features.Admin.Queries;
using CulturalFestivals.Application.Features.Festivals.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CulturalFestivals.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(Policy = "RequireSuperAdmin")]
public sealed class AdminController(ISender sender) : ControllerBase
{
    [HttpGet("overview")]
    [ProducesResponseType(typeof(AdminDashboardOverviewDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AdminDashboardOverviewDto>> GetOverview(CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetAdminOverviewQuery(), cancellationToken));

    [HttpGet("users")]
    [ProducesResponseType(typeof(PagedResult<AdminUserDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<AdminUserDto>>> GetUsers(
        [FromQuery] string? role,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await sender.Send(new GetAdminUsersQuery(role, pageNumber, pageSize), cancellationToken));

    [HttpPost("users/{userId:guid}/suspend")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ToggleUserSuspension(
        Guid userId,
        [FromBody] SuspendUserRequest request,
        CancellationToken cancellationToken)
    {
        await sender.Send(new ToggleUserSuspensionCommand(userId, request.Suspend, request.Reason), cancellationToken);
        return NoContent();
    }

    [HttpPut("settings/commission")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateCommission(
        [FromBody] UpdateCommissionRequest request,
        CancellationToken cancellationToken)
    {
        await sender.Send(new UpdateCommissionCommand(request.CommissionPercent), cancellationToken);
        return NoContent();
    }

    [HttpPost("categories")]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<CategoryDto>> CreateCategory(
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var category = await sender.Send(
            new CreateCategoryCommand(request.Name, request.Description, request.IconUrl, request.DisplayOrder),
            cancellationToken);
        return StatusCode(StatusCodes.Status201Created, category);
    }

    [HttpGet("disputes")]
    [ProducesResponseType(typeof(PagedResult<DisputeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<DisputeDto>>> GetDisputes(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await sender.Send(new GetDisputesQuery(pageNumber, pageSize), cancellationToken));

    [HttpPost("disputes/{disputeId:guid}/resolve")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ResolveDispute(
        Guid disputeId,
        [FromBody] ResolveDisputeRequest request,
        CancellationToken cancellationToken)
    {
        await sender.Send(new ResolveDisputeCommand(disputeId, request.ResolutionNotes), cancellationToken);
        return NoContent();
    }

    [HttpGet("payouts/pending")]
    [ProducesResponseType(typeof(PagedResult<AdminPayoutDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<AdminPayoutDto>>> GetPendingPayouts(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await sender.Send(new GetPendingPayoutsQuery(pageNumber, pageSize), cancellationToken));

    [HttpPost("payouts/{payoutId:guid}/process")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ProcessPayout(
        Guid payoutId,
        [FromBody] ProcessPayoutRequest request,
        CancellationToken cancellationToken)
    {
        await sender.Send(
            new ProcessPayoutCommand(payoutId, request.Approve, request.ProviderTransferId, request.AdminNotes),
            cancellationToken);
        return NoContent();
    }
}
