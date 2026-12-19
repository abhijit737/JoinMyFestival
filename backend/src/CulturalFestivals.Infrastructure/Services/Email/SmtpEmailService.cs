using System.Net;
using System.Net.Mail;
using CulturalFestivals.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CulturalFestivals.Infrastructure.Services.Email;

/// <summary>
/// Free-tier compatible SMTP email sender (works with Brevo/Resend/Gmail SMTP),
/// logging emails in development when SMTP is not configured.
/// </summary>
public sealed class SmtpEmailService(
    IConfiguration configuration,
    ILogger<SmtpEmailService> logger) : IEmailService
{
    public async Task SendAsync(
        string toEmail,
        string subject,
        string htmlBody,
        CancellationToken cancellationToken = default)
    {
        var host = configuration["Email:SmtpHost"];
        if (string.IsNullOrWhiteSpace(host))
        {
            logger.LogInformation("[DEV EMAIL] To: {To} | Subject: {Subject}", toEmail, subject);
            return;
        }

        var port = int.TryParse(configuration["Email:SmtpPort"], out var p) ? p : 587;
        var user = configuration["Email:Username"];
        var pass = configuration["Email:Password"];
        var from = configuration["Email:FromEmail"] ?? "noreply@culturepass.local";

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(user, pass)
        };

        using var message = new MailMessage(from, toEmail, subject, htmlBody) { IsBodyHtml = true };
        await client.SendMailAsync(message, cancellationToken);
    }
}
