using System.Text.Json;
using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Hosts.Commands;

public sealed record ReviewHostCommand(
    Guid HostId,
    bool Approve,
    string? RejectionReason) : IRequest<Unit>;

public sealed class ReviewHostCommandValidator : AbstractValidator<ReviewHostCommand>
{
    public ReviewHostCommandValidator()
    {
        RuleFor(x => x.HostId).NotEmpty();
        When(x => !x.Approve, () =>
        {
            RuleFor(x => x.RejectionReason)
                .NotEmpty()
                .MaximumLength(500);
        });
    }
}

public sealed class ReviewHostCommandHandler(
    ICurrentUserService currentUserService,
    IHostRepository hostRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReviewHostCommand, Unit>
{
    public async Task<Unit> Handle(ReviewHostCommand request, CancellationToken cancellationToken)
    {
        var adminId = currentUserService.UserId
            ?? throw new ForbiddenException("Admin authentication required.");

        var host = await hostRepository.GetByIdWithUserAsync(request.HostId, cancellationToken)
            ?? throw new NotFoundException("HostProfile", request.HostId);

        var oldStatus = host.ApprovalStatus.ToString();

        if (request.Approve)
        {
            host.Approve(adminId);
        }
        else
        {
            host.Reject(adminId, request.RejectionReason!);
        }

        await unitOfWork.Repository<AuditLog>().AddAsync(new AuditLog
        {
            UserId = adminId,
            Action = request.Approve ? "ApproveHost" : "RejectHost",
            EntityName = nameof(HostProfile),
            EntityId = host.Id.ToString(),
            OldValues = JsonSerializer.Serialize(new { ApprovalStatus = oldStatus }),
            NewValues = JsonSerializer.Serialize(new { ApprovalStatus = host.ApprovalStatus.ToString(), host.RejectionReason })
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
