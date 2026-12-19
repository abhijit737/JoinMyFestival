using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Visitors.DTOs;
using CulturalFestivals.Domain.Common;
using MediatR;

namespace CulturalFestivals.Application.Features.Visitors.Queries;

public sealed record GetVisitorProfileQuery : IRequest<VisitorProfileDto>;

public sealed class GetVisitorProfileQueryHandler(
    ICurrentUserService currentUserService,
    IVisitorRepository visitorRepository)
    : IRequestHandler<GetVisitorProfileQuery, VisitorProfileDto>
{
    public async Task<VisitorProfileDto> Handle(GetVisitorProfileQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();
        var visitor = await visitorRepository.GetByUserIdWithUserAsync(userId, cancellationToken)
            ?? throw new NotFoundException("VisitorProfile", userId);

        return new VisitorProfileDto(
            visitor.Id,
            visitor.UserId,
            visitor.User.Email,
            visitor.User.FirstName,
            visitor.User.LastName,
            visitor.User.PhoneNumber,
            visitor.User.PreferredCurrency,
            visitor.Nationality,
            visitor.PassportCountry,
            visitor.DateOfBirth,
            visitor.EmergencyContact);
    }
}
