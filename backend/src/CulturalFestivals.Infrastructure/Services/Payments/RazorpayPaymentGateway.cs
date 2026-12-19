using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Domain.Enums;
using Microsoft.Extensions.Configuration;

namespace CulturalFestivals.Infrastructure.Services.Payments;

public sealed class RazorpayPaymentGateway(
    HttpClient httpClient,
    IConfiguration configuration) : IPaymentGateway
{
    public PaymentProvider Provider => PaymentProvider.Razorpay;

    private string? KeyId => configuration["Payments:Razorpay:KeyId"];
    private string? KeySecret => configuration["Payments:Razorpay:KeySecret"];
    private string? WebhookSecret => configuration["Payments:Razorpay:WebhookSecret"];

    public async Task<GatewayOrderResult> CreateOrderOrIntentAsync(
        decimal amount,
        string currency,
        string bookingReference,
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(KeyId) || string.IsNullOrWhiteSpace(KeySecret))
        {
            var mockOrderId = $"order_dev_{Guid.NewGuid():N}"[..24];
            return new GatewayOrderResult(mockOrderId, null, KeyId ?? "rzp_test_dev");
        }

        var minorUnits = (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);
        var authBytes = Encoding.ASCII.GetBytes($"{KeyId}:{KeySecret}");

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.razorpay.com/v1/orders");
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authBytes));
        request.Content = new StringContent(
            JsonSerializer.Serialize(new
            {
                amount = minorUnits,
                currency = currency.ToUpperInvariant(),
                receipt = bookingReference
            }),
            Encoding.UTF8,
            "application/json");

        using var response = await httpClient.SendAsync(request, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        response.EnsureSuccessStatusCode();

        using var doc = JsonDocument.Parse(json);
        var orderId = doc.RootElement.GetProperty("id").GetString()!;
        return new GatewayOrderResult(orderId, null, KeyId);
    }

    public async Task<string> RefundAsync(
        string providerPaymentId,
        decimal amount,
        string currency,
        string reason,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(KeyId) || string.IsNullOrWhiteSpace(KeySecret))
        {
            return $"rfnd_dev_{Guid.NewGuid():N}"[..24];
        }

        var minorUnits = (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);
        var authBytes = Encoding.ASCII.GetBytes($"{KeyId}:{KeySecret}");

        using var request = new HttpRequestMessage(HttpMethod.Post, $"https://api.razorpay.com/v1/payments/{providerPaymentId}/refund");
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authBytes));
        request.Content = new StringContent(
            JsonSerializer.Serialize(new { amount = minorUnits }),
            Encoding.UTF8,
            "application/json");

        using var response = await httpClient.SendAsync(request, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        response.EnsureSuccessStatusCode();

        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("id").GetString()!;
    }

    public GatewayWebhookEvent ParseAndVerifyWebhook(string rawBody, string signatureHeader)
    {
        if (!string.IsNullOrWhiteSpace(WebhookSecret) && !VerifyRazorpaySignature(rawBody, signatureHeader, WebhookSecret))
        {
            return new GatewayWebhookEvent(false, false, false, null, null, "Invalid Razorpay signature");
        }

        using var doc = JsonDocument.Parse(rawBody);
        var eventType = doc.RootElement.GetProperty("event").GetString();
        var entity = doc.RootElement.GetProperty("payload").GetProperty("payment").GetProperty("entity");

        var paymentId = entity.TryGetProperty("id", out var pid) ? pid.GetString() : null;
        var orderId = entity.TryGetProperty("order_id", out var oid) ? oid.GetString() : null;

        return eventType switch
        {
            "payment.captured" => new GatewayWebhookEvent(true, true, false, orderId, paymentId, null),
            "payment.failed" => new GatewayWebhookEvent(true, false, true, orderId, paymentId, "Razorpay payment failed"),
            _ => new GatewayWebhookEvent(true, false, false, orderId, paymentId, null)
        };
    }

    private static bool VerifyRazorpaySignature(string payload, string signature, string secret)
    {
        if (string.IsNullOrWhiteSpace(signature)) return false;

        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var computed = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(computed), Encoding.UTF8.GetBytes(signature.ToLowerInvariant()));
    }
}
