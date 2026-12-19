using System.Text.Json;
using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Festivals.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Admin.Commands;

public sealed record UpdateCommissionCommand(decimal CommissionPercent) : IRequest<Unit>;

public sealed class UpdateCommissionCommandValidator : AbstractValidator<UpdateCommissionCommand>
{
    public UpdateCommissionCommandValidator()
    {
        RuleFor(x => x.CommissionPercent).InclusiveBetween(0, 100);
    }
}

public sealed class UpdateCommissionCommandHandler(
    ICurrentUserService currentUserService,
    IPaymentRepository paymentRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider)
    : IRequestHandler<UpdateCommissionCommand, Unit>
{
    public async Task<Unit> Handle(UpdateCommissionCommand request, CancellationToken cancellationToken)
    {
        var adminId = currentUserService.UserId ?? throw new ForbiddenException();
        var settings = await paymentRepository.GetPlatformSettingsAsync(cancellationToken);
        var oldPercent = settings.DefaultCommissionPercent;

        settings.UpdateCommission(request.CommissionPercent, adminId, dateTimeProvider.UtcNow);
        unitOfWork.Repository<PlatformSetting>().Update(settings);

        await unitOfWork.Repository<AuditLog>().AddAsync(new AuditLog
        {
            UserId = adminId,
            Action = "UpdateCommission",
            EntityName = nameof(PlatformSetting),
            EntityId = settings.Id.ToString(),
            OldValues = JsonSerializer.Serialize(new { DefaultCommissionPercent = oldPercent }),
            NewValues = JsonSerializer.Serialize(new { DefaultCommissionPercent = settings.DefaultCommissionPercent })
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

public sealed record ToggleUserSuspensionCommand(Guid UserId, bool Suspend, string? Reason) : IRequest<Unit>;

public sealed class ToggleUserSuspensionCommandValidator : AbstractValidator<ToggleUserSuspensionCommand>
{
    public ToggleUserSuspensionCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        When(x => x.Suspend, () => RuleFor(x => x.Reason).NotEmpty().MaximumLength(500));
    }
}

public sealed class ToggleUserSuspensionCommandHandler(
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ToggleUserSuspensionCommand, Unit>
{
    public async Task<Unit> Handle(ToggleUserSuspensionCommand request, CancellationToken cancellationToken)
    {
        var adminId = currentUserService.UserId ?? throw new ForbiddenException();
        if (request.UserId == adminId)
        {
            throw new BusinessRuleException("You cannot suspend your own SuperAdmin account.");
        }

        var user = await unitOfWork.Repository<User>().GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException("User", request.UserId);

        user.IsSuspended = request.Suspend;
        user.SuspendedReason = request.Suspend ? request.Reason?.Trim() : null;

        await unitOfWork.Repository<AuditLog>().AddAsync(new AuditLog
        {
            UserId = adminId,
            Action = request.Suspend ? "SuspendUser" : "ActivateUser",
            EntityName = nameof(User),
            EntityId = user.Id.ToString(),
            NewValues = JsonSerializer.Serialize(new { user.IsSuspended, user.SuspendedReason })
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

public sealed record CreateCategoryCommand(string Name, string? Description, string? IconUrl, int DisplayOrder)
    : IRequest<CategoryDto>;

public sealed class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).MaximumLength(500);
    }
}

public sealed class CreateCategoryCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCategoryCommand, CategoryDto>
{
    public async Task<CategoryDto> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var slug = string.Join("-", request.Name.Trim().ToLowerInvariant()
            .Split([' ', '_', '&'], StringSplitOptions.RemoveEmptyEntries));

        var repo = unitOfWork.Repository<FestivalCategory>();
        if (await repo.AnyAsync(c => c.Slug == slug || c.Name == request.Name.Trim(), cancellationToken))
        {
            throw new ConflictException($"Category '{request.Name}' already exists.");
        }

        var category = new FestivalCategory
        {
            Name = request.Name.Trim(),
            Slug = slug,
            Description = request.Description?.Trim(),
            IconUrl = request.IconUrl?.Trim(),
            DisplayOrder = request.DisplayOrder,
            IsActive = true
        };

        await repo.AddAsync(category, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CategoryDto(category.Id, category.Name, category.Slug, category.Description, category.IconUrl);
    }
}

public sealed record ResolveDisputeCommand(Guid DisputeId, string ResolutionNotes) : IRequest<Unit>;

public sealed class ResolveDisputeCommandValidator : AbstractValidator<ResolveDisputeCommand>
{
    public ResolveDisputeCommandValidator()
    {
        RuleFor(x => x.DisputeId).NotEmpty();
        RuleFor(x => x.ResolutionNotes).NotEmpty().MaximumLength(2000);
    }
}

public sealed class ResolveDisputeCommandHandler(
    ICurrentUserService currentUserService,
    IAdminRepository adminRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider)
    : IRequestHandler<ResolveDisputeCommand, Unit>
{
    public async Task<Unit> Handle(ResolveDisputeCommand request, CancellationToken cancellationToken)
    {
        var adminId = currentUserService.UserId ?? throw new ForbiddenException();
        var dispute = await adminRepository.GetDisputeByIdAsync(request.DisputeId, cancellationToken)
            ?? throw new NotFoundException("Dispute", request.DisputeId);

        dispute.Resolve(adminId, request.ResolutionNotes, dateTimeProvider.UtcNow);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

public sealed record ProcessPayoutCommand(Guid PayoutId, bool Approve, string? ProviderTransferId, string? AdminNotes)
    : IRequest<Unit>;

public sealed class ProcessPayoutCommandHandler(
    ICurrentUserService currentUserService,
    IAdminRepository adminRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider)
    : IRequestHandler<ProcessPayoutCommand, Unit>
{
    public async Task<Unit> Handle(ProcessPayoutCommand request, CancellationToken cancellationToken)
    {
        var adminId = currentUserService.UserId ?? throw new ForbiddenException();
        var payout = await adminRepository.GetPayoutByIdAsync(request.PayoutId, cancellationToken)
            ?? throw new NotFoundException("HostPayout", request.PayoutId);

        var now = dateTimeProvider.UtcNow;
        if (request.Approve)
        {
            payout.MarkPaid(adminId, request.ProviderTransferId, request.AdminNotes, now);
        }
        else
        {
            payout.Reject(adminId, request.AdminNotes ?? "Rejected by admin", now);
        }

        await unitOfWork.Repository<AuditLog>().AddAsync(new AuditLog
        {
            UserId = adminId,
            Action = request.Approve ? "ApprovePayout" : "RejectPayout",
            EntityName = nameof(HostPayout),
            EntityId = payout.Id.ToString(),
            NewValues = JsonSerializer.Serialize(new { Status = payout.Status.ToString(), payout.ProviderTransferId })
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
