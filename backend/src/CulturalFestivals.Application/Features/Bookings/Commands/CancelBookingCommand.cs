using System.Data;
using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Enums;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Bookings.Commands;

public sealed record CancelBookingCommand(Guid BookingId, string Reason) : IRequest<Unit>;

public sealed class CancelBookingCommandValidator : AbstractValidator<CancelBookingCommand>
{
    public CancelBookingCommandValidator()
    {
        RuleFor(x => x.BookingId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}

public sealed class CancelBookingCommandHandler(
    ICurrentUserService currentUserService,
    IBookingRepository bookingRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider)
    : IRequestHandler<CancelBookingCommand, Unit>
{
    public async Task<Unit> Handle(CancelBookingCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();

        await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var booking = await bookingRepository.GetByIdWithDetailsAsync(request.BookingId, cancellationToken)
                ?? throw new NotFoundException("Booking", request.BookingId);

            var isVisitorOwner = booking.Visitor.UserId == userId;
            var isHostOwner = booking.Festival.Host.UserId == userId;
            var isAdmin = currentUserService.Role == UserRole.SuperAdmin;

            if (!isVisitorOwner && !isHostOwner && !isAdmin)
            {
                throw new ForbiddenException("You do not have permission to cancel this booking.");
            }

            var now = dateTimeProvider.UtcNow;
            if (isVisitorOwner && !isAdmin)
            {
                var scheduleStartUtc = booking.Schedule.StartDate.ToDateTime(booking.Schedule.StartTime, DateTimeKind.Utc);
                booking.CancelByVisitor(request.Reason, booking.Festival.FreeCancellationHours, scheduleStartUtc, now);
            }
            else
            {
                booking.CancelByHost(request.Reason, now);
            }

            booking.Schedule.ReleaseSeats(booking.ParticipantCount);
            await unitOfWork.CommitTransactionAsync(cancellationToken);
            return Unit.Value;
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
