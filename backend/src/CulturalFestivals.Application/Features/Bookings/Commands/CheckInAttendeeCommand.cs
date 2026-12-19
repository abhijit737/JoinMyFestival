using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Bookings.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Enums;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Bookings.Commands;

public sealed record CheckInAttendeeCommand(string TicketCode) : IRequest<BookingAttendeeDto>;

public sealed class CheckInAttendeeCommandValidator : AbstractValidator<CheckInAttendeeCommand>
{
    public CheckInAttendeeCommandValidator()
    {
        RuleFor(x => x.TicketCode).NotEmpty().MaximumLength(50);
    }
}

public sealed class CheckInAttendeeCommandHandler(
    ICurrentUserService currentUserService,
    IBookingRepository bookingRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider)
    : IRequestHandler<CheckInAttendeeCommand, BookingAttendeeDto>
{
    public async Task<BookingAttendeeDto> Handle(CheckInAttendeeCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();

        var attendee = await bookingRepository.GetAttendeeByTicketCodeAsync(request.TicketCode.Trim(), cancellationToken)
            ?? throw new NotFoundException("Ticket", request.TicketCode);

        if (attendee.Booking.Festival.Host.UserId != userId)
        {
            throw new ForbiddenException("Only the festival host can check in attendees.");
        }

        if (attendee.Booking.Status != BookingStatus.Confirmed)
        {
            throw new BusinessRuleException($"Cannot check in attendee when booking status is '{attendee.Booking.Status}'.");
        }

        attendee.CheckIn(dateTimeProvider.UtcNow);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new BookingAttendeeDto(
            attendee.Id,
            attendee.FullName,
            attendee.Email,
            attendee.Age,
            attendee.TicketCode,
            attendee.IsCheckedIn,
            attendee.CheckedInAt);
    }
}
