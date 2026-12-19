using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Payments.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Payments.Commands;

public sealed record InitiatePaymentCommand(Guid BookingId, PaymentProvider Provider)
    : IRequest<InitiatePaymentResponse>;

public sealed class InitiatePaymentCommandValidator : AbstractValidator<InitiatePaymentCommand>
{
    public InitiatePaymentCommandValidator()
    {
        RuleFor(x => x.BookingId).NotEmpty();
        RuleFor(x => x.Provider).IsInEnum();
    }
}

public sealed class InitiatePaymentCommandHandler(
    ICurrentUserService currentUserService,
    IPaymentRepository paymentRepository,
    IPaymentGatewayFactory gatewayFactory,
    IUnitOfWork unitOfWork)
    : IRequestHandler<InitiatePaymentCommand, InitiatePaymentResponse>
{
    public async Task<InitiatePaymentResponse> Handle(
        InitiatePaymentCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();

        var booking = await paymentRepository.GetBookingForPaymentAsync(request.BookingId, cancellationToken)
            ?? throw new NotFoundException("Booking", request.BookingId);

        if (booking.Visitor.UserId != userId)
        {
            throw new ForbiddenException("You can only pay for your own bookings.");
        }

        if (booking.Status != BookingStatus.PendingPayment)
        {
            throw new BusinessRuleException($"Booking is in '{booking.Status}' status and cannot be paid.");
        }

        var settings = await paymentRepository.GetPlatformSettingsAsync(cancellationToken);
        var (commissionAmount, hostEarnings) = Payment.CalculateSplit(
            booking.TotalAmount,
            settings.DefaultCommissionPercent);

        var idempotencyKey = $"PAY-{booking.Id:N}-{request.Provider}-{Guid.NewGuid():N}"[..48];
        var gateway = gatewayFactory.GetGateway(request.Provider);

        var orderResult = await gateway.CreateOrderOrIntentAsync(
            booking.TotalAmount,
            booking.Currency,
            booking.BookingReference,
            idempotencyKey,
            cancellationToken);

        var payment = new Payment
        {
            BookingId = booking.Id,
            PaymentProvider = request.Provider,
            ProviderOrderId = orderResult.ProviderOrderId,
            IdempotencyKey = idempotencyKey,
            Amount = booking.TotalAmount,
            Currency = booking.Currency,
            PlatformCommissionPercent = settings.DefaultCommissionPercent,
            PlatformCommissionAmount = commissionAmount,
            HostEarningsAmount = hostEarnings,
            Status = PaymentStatus.Pending
        };

        await unitOfWork.Repository<Payment>().AddAsync(payment, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new InitiatePaymentResponse(
            payment.Id,
            booking.Id,
            booking.BookingReference,
            payment.PaymentProvider,
            orderResult.ProviderOrderId,
            orderResult.ClientSecret,
            orderResult.PublicKey,
            payment.Amount,
            payment.Currency,
            payment.PlatformCommissionPercent,
            payment.PlatformCommissionAmount,
            payment.HostEarningsAmount);
    }
}
