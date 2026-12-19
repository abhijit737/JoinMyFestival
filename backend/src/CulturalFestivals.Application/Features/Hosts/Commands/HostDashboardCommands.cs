using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Hosts.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Hosts.Commands;

public sealed record RequestPayoutCommand(
    decimal Amount,
    string Currency,
    PaymentProvider PaymentProvider) : IRequest<HostPayoutDto>;

public sealed class RequestPayoutCommandValidator : AbstractValidator<RequestPayoutCommand>
{
    public RequestPayoutCommandValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.Currency).NotEmpty().Length(3);
        RuleFor(x => x.PaymentProvider).IsInEnum();
    }
}

public sealed class RequestPayoutCommandHandler(
    ICurrentUserService currentUserService,
    IHostRepository hostRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RequestPayoutCommand, HostPayoutDto>
{
    public async Task<HostPayoutDto> Handle(RequestPayoutCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();
        var host = await hostRepository.GetByUserIdWithUserAsync(userId, cancellationToken)
            ?? throw new NotFoundException("HostProfile", userId);

        if (host.ApprovalStatus != ApprovalStatus.Approved)
        {
            throw new ForbiddenException("Only approved hosts can request payouts.");
        }

        var available = await hostRepository.GetAvailablePayoutBalanceAsync(host.Id, cancellationToken);
        if (request.Amount > available)
        {
            throw new BusinessRuleException($"Requested amount exceeds available balance ({available:N2}).");
        }

        var payout = new HostPayout
        {
            HostId = host.Id,
            RequestedAmount = request.Amount,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            PaymentProvider = request.PaymentProvider,
            Status = PayoutStatus.Pending
        };

        await unitOfWork.Repository<HostPayout>().AddAsync(payout, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new HostPayoutDto(
            payout.Id,
            payout.RequestedAmount,
            payout.Currency,
            payout.PaymentProvider.ToString(),
            payout.Status.ToString(),
            payout.AdminNotes,
            payout.RequestedAt,
            payout.ProcessedAt);
    }
}

public sealed record RespondToReviewCommand(Guid ReviewId, string Response) : IRequest<Unit>;

public sealed class RespondToReviewCommandValidator : AbstractValidator<RespondToReviewCommand>
{
    public RespondToReviewCommandValidator()
    {
        RuleFor(x => x.ReviewId).NotEmpty();
        RuleFor(x => x.Response).NotEmpty().MaximumLength(2000);
    }
}

public sealed class RespondToReviewCommandHandler(
    ICurrentUserService currentUserService,
    IHostRepository hostRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider)
    : IRequestHandler<RespondToReviewCommand, Unit>
{
    public async Task<Unit> Handle(RespondToReviewCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();
        var review = await hostRepository.GetReviewWithFestivalAsync(request.ReviewId, cancellationToken)
            ?? throw new NotFoundException("Review", request.ReviewId);

        if (review.Festival.Host.UserId != userId)
        {
            throw new ForbiddenException("You can only respond to reviews on your own festivals.");
        }

        review.AddHostResponse(request.Response, dateTimeProvider.UtcNow);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
