using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Domain.Enums;
using Microsoft.Extensions.Configuration;

namespace CulturalFestivals.Infrastructure.Services.Payments;

public sealed class StripePaymentGateway(
    HttpClient httpClient,
    IConfiguration configuration) : IPaymentGateway
{
    public PaymentProvider Provider => PaymentProvider.Stripe;

    private string? SecretKey => configuration["Payments:Stripe:SecretKey"];
    private string? PublishableKey => configuration["Payments:Stripe:PublishableKey"];
    private string? WebhookSecret => configuration["Payments:Stripe:WebhookSecret"];

    public async Task<GatewayOrderResult> CreateOrderOrIntentAsync(
        decimal amount,
        string currency,
        string bookingReference,
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(SecretKey))
        {
            var mockId = $"pi_dev_{Guid.NewGuid():N}"[..24];
            return new GatewayOrderResult(mockId, $"{mockId}_secret_dev", PublishableKey ?? "pk_test_dev");
        }

        var minorUnits = (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.stripe.com/v1/payment_intents");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SecretKey);
        request.Headers.Add("Idempotency-Key", idempotencyKey);
        request.Content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["amount"] = minorUnits.ToString(),
            ["currency"] = currency.ToLowerInvariant(),
            ["metadata[bookingReference]"] = bookingReference,
            ["automatic_payment_methods[enabled]"] = "true"
        });

        using var response = await httpClient.SendAsync(request, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        response.EnsureSuccessStatusCode();

        using var doc = JsonDocument.Parse(json);
        var id = doc.RootElement.GetProperty("id").GetString()!;
        var clientSecret = doc.RootElement.GetProperty("client_secret").GetString();
        return new GatewayOrderResult(id, clientSecret, PublishableKey);
    }

    public async Task<string> RefundAsync(
        string providerPaymentId,
        decimal amount,
        string currency,
        string reason,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(SecretKey))
        {
            return $"re_dev_{Guid.NewGuid():N}"[..24];
        }

        var minorUnits = (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.stripe.com/v1/refunds");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SecretKey);
        request.Content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["payment_intent"] = providerPaymentId,
            ["amount"] = minorUnits.ToString(),
            ["reason"] = "requested_by_customer"
        });

        using var response = await httpClient.SendAsync(request, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        response.EnsureSuccessStatusCode();

        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("id").GetString()!;
    }

    public GatewayWebhookEvent ParseAndVerifyWebhook(string rawBody, string signatureHeader)
    {
        if (!string.IsNullOrWhiteSpace(WebhookSecret) && !VerifyStripeSignature(rawBody, signatureHeader, WebhookSecret))
        {
            return new GatewayWebhookEvent(false, false, false, null, null, "Invalid Stripe signature");
        }

        using var doc = JsonDocument.Parse(rawBody);
        var type = doc.RootElement.GetProperty("type").GetString();
        var dataObject = doc.RootElement.GetProperty("data").GetProperty("object");
        var intentId = dataObject.TryGetProperty("id", out var idEl) ? idEl.GetString() : null;

        return type switch
        {
            "payment_intent.succeeded" => new GatewayWebhookEvent(true, true, false, intentId, intentId, null),
            "payment_intent.payment_failed" => new GatewayWebhookEvent(true, false, true, intentId, intentId, "Stripe payment failed"),
            _ => new GatewayWebhookEvent(true, false, false, intentId, intentId, null)
        };
    }

    private static bool VerifyStripeSignature(string payload, string header, string secret)
    {
        if (string.IsNullOrWhiteSpace(header)) return false;

        string? timestamp = null;
        string? v1Sig = null;

        foreach (var part in header.Split(','))
        {
            var kv = part.Split('=', 2);
            if (kv.Length != 2) continue;
            if (kv[0].Trim() == "t") timestamp = kv[1].Trim();
            if (kv[0].Trim() == "v1") v1Sig = kv[1].Trim();
        }

        if (timestamp is null || v1Sig is null) return false;

        var signedPayload = $"{timestamp}.{payload}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var computed = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(signedPayload))).ToLowerInvariant();
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(computed), Encoding.UTF8.GetBytes(v1Sig.ToLowerInvariant()));
    }
}
