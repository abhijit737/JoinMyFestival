using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Festivals.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Festivals.Commands;

public sealed record AddFestivalScheduleCommand(
    Guid FestivalId,
    DateOnly StartDate,
    DateOnly EndDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int MaxCapacity) : IRequest<FestivalScheduleDto>;

public sealed class AddFestivalScheduleCommandValidator : AbstractValidator<AddFestivalScheduleCommand>
{
    public AddFestivalScheduleCommandValidator()
    {
        RuleFor(x => x.FestivalId).NotEmpty();
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate);
        RuleFor(x => x.MaxCapacity).GreaterThan(0);
    }
}

public sealed class AddFestivalScheduleCommandHandler(
    ICurrentUserService currentUserService,
    IFestivalRepository festivalRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddFestivalScheduleCommand, FestivalScheduleDto>
{
    public async Task<FestivalScheduleDto> Handle(AddFestivalScheduleCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new ForbiddenException("User is not authenticated.");

        var festival = await festivalRepository.GetByIdWithDetailsAsync(request.FestivalId, cancellationToken)
            ?? throw new NotFoundException("Festival", request.FestivalId);

        if (festival.Host.UserId != userId)
        {
            throw new ForbiddenException("You can only add schedules to your own festivals.");
        }

        var schedule = new FestivalSchedule
        {
            FestivalId = festival.Id,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            MaxCapacity = request.MaxCapacity,
            AvailableSeats = request.MaxCapacity,
            IsActive = true
        };

        await unitOfWork.Repository<FestivalSchedule>().AddAsync(schedule, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new FestivalScheduleDto(
            schedule.Id,
            schedule.StartDate,
            schedule.EndDate,
            schedule.StartTime,
            schedule.EndTime,
            schedule.MaxCapacity,
            schedule.AvailableSeats,
            schedule.IsActive);
    }
}
