using System.Text.Json;
using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Festivals.Commands;

public sealed record SubmitFestivalCommand(Guid FestivalId) : IRequest<Unit>;

public sealed class SubmitFestivalCommandHandler(
    ICurrentUserService currentUserService,
    IFestivalRepository festivalRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitFestivalCommand, Unit>
{
    public async Task<Unit> Handle(SubmitFestivalCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();
        var festival = await festivalRepository.GetByIdWithDetailsAsync(request.FestivalId, cancellationToken)
            ?? throw new NotFoundException("Festival", request.FestivalId);

        if (festival.Host.UserId != userId)
        {
            throw new ForbiddenException("You can only submit your own festivals.");
        }

        festival.SubmitForApproval();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

public sealed record ReviewFestivalCommand(Guid FestivalId, bool Approve, string? RejectionReason) : IRequest<Unit>;

public sealed class ReviewFestivalCommandValidator : AbstractValidator<ReviewFestivalCommand>
{
    public ReviewFestivalCommandValidator()
    {
        RuleFor(x => x.FestivalId).NotEmpty();
        When(x => !x.Approve, () => RuleFor(x => x.RejectionReason).NotEmpty().MaximumLength(500));
    }
}

public sealed class ReviewFestivalCommandHandler(
    ICurrentUserService currentUserService,
    IFestivalRepository festivalRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReviewFestivalCommand, Unit>
{
    public async Task<Unit> Handle(ReviewFestivalCommand request, CancellationToken cancellationToken)
    {
        var adminId = currentUserService.UserId ?? throw new ForbiddenException();
        var festival = await festivalRepository.GetByIdWithDetailsAsync(request.FestivalId, cancellationToken)
            ?? throw new NotFoundException("Festival", request.FestivalId);

        var oldStatus = festival.Status.ToString();

        if (request.Approve)
        {
            festival.Approve(adminId);
        }
        else
        {
            festival.Reject(adminId, request.RejectionReason!);
        }

        await unitOfWork.Repository<AuditLog>().AddAsync(new AuditLog
        {
            UserId = adminId,
            Action = request.Approve ? "ApproveFestival" : "RejectFestival",
            EntityName = nameof(Festival),
            EntityId = festival.Id.ToString(),
            OldValues = JsonSerializer.Serialize(new { Status = oldStatus }),
            NewValues = JsonSerializer.Serialize(new { Status = festival.Status.ToString(), festival.RejectionReason })
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

public sealed record PublishFestivalCommand(Guid FestivalId) : IRequest<Unit>;

public sealed class PublishFestivalCommandHandler(
    ICurrentUserService currentUserService,
    IFestivalRepository festivalRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PublishFestivalCommand, Unit>
{
    public async Task<Unit> Handle(PublishFestivalCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();
        var festival = await festivalRepository.GetByIdWithDetailsAsync(request.FestivalId, cancellationToken)
            ?? throw new NotFoundException("Festival", request.FestivalId);

        if (festival.Host.UserId != userId)
        {
            throw new ForbiddenException("You can only publish your own festivals.");
        }

        festival.Publish();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

public sealed record CancelFestivalCommand(Guid FestivalId) : IRequest<Unit>;

public sealed class CancelFestivalCommandHandler(
    ICurrentUserService currentUserService,
    IFestivalRepository festivalRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CancelFestivalCommand, Unit>
{
    public async Task<Unit> Handle(CancelFestivalCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();
        var festival = await festivalRepository.GetByIdWithDetailsAsync(request.FestivalId, cancellationToken)
            ?? throw new NotFoundException("Festival", request.FestivalId);

        var isOwner = festival.Host.UserId == userId;
        var isAdmin = currentUserService.Role == UserRole.SuperAdmin;
        if (!isOwner && !isAdmin)
        {
            throw new ForbiddenException("Only the owning host or SuperAdmin can cancel this festival.");
        }

        festival.Cancel();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
