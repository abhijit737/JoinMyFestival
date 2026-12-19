using CulturalFestivals.Application.Features.Payments.Commands;
using CulturalFestivals.Application.Features.Payments.DTOs;
using CulturalFestivals.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CulturalFestivals.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public sealed class PaymentsController(ISender sender) : ControllerBase
{
    [HttpPost("initiate")]
    [Authorize(Policy = "RequireVisitor")]
    [ProducesResponseType(typeof(InitiatePaymentResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<InitiatePaymentResponse>> Initiate(
        [FromBody] InitiatePaymentRequest request,
        CancellationToken cancellationToken)
        => Ok(await sender.Send(new InitiatePaymentCommand(request.BookingId, request.Provider), cancellationToken));

    [HttpPost("webhooks/stripe")]
    [AllowAnonymous]
    public async Task<IActionResult> StripeWebhook(CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(Request.Body);
        var rawBody = await reader.ReadToEndAsync(cancellationToken);
        var signature = Request.Headers["Stripe-Signature"].ToString();

        await sender.Send(new ProcessPaymentWebhookCommand(PaymentProvider.Stripe, rawBody, signature), cancellationToken);
        return Ok();
    }

    [HttpPost("webhooks/razorpay")]
    [AllowAnonymous]
    public async Task<IActionResult> RazorpayWebhook(CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(Request.Body);
        var rawBody = await reader.ReadToEndAsync(cancellationToken);
        var signature = Request.Headers["X-Razorpay-Signature"].ToString();

        await sender.Send(new ProcessPaymentWebhookCommand(PaymentProvider.Razorpay, rawBody, signature), cancellationToken);
        return Ok();
    }

    [HttpPost("{paymentId:guid}/refund")]
    [Authorize(Policy = "RequireSuperAdmin")]
    [ProducesResponseType(typeof(RefundDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RefundDto>> Refund(
        Guid paymentId,
        [FromBody] IssueRefundRequest request,
        CancellationToken cancellationToken)
        => Ok(await sender.Send(new IssueRefundCommand(paymentId, request.RefundAmount, request.Reason), cancellationToken));
}
