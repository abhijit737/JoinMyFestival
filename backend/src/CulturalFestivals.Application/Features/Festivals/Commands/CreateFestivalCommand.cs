using System.Text.Json;
using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Festivals.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Festivals.Commands;

public sealed record CreateFestivalCommand(
    int CategoryId,
    string Name,
    string Description,
    string Country,
    string? State,
    string City,
    string CompleteAddress,
    decimal Latitude,
    decimal Longitude,
    decimal PricePerPerson,
    string Currency,
    string? AgeRestriction,
    string LanguagesSupported,
    IReadOnlyList<string> WhatsIncluded,
    IReadOnlyList<string> WhatsExcluded,
    string CancellationPolicy,
    int FreeCancellationHours) : IRequest<FestivalDetailDto>;

public sealed class CreateFestivalCommandValidator : AbstractValidator<CreateFestivalCommand>
{
    public CreateFestivalCommandValidator()
    {
        RuleFor(x => x.CategoryId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MinimumLength(30);
        RuleFor(x => x.Country).NotEmpty().MaximumLength(100);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.CompleteAddress).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
        RuleFor(x => x.PricePerPerson).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Currency).NotEmpty().Length(3);
        RuleFor(x => x.LanguagesSupported).NotEmpty().MaximumLength(300);
        RuleFor(x => x.CancellationPolicy).NotEmpty();
        RuleFor(x => x.FreeCancellationHours).GreaterThanOrEqualTo(0);
    }
}

public sealed class CreateFestivalCommandHandler(
    ICurrentUserService currentUserService,
    IHostRepository hostRepository,
    IFestivalRepository festivalRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateFestivalCommand, FestivalDetailDto>
{
    public async Task<FestivalDetailDto> Handle(CreateFestivalCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new ForbiddenException("User is not authenticated.");

        var host = await hostRepository.GetByUserIdWithUserAsync(userId, cancellationToken)
            ?? throw new NotFoundException("HostProfile", userId);

        if (host.ApprovalStatus != ApprovalStatus.Approved)
        {
            throw new ForbiddenException("Your host profile must be approved before creating festivals.");
        }

        if (!await festivalRepository.CategoryExistsAsync(request.CategoryId, cancellationToken))
        {
            throw new NotFoundException("FestivalCategory", request.CategoryId);
        }

        var slugBase = string.Join("-", request.Name.Trim().ToLowerInvariant()
            .Split([' ', '_', '/'], StringSplitOptions.RemoveEmptyEntries));
        var slug = $"{slugBase}-{Guid.NewGuid().ToString("N")[..6]}";

        var festival = new Festival
        {
            HostId = host.Id,
            CategoryId = request.CategoryId,
            Name = request.Name.Trim(),
            Slug = slug,
            Description = request.Description.Trim(),
            Country = request.Country.Trim(),
            State = request.State?.Trim(),
            City = request.City.Trim(),
            CompleteAddress = request.CompleteAddress.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            PricePerPerson = request.PricePerPerson,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            AgeRestriction = request.AgeRestriction?.Trim(),
            LanguagesSupported = request.LanguagesSupported.Trim(),
            WhatsIncluded = JsonSerializer.Serialize(request.WhatsIncluded),
            WhatsExcluded = JsonSerializer.Serialize(request.WhatsExcluded),
            CancellationPolicy = request.CancellationPolicy.Trim(),
            FreeCancellationHours = request.FreeCancellationHours,
            Status = FestivalStatus.Draft
        };

        await unitOfWork.Repository<Festival>().AddAsync(festival, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var created = await festivalRepository.GetByIdWithDetailsAsync(festival.Id, cancellationToken)
            ?? throw new NotFoundException("Festival", festival.Id);

        return FestivalMapper.ToDetailDto(created);
    }
}

internal static class FestivalMapper
{
    private static readonly JsonSerializerOptions JsonOpts = new();

    public static FestivalDetailDto ToDetailDto(Festival f)
    {
        var included = JsonSerializer.Deserialize<List<string>>(f.WhatsIncluded, JsonOpts) ?? [];
        var excluded = JsonSerializer.Deserialize<List<string>>(f.WhatsExcluded, JsonOpts) ?? [];

        return new FestivalDetailDto(
            f.Id,
            f.HostId,
            f.Host.User.FullName,
            f.Host.OrganizationName,
            f.CategoryId,
            f.Category.Name,
            f.Name,
            f.Slug,
            f.Description,
            f.Country,
            f.State,
            f.City,
            f.CompleteAddress,
            f.Latitude,
            f.Longitude,
            f.PricePerPerson,
            f.Currency,
            f.AgeRestriction,
            f.LanguagesSupported,
            included,
            excluded,
            f.CancellationPolicy,
            f.FreeCancellationHours,
            f.Status.ToString(),
            f.RejectionReason,
            f.AverageRating,
            f.TotalReviews,
            f.Images.OrderBy(i => i.DisplayOrder).Select(i => new FestivalImageDto(i.Id, i.MediaUrl, i.MediaType, i.IsPrimary, i.DisplayOrder)).ToList(),
            f.Schedules.OrderBy(s => s.StartDate).Select(s => new FestivalScheduleDto(s.Id, s.StartDate, s.EndDate, s.StartTime, s.EndTime, s.MaxCapacity, s.AvailableSeats, s.IsActive)).ToList(),
            f.CreatedAt);
    }

    public static FestivalSummaryDto ToSummaryDto(Festival f)
    {
        var primary = f.Images.FirstOrDefault(i => i.IsPrimary)?.MediaUrl
                      ?? f.Images.OrderBy(i => i.DisplayOrder).FirstOrDefault()?.MediaUrl;
        var nextDate = f.Schedules
            .Where(s => s.IsActive && s.EndDate >= DateOnly.FromDateTime(DateTime.UtcNow))
            .OrderBy(s => s.StartDate)
            .Select(s => (DateOnly?)s.StartDate)
            .FirstOrDefault();

        return new FestivalSummaryDto(
            f.Id,
            f.Name,
            f.Slug,
            f.Category.Name,
            f.Country,
            f.City,
            f.PricePerPerson,
            f.Currency,
            f.Status.ToString(),
            primary,
            f.AverageRating,
            f.TotalReviews,
            nextDate);
    }
}
