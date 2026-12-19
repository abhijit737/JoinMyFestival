using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Enums;
using CulturalFestivals.Domain.Interfaces;
using MediatR;

namespace CulturalFestivals.Application.Features.Payments.Commands;

public sealed record ProcessPaymentWebhookCommand(
    PaymentProvider Provider,
    string RawBody,
    string SignatureHeader) : IRequest<Unit>;

public sealed class ProcessPaymentWebhookCommandHandler(
    IPaymentGatewayFactory gatewayFactory,
    IPaymentRepository paymentRepository,
    IQrCodeService qrCodeService,
    IEmailService emailService,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider)
    : IRequestHandler<ProcessPaymentWebhookCommand, Unit>
{
    public async Task<Unit> Handle(ProcessPaymentWebhookCommand request, CancellationToken cancellationToken)
    {
        var gateway = gatewayFactory.GetGateway(request.Provider);
        var webhookEvent = gateway.ParseAndVerifyWebhook(request.RawBody, request.SignatureHeader);

        if (!webhookEvent.IsValid)
        {
            throw new ForbiddenException("Invalid payment webhook signature.");
        }

        if (!webhookEvent.IsPaymentSucceeded && !webhookEvent.IsPaymentFailed)
        {
            return Unit.Value;
        }

        var payment = !string.IsNullOrWhiteSpace(webhookEvent.ProviderOrderId)
            ? await paymentRepository.GetByProviderOrderIdAsync(webhookEvent.ProviderOrderId, cancellationToken)
            : null;

        if (payment is null && !string.IsNullOrWhiteSpace(webhookEvent.ProviderPaymentId))
        {
            payment = await paymentRepository.GetByProviderPaymentIdAsync(webhookEvent.ProviderPaymentId, cancellationToken);
        }

        if (payment is null)
        {
            return Unit.Value;
        }

        var now = dateTimeProvider.UtcNow;

        if (webhookEvent.IsPaymentSucceeded)
        {
            if (payment.Status == PaymentStatus.Succeeded)
            {
                return Unit.Value; // Idempotent replay protection
            }

            payment.MarkSucceeded(
                webhookEvent.ProviderPaymentId ?? webhookEvent.ProviderOrderId ?? string.Empty,
                request.RawBody,
                now);

            var qrPayload = $"JOINMYFESTIVAL|{payment.Booking.BookingReference}|{payment.Booking.Id}";
            var qrBase64 = qrCodeService.GenerateBase64Png(qrPayload);
            payment.Booking.Confirm(qrBase64);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            var visitorEmail = payment.Booking.Visitor.User.Email;
            var subject = $"Booking Confirmed: {payment.Booking.BookingReference}";
            var htmlBody = $"<h2>Your Cultural Experience is Confirmed!</h2>" +
                           $"<p>Reference: <strong>{payment.Booking.BookingReference}</strong></p>" +
                           $"<p>Festival: {payment.Booking.Festival.Name}</p>" +
                           $"<p>Participants: {payment.Booking.ParticipantCount}</p>" +
                           $"<p>Total Paid: {payment.Currency} {payment.Amount:N2}</p>";

            await emailService.SendAsync(visitorEmail, subject, htmlBody, cancellationToken);
        }
        else if (webhookEvent.IsPaymentFailed)
        {
            payment.MarkFailed(webhookEvent.FailureReason ?? "Payment failed at gateway.", request.RawBody);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Unit.Value;
    }
}
