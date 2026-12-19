using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Application.Common.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Email { get; }
    UserRole? Role { get; }
    bool IsAuthenticated { get; }
}

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}

public interface IStorageService
{
    Task<string> UploadPublicMediaAsync(Stream content, string fileName, string contentType, string folder, CancellationToken cancellationToken = default);
    Task<string> UploadPrivateDocumentAsync(Stream content, string fileName, string contentType, string folder, CancellationToken cancellationToken = default);
    Task<string> GetPrivateDocumentSasUrlAsync(string blobPath, TimeSpan expiry);
    Task DeleteAsync(string blobUrlOrPath, bool isPrivate = false, CancellationToken cancellationToken = default);
}

public interface IEmailService
{
    Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default);
}

public interface IQrCodeService
{
    string GenerateBase64Png(string payload);
}
