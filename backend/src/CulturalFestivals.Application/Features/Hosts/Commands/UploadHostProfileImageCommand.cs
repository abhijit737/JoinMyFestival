using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Hosts.Commands;

public sealed record UploadHostProfileImageCommand(
    Stream Content,
    string FileName,
    string ContentType,
    long FileSizeBytes) : IRequest<string>;

public sealed class UploadHostProfileImageCommandValidator : AbstractValidator<UploadHostProfileImageCommand>
{
    private static readonly string[] AllowedContentTypes = ["image/jpeg", "image/png", "image/webp"];

    public UploadHostProfileImageCommandValidator()
    {
        RuleFor(x => x.FileName).NotEmpty();
        RuleFor(x => x.FileSizeBytes).GreaterThan(0).LessThanOrEqualTo(5 * 1024 * 1024)
            .WithMessage("Profile image must not exceed 5 MB.");
        RuleFor(x => x.ContentType)
            .Must(ct => AllowedContentTypes.Contains(ct.ToLowerInvariant()))
            .WithMessage("Only JPEG, PNG, and WebP images are allowed.");
    }
}

public sealed class UploadHostProfileImageCommandHandler(
    ICurrentUserService currentUserService,
    IHostRepository hostRepository,
    IStorageService storageService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UploadHostProfileImageCommand, string>
{
    public async Task<string> Handle(UploadHostProfileImageCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new ForbiddenException("User is not authenticated.");

        var host = await hostRepository.GetByUserIdWithUserAsync(userId, cancellationToken)
            ?? throw new NotFoundException("HostProfile", userId);

        var url = await storageService.UploadPublicMediaAsync(
            request.Content,
            request.FileName,
            request.ContentType,
            $"hosts/{host.Id}/profile",
            cancellationToken);

        host.User.ProfileImageUrl = url;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return url;
    }
}
