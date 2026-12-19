using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Hosts.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Hosts.Commands;

public sealed record UpdateHostProfileCommand(
    string? OrganizationName,
    string? Bio,
    string Country,
    string City,
    string? Address,
    string? LanguagesSpoken,
    string? PhoneNumber) : IRequest<HostProfileDto>;

public sealed class UpdateHostProfileCommandValidator : AbstractValidator<UpdateHostProfileCommand>
{
    public UpdateHostProfileCommandValidator()
    {
        RuleFor(x => x.OrganizationName).MaximumLength(200);
        RuleFor(x => x.Bio).MaximumLength(4000);
        RuleFor(x => x.Country).NotEmpty().MaximumLength(100);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Address).MaximumLength(500);
        RuleFor(x => x.LanguagesSpoken).MaximumLength(500);
        RuleFor(x => x.PhoneNumber).MaximumLength(30);
    }
}

public sealed class UpdateHostProfileCommandHandler(
    ICurrentUserService currentUserService,
    IHostRepository hostRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateHostProfileCommand, HostProfileDto>
{
    public async Task<HostProfileDto> Handle(UpdateHostProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new ForbiddenException("User is not authenticated.");

        var host = await hostRepository.GetByUserIdWithUserAsync(userId, cancellationToken)
            ?? throw new NotFoundException("HostProfile", userId);

        host.UpdateDetails(
            request.OrganizationName,
            request.Bio,
            request.Country,
            request.City,
            request.Address,
            request.LanguagesSpoken);

        if (request.PhoneNumber is not null)
        {
            host.User.PhoneNumber = request.PhoneNumber.Trim();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new HostProfileDto(
            host.Id,
            host.UserId,
            host.User.FullName,
            host.User.Email,
            host.User.ProfileImageUrl,
            host.OrganizationName,
            host.Bio,
            host.Country,
            host.City,
            host.Address,
            host.LanguagesSpoken,
            host.GovernmentIdType,
            !string.IsNullOrWhiteSpace(host.VerificationDocUrl),
            host.ApprovalStatus.ToString(),
            host.RejectionReason,
            host.AverageRating,
            host.TotalReviews,
            host.CreatedAt);
    }
}
