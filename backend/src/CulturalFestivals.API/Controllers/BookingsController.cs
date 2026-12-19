using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Bookings.Commands;
using CulturalFestivals.Application.Features.Bookings.DTOs;
using CulturalFestivals.Application.Features.Bookings.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CulturalFestivals.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public sealed class BookingsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = "RequireVisitor")]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<BookingDto>> Create(
        [FromBody] CreateBookingRequest request,
        CancellationToken cancellationToken)
    {
        var booking = await sender.Send(
            new CreateBookingCommand(request.ScheduleId, request.ParticipantCount, request.Attendees),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { bookingId = booking.Id }, booking);
    }

    [HttpGet("my")]
    [Authorize(Policy = "RequireVisitor")]
    [ProducesResponseType(typeof(PagedResult<BookingDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<BookingDto>>> GetMyBookings(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await sender.Send(new GetMyBookingsQuery(pageNumber, pageSize), cancellationToken));

    [HttpGet("{bookingId:guid}")]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BookingDto>> GetById(Guid bookingId, CancellationToken cancellationToken)
        => Ok(await sender.Send(new GetBookingByIdQuery(bookingId), cancellationToken));

    [HttpPost("{bookingId:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Cancel(
        Guid bookingId,
        [FromBody] CancelBookingRequest request,
        CancellationToken cancellationToken)
    {
        await sender.Send(new CancelBookingCommand(bookingId, request.Reason), cancellationToken);
        return NoContent();
    }

    [HttpGet("festival/{festivalId:guid}")]
    [Authorize(Policy = "RequireHost")]
    [ProducesResponseType(typeof(PagedResult<BookingDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<BookingDto>>> GetFestivalBookings(
        Guid festivalId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
        => Ok(await sender.Send(new GetFestivalBookingsForHostQuery(festivalId, pageNumber, pageSize), cancellationToken));

    [HttpPost("check-in")]
    [Authorize(Policy = "RequireHost")]
    [ProducesResponseType(typeof(BookingAttendeeDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BookingAttendeeDto>> CheckIn(
        [FromBody] CheckInAttendeeRequest request,
        CancellationToken cancellationToken)
        => Ok(await sender.Send(new CheckInAttendeeCommand(request.TicketCode), cancellationToken));
}
