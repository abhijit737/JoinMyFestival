using System.Text.Json;
using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Festivals.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Enums;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Festivals.Commands;

public sealed record UpdateFestivalCommand(
    Guid FestivalId,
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

public sealed class UpdateFestivalCommandValidator : AbstractValidator<UpdateFestivalCommand>
{
    public UpdateFestivalCommandValidator()
    {
        RuleFor(x => x.FestivalId).NotEmpty();
        RuleFor(x => x.CategoryId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MinimumLength(30);
        RuleFor(x => x.PricePerPerson).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Currency).NotEmpty().Length(3);
    }
}

public sealed class UpdateFestivalCommandHandler(
    ICurrentUserService currentUserService,
    IFestivalRepository festivalRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateFestivalCommand, FestivalDetailDto>
{
    public async Task<FestivalDetailDto> Handle(UpdateFestivalCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new ForbiddenException("User is not authenticated.");

        var festival = await festivalRepository.GetByIdWithDetailsAsync(request.FestivalId, cancellationToken)
            ?? throw new NotFoundException("Festival", request.FestivalId);

        if (festival.Host.UserId != userId)
        {
            throw new ForbiddenException("You can only edit your own festivals.");
        }

        if (festival.Status is FestivalStatus.Completed or FestivalStatus.Cancelled)
        {
            throw new BusinessRuleException("Completed or cancelled festivals cannot be modified.");
        }

        festival.CategoryId = request.CategoryId;
        festival.Name = request.Name.Trim();
        festival.Description = request.Description.Trim();
        festival.Country = request.Country.Trim();
        festival.State = request.State?.Trim();
        festival.City = request.City.Trim();
        festival.CompleteAddress = request.CompleteAddress.Trim();
        festival.Latitude = request.Latitude;
        festival.Longitude = request.Longitude;
        festival.PricePerPerson = request.PricePerPerson;
        festival.Currency = request.Currency.Trim().ToUpperInvariant();
        festival.AgeRestriction = request.AgeRestriction?.Trim();
        festival.LanguagesSupported = request.LanguagesSupported.Trim();
        festival.WhatsIncluded = JsonSerializer.Serialize(request.WhatsIncluded);
        festival.WhatsExcluded = JsonSerializer.Serialize(request.WhatsExcluded);
        festival.CancellationPolicy = request.CancellationPolicy.Trim();
        festival.FreeCancellationHours = request.FreeCancellationHours;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return FestivalMapper.ToDetailDto(festival);
    }
}
