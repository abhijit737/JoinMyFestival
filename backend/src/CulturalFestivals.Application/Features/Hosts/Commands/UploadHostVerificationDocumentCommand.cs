using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Hosts.Commands;

public sealed record UploadHostVerificationDocumentCommand(
    Stream Content,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string GovernmentIdType) : IRequest<Unit>;

public sealed class UploadHostVerificationDocumentCommandValidator : AbstractValidator<UploadHostVerificationDocumentCommand>
{
    private static readonly string[] AllowedContentTypes = ["application/pdf", "image/jpeg", "image/png"];

    public UploadHostVerificationDocumentCommandValidator()
    {
        RuleFor(x => x.FileName).NotEmpty();
        RuleFor(x => x.GovernmentIdType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.FileSizeBytes).GreaterThan(0).LessThanOrEqualTo(10 * 1024 * 1024)
            .WithMessage("Verification document must not exceed 10 MB.");
        RuleFor(x => x.ContentType)
            .Must(ct => AllowedContentTypes.Contains(ct.ToLowerInvariant()))
            .WithMessage("Only PDF, JPEG, and PNG documents are allowed.");
    }
}

public sealed class UploadHostVerificationDocumentCommandHandler(
    ICurrentUserService currentUserService,
    IHostRepository hostRepository,
    IStorageService storageService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UploadHostVerificationDocumentCommand, Unit>
{
    public async Task<Unit> Handle(UploadHostVerificationDocumentCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new ForbiddenException("User is not authenticated.");

        var host = await hostRepository.GetByUserIdWithUserAsync(userId, cancellationToken)
            ?? throw new NotFoundException("HostProfile", userId);

        var blobPath = await storageService.UploadPrivateDocumentAsync(
            request.Content,
            request.FileName,
            request.ContentType,
            $"hosts/{host.Id}/kyc",
            cancellationToken);

        host.AttachVerificationDocument(blobPath, request.GovernmentIdType);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
