using System.Data;
using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Bookings.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Bookings.Commands;

public sealed record CreateBookingCommand(
    Guid ScheduleId,
    int ParticipantCount,
    IReadOnlyList<AttendeeInput> Attendees) : IRequest<BookingDto>;

public sealed class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingCommandValidator()
    {
        RuleFor(x => x.ScheduleId).NotEmpty();
        RuleFor(x => x.ParticipantCount).InclusiveBetween(1, 50);
        RuleFor(x => x.Attendees)
            .NotEmpty()
            .Must((cmd, attendees) => attendees.Count == cmd.ParticipantCount)
            .WithMessage("Attendee details must match the participant count.");

        RuleForEach(x => x.Attendees).ChildRules(a =>
        {
            a.RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
            a.RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
            a.RuleFor(x => x.Age).InclusiveBetween(0, 120).When(x => x.Age.HasValue);
        });
    }
}

public sealed class CreateBookingCommandHandler(
    ICurrentUserService currentUserService,
    IBookingRepository bookingRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider)
    : IRequestHandler<CreateBookingCommand, BookingDto>
{
    public async Task<BookingDto> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new ForbiddenException("User is not authenticated.");

        var visitor = await bookingRepository.GetVisitorProfileByUserIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException("VisitorProfile", userId);

        await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var schedule = await bookingRepository.GetScheduleWithFestivalForUpdateAsync(request.ScheduleId, cancellationToken)
                ?? throw new NotFoundException("FestivalSchedule", request.ScheduleId);

            if (schedule.Festival.Status != FestivalStatus.Published)
            {
                throw new BusinessRuleException("Bookings are only allowed for published festivals.");
            }

            schedule.ReserveSeats(request.ParticipantCount);

            var now = dateTimeProvider.UtcNow;
            var reference = $"CF-{now:yyyy}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
            var unitPrice = schedule.Festival.PricePerPerson;
            var totalAmount = unitPrice * request.ParticipantCount;

            var booking = new Booking
            {
                BookingReference = reference,
                VisitorId = visitor.Id,
                FestivalId = schedule.FestivalId,
                ScheduleId = schedule.Id,
                ParticipantCount = request.ParticipantCount,
                UnitPrice = unitPrice,
                TotalAmount = totalAmount,
                Currency = schedule.Festival.Currency,
                Status = BookingStatus.PendingPayment,
                ExpiresAt = now.AddMinutes(15)
            };

            foreach (var attendee in request.Attendees)
            {
                booking.Attendees.Add(new BookingAttendee
                {
                    BookingId = booking.Id,
                    FullName = attendee.FullName.Trim(),
                    Email = attendee.Email?.Trim().ToLowerInvariant(),
                    Age = attendee.Age,
                    TicketCode = $"TKT-{Guid.NewGuid().ToString("N")[..10].ToUpperInvariant()}"
                });
            }

            await unitOfWork.Repository<Booking>().AddAsync(booking, cancellationToken);
            await unitOfWork.CommitTransactionAsync(cancellationToken);

            var created = await bookingRepository.GetByIdWithDetailsAsync(booking.Id, cancellationToken)
                ?? throw new NotFoundException("Booking", booking.Id);

            return BookingMapper.ToDto(created);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}

internal static class BookingMapper
{
    public static BookingDto ToDto(Booking b) => new(
        b.Id,
        b.BookingReference,
        b.FestivalId,
        b.Festival.Name,
        b.Festival.City,
        b.Festival.Country,
        b.ScheduleId,
        b.Schedule.StartDate,
        b.Schedule.EndDate,
        b.Schedule.StartTime,
        b.Schedule.EndTime,
        b.ParticipantCount,
        b.UnitPrice,
        b.TotalAmount,
        b.Currency,
        b.Status.ToString(),
        b.QrCodeData,
        b.ExpiresAt,
        b.Attendees.Select(a => new BookingAttendeeDto(
            a.Id, a.FullName, a.Email, a.Age, a.TicketCode, a.IsCheckedIn, a.CheckedInAt)).ToList(),
        b.CreatedAt);
}
