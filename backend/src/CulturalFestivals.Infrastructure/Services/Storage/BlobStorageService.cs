using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using CulturalFestivals.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;

namespace CulturalFestivals.Infrastructure.Services.Storage;

/// <summary>
/// Uploads public media and private KYC documents to Azure Blob Storage,
/// falling back to local disk storage when Azure connection string is not configured.
/// </summary>
public sealed class BlobStorageService(IConfiguration configuration) : IStorageService
{
    private readonly string? _connectionString = configuration["Storage:AzureConnectionString"];
    private readonly string _publicContainer = configuration["Storage:PublicContainer"] ?? "public-media";
    private readonly string _privateContainer = configuration["Storage:PrivateContainer"] ?? "private-kyc";
    private readonly string _localBasePath = configuration["Storage:LocalBasePath"]
        ?? Path.Combine(AppContext.BaseDirectory, "local-storage");

    private bool UseAzure => !string.IsNullOrWhiteSpace(_connectionString);

    public async Task<string> UploadPublicMediaAsync(
        Stream content,
        string fileName,
        string contentType,
        string folder,
        CancellationToken cancellationToken = default)
    {
        var blobName = BuildSafeBlobName(folder, fileName);

        if (!UseAzure)
        {
            return await SaveLocalAsync("public", blobName, content, cancellationToken);
        }

        var container = new BlobContainerClient(_connectionString, _publicContainer);
        await container.CreateIfNotExistsAsync(PublicAccessType.Blob, cancellationToken: cancellationToken);

        var blob = container.GetBlobClient(blobName);
        await blob.UploadAsync(content, new BlobHttpHeaders { ContentType = contentType }, cancellationToken: cancellationToken);
        return blob.Uri.ToString();
    }

    public async Task<string> UploadPrivateDocumentAsync(
        Stream content,
        string fileName,
        string contentType,
        string folder,
        CancellationToken cancellationToken = default)
    {
        var blobName = BuildSafeBlobName(folder, fileName);

        if (!UseAzure)
        {
            await SaveLocalAsync("private", blobName, content, cancellationToken);
            return blobName;
        }

        var container = new BlobContainerClient(_connectionString, _privateContainer);
        await container.CreateIfNotExistsAsync(PublicAccessType.None, cancellationToken: cancellationToken);

        var blob = container.GetBlobClient(blobName);
        await blob.UploadAsync(content, new BlobHttpHeaders { ContentType = contentType }, cancellationToken: cancellationToken);
        return blobName;
    }

    public Task<string> GetPrivateDocumentSasUrlAsync(string blobPath, TimeSpan expiry)
    {
        if (!UseAzure)
        {
            return Task.FromResult($"/local-private/{blobPath}");
        }

        var container = new BlobContainerClient(_connectionString, _privateContainer);
        var blob = container.GetBlobClient(blobPath);

        if (!blob.CanGenerateSasUri)
        {
            throw new InvalidOperationException("Blob client cannot generate SAS URI. Ensure account key credentials are used.");
        }

        var sasBuilder = new BlobSasBuilder
        {
            BlobContainerName = _privateContainer,
            BlobName = blobPath,
            Resource = "b",
            ExpiresOn = DateTimeOffset.UtcNow.Add(expiry)
        };
        sasBuilder.SetPermissions(BlobSasPermissions.Read);

        return Task.FromResult(blob.GenerateSasUri(sasBuilder).ToString());
    }

    public async Task DeleteAsync(string blobUrlOrPath, bool isPrivate = false, CancellationToken cancellationToken = default)
    {
        if (!UseAzure)
        {
            var root = isPrivate ? "private" : "public";
            var fullPath = Path.Combine(_localBasePath, root, blobUrlOrPath.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
            return;
        }

        var containerName = isPrivate ? _privateContainer : _publicContainer;
        var container = new BlobContainerClient(_connectionString, containerName);
        var blobName = Uri.TryCreate(blobUrlOrPath, UriKind.Absolute, out var uri)
            ? uri.AbsolutePath.TrimStart('/').Split('/', 2).LastOrDefault() ?? blobUrlOrPath
            : blobUrlOrPath;

        await container.DeleteBlobIfExistsAsync(blobName, cancellationToken: cancellationToken);
    }

    private static string BuildSafeBlobName(string folder, string fileName)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        var cleanFolder = folder.Trim('/');
        return $"{cleanFolder}/{Guid.NewGuid():N}{ext}";
    }

    private async Task<string> SaveLocalAsync(string scope, string blobName, Stream content, CancellationToken cancellationToken)
    {
        var targetPath = Path.Combine(_localBasePath, scope, blobName.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(targetPath)!);
        await using var fileStream = File.Create(targetPath);
        await content.CopyToAsync(fileStream, cancellationToken);
        return $"/storage/{scope}/{blobName}";
    }
}
