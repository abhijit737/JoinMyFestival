using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Festivals.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Festivals.Commands;

public sealed record UploadFestivalMediaCommand(
    Guid FestivalId,
    Stream Content,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    MediaType MediaType,
    bool IsPrimary) : IRequest<FestivalImageDto>;

public sealed class UploadFestivalMediaCommandValidator : AbstractValidator<UploadFestivalMediaCommand>
{
    private static readonly string[] ImageTypes = ["image/jpeg", "image/png", "image/webp"];
    private static readonly string[] VideoTypes = ["video/mp4", "video/webm", "video/quicktime"];

    public UploadFestivalMediaCommandValidator()
    {
        RuleFor(x => x.FestivalId).NotEmpty();
        RuleFor(x => x.FileName).NotEmpty();
        RuleFor(x => x.FileSizeBytes).GreaterThan(0);

        When(x => x.MediaType == MediaType.Image, () =>
        {
            RuleFor(x => x.FileSizeBytes).LessThanOrEqualTo(10 * 1024 * 1024)
                .WithMessage("Festival images must not exceed 10 MB.");
            RuleFor(x => x.ContentType)
                .Must(ct => ImageTypes.Contains(ct.ToLowerInvariant()))
                .WithMessage("Only JPEG, PNG, and WebP images are allowed.");
        });

        When(x => x.MediaType == MediaType.Video, () =>
        {
            RuleFor(x => x.FileSizeBytes).LessThanOrEqualTo(50 * 1024 * 1024)
                .WithMessage("Festival videos must not exceed 50 MB.");
            RuleFor(x => x.ContentType)
                .Must(ct => VideoTypes.Contains(ct.ToLowerInvariant()))
                .WithMessage("Only MP4, WebM, and QuickTime videos are allowed.");
        });
    }
}

public sealed class UploadFestivalMediaCommandHandler(
    ICurrentUserService currentUserService,
    IFestivalRepository festivalRepository,
    IStorageService storageService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UploadFestivalMediaCommand, FestivalImageDto>
{
    public async Task<FestivalImageDto> Handle(UploadFestivalMediaCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new ForbiddenException("User is not authenticated.");

        var festival = await festivalRepository.GetByIdWithDetailsAsync(request.FestivalId, cancellationToken)
            ?? throw new NotFoundException("Festival", request.FestivalId);

        if (festival.Host.UserId != userId)
        {
            throw new ForbiddenException("You can only upload media to your own festivals.");
        }

        var url = await storageService.UploadPublicMediaAsync(
            request.Content,
            request.FileName,
            request.ContentType,
            $"festivals/{festival.Id}/media",
            cancellationToken);

        if (request.IsPrimary)
        {
            foreach (var existing in festival.Images)
            {
                existing.IsPrimary = false;
            }
        }

        var media = new FestivalImage
        {
            FestivalId = festival.Id,
            MediaUrl = url,
            MediaType = request.MediaType,
            IsPrimary = request.IsPrimary || festival.Images.Count == 0,
            DisplayOrder = festival.Images.Count
        };

        await unitOfWork.Repository<FestivalImage>().AddAsync(media, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new FestivalImageDto(media.Id, media.MediaUrl, media.MediaType, media.IsPrimary, media.DisplayOrder);
    }
}
