using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Visitors.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Visitors.Commands;

public sealed record UpdateVisitorProfileCommand(
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string PreferredCurrency,
    string? Nationality,
    string? PassportCountry,
    DateOnly? DateOfBirth,
    string? EmergencyContact) : IRequest<VisitorProfileDto>;

public sealed class UpdateVisitorProfileCommandValidator : AbstractValidator<UpdateVisitorProfileCommand>
{
    public UpdateVisitorProfileCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PreferredCurrency).NotEmpty().Length(3);
        RuleFor(x => x.Nationality).MaximumLength(100);
        RuleFor(x => x.PassportCountry).MaximumLength(100);
        RuleFor(x => x.EmergencyContact).MaximumLength(200);
    }
}

public sealed class UpdateVisitorProfileCommandHandler(
    ICurrentUserService currentUserService,
    IVisitorRepository visitorRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateVisitorProfileCommand, VisitorProfileDto>
{
    public async Task<VisitorProfileDto> Handle(UpdateVisitorProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();
        var visitor = await visitorRepository.GetByUserIdWithUserAsync(userId, cancellationToken)
            ?? throw new NotFoundException("VisitorProfile", userId);

        visitor.User.FirstName = request.FirstName.Trim();
        visitor.User.LastName = request.LastName.Trim();
        visitor.User.PhoneNumber = request.PhoneNumber?.Trim();
        visitor.User.PreferredCurrency = request.PreferredCurrency.Trim().ToUpperInvariant();
        visitor.Nationality = request.Nationality?.Trim();
        visitor.PassportCountry = request.PassportCountry?.Trim();
        visitor.DateOfBirth = request.DateOfBirth;
        visitor.EmergencyContact = request.EmergencyContact?.Trim();

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new VisitorProfileDto(
            visitor.Id,
            visitor.UserId,
            visitor.User.Email,
            visitor.User.FirstName,
            visitor.User.LastName,
            visitor.User.PhoneNumber,
            visitor.User.PreferredCurrency,
            visitor.Nationality,
            visitor.PassportCountry,
            visitor.DateOfBirth,
            visitor.EmergencyContact);
    }
}

public sealed record SubmitReviewCommand(Guid BookingId, int Rating, string? Comment) : IRequest<ReviewDto>;

public sealed class SubmitReviewCommandValidator : AbstractValidator<SubmitReviewCommand>
{
    public SubmitReviewCommandValidator()
    {
        RuleFor(x => x.BookingId).NotEmpty();
        RuleFor(x => x.Rating).InclusiveBetween(1, 5);
        RuleFor(x => x.Comment).MaximumLength(2000);
    }
}

public sealed class SubmitReviewCommandHandler(
    ICurrentUserService currentUserService,
    IVisitorRepository visitorRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitReviewCommand, ReviewDto>
{
    public async Task<ReviewDto> Handle(SubmitReviewCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();
        var booking = await visitorRepository.GetBookingForReviewOrDisputeAsync(request.BookingId, cancellationToken)
            ?? throw new NotFoundException("Booking", request.BookingId);

        if (booking.Visitor.UserId != userId)
        {
            throw new ForbiddenException("You can only review your own bookings.");
        }

        if (booking.Status is not (BookingStatus.Confirmed or BookingStatus.Completed))
        {
            throw new BusinessRuleException("Only confirmed or completed bookings can be reviewed.");
        }

        if (await visitorRepository.ReviewExistsForBookingAsync(booking.Id, cancellationToken))
        {
            throw new ConflictException("You have already submitted a review for this booking.");
        }

        var review = new Review
        {
            BookingId = booking.Id,
            FestivalId = booking.FestivalId,
            VisitorId = booking.VisitorId,
            Rating = request.Rating,
            Comment = request.Comment?.Trim()
        };

        await unitOfWork.Repository<Review>().AddAsync(review, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await visitorRepository.RecalculateFestivalAndHostRatingsAsync(
            booking.FestivalId,
            booking.Festival.HostId,
            cancellationToken);

        return new ReviewDto(review.Id, review.BookingId, review.FestivalId, review.Rating, review.Comment, review.CreatedAt);
    }
}

public sealed record RaiseDisputeCommand(Guid BookingId, string Subject, string Description) : IRequest<Guid>;

public sealed class RaiseDisputeCommandValidator : AbstractValidator<RaiseDisputeCommand>
{
    public RaiseDisputeCommandValidator()
    {
        RuleFor(x => x.BookingId).NotEmpty();
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
    }
}

public sealed class RaiseDisputeCommandHandler(
    ICurrentUserService currentUserService,
    IVisitorRepository visitorRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RaiseDisputeCommand, Guid>
{
    public async Task<Guid> Handle(RaiseDisputeCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();
        var booking = await visitorRepository.GetBookingForReviewOrDisputeAsync(request.BookingId, cancellationToken)
            ?? throw new NotFoundException("Booking", request.BookingId);

        if (booking.Visitor.UserId != userId && booking.Festival.Host.UserId != userId)
        {
            throw new ForbiddenException("You are not a party to this booking.");
        }

        var dispute = new Dispute
        {
            BookingId = booking.Id,
            RaisedByUserId = userId,
            Subject = request.Subject.Trim(),
            Description = request.Description.Trim(),
            Status = DisputeStatus.Open
        };

        await unitOfWork.Repository<Dispute>().AddAsync(dispute, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return dispute.Id;
    }
}
