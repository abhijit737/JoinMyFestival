using System.Text.Json;
using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Payments.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Payments.Commands;

public sealed record IssueRefundCommand(Guid PaymentId, decimal RefundAmount, string Reason) : IRequest<RefundDto>;

public sealed class IssueRefundCommandValidator : AbstractValidator<IssueRefundCommand>
{
    public IssueRefundCommandValidator()
    {
        RuleFor(x => x.PaymentId).NotEmpty();
        RuleFor(x => x.RefundAmount).GreaterThan(0);
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}

public sealed class IssueRefundCommandHandler(
    ICurrentUserService currentUserService,
    IPaymentRepository paymentRepository,
    IPaymentGatewayFactory gatewayFactory,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider)
    : IRequestHandler<IssueRefundCommand, RefundDto>
{
    public async Task<RefundDto> Handle(IssueRefundCommand request, CancellationToken cancellationToken)
    {
        var adminId = currentUserService.UserId ?? throw new ForbiddenException();

        var payment = await paymentRepository.GetByIdWithBookingAsync(request.PaymentId, cancellationToken)
            ?? throw new NotFoundException("Payment", request.PaymentId);

        if (payment.Status is not (PaymentStatus.Succeeded or PaymentStatus.PartiallyRefunded))
        {
            throw new BusinessRuleException($"Cannot refund a payment in '{payment.Status}' status.");
        }

        var alreadyRefunded = payment.Refunds
            .Where(r => r.Status == RefundStatus.Succeeded)
            .Sum(r => r.RefundAmount);

        if (alreadyRefunded + request.RefundAmount > payment.Amount)
        {
            throw new BusinessRuleException("Refund amount exceeds remaining refundable payment balance.");
        }

        var gateway = gatewayFactory.GetGateway(payment.PaymentProvider);
        var providerPaymentId = payment.ProviderPaymentId ?? payment.ProviderOrderId
            ?? throw new BusinessRuleException("Missing provider payment identifier.");

        var refund = new Refund
        {
            PaymentId = payment.Id,
            BookingId = payment.BookingId,
            RefundAmount = request.RefundAmount,
            Currency = payment.Currency,
            Reason = request.Reason.Trim(),
            InitiatedByUserId = adminId
        };

        var now = dateTimeProvider.UtcNow;
        try
        {
            var providerRefundId = await gateway.RefundAsync(
                providerPaymentId,
                request.RefundAmount,
                payment.Currency,
                request.Reason,
                cancellationToken);

            refund.MarkSucceeded(providerRefundId, now);
            payment.Status = (alreadyRefunded + request.RefundAmount >= payment.Amount)
                ? PaymentStatus.Refunded
                : PaymentStatus.PartiallyRefunded;
        }
        catch
        {
            refund.MarkFailed(now);
            await unitOfWork.Repository<Refund>().AddAsync(refund, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw;
        }

        await unitOfWork.Repository<Refund>().AddAsync(refund, cancellationToken);
        await unitOfWork.Repository<AuditLog>().AddAsync(new AuditLog
        {
            UserId = adminId,
            Action = "IssueRefund",
            EntityName = nameof(Payment),
            EntityId = payment.Id.ToString(),
            NewValues = JsonSerializer.Serialize(new { refund.RefundAmount, refund.Currency, refund.Reason })
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new RefundDto(
            refund.Id,
            refund.PaymentId,
            refund.BookingId,
            refund.RefundAmount,
            refund.Currency,
            refund.Status.ToString(),
            refund.ProviderRefundId,
            refund.CreatedAt);
    }
}
