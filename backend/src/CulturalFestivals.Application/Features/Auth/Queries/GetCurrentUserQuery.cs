using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Auth.DTOs;
using CulturalFestivals.Domain.Common;
using MediatR;

namespace CulturalFestivals.Application.Features.Auth.Queries;

public sealed record GetCurrentUserQuery : IRequest<UserProfileResponse>;

public sealed class GetCurrentUserQueryHandler(
    ICurrentUserService currentUserService,
    IUserAuthRepository userAuthRepository)
    : IRequestHandler<GetCurrentUserQuery, UserProfileResponse>
{
    public async Task<UserProfileResponse> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new ForbiddenException("User is not authenticated.");

        var user = await userAuthRepository.GetByIdWithProfilesAsync(userId, cancellationToken)
            ?? throw new NotFoundException("User", userId);

        return new UserProfileResponse(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.PhoneNumber,
            user.ProfileImageUrl,
            user.PreferredCurrency,
            user.Role.Name,
            user.IsEmailVerified,
            user.HostProfile?.Id,
            user.HostProfile?.ApprovalStatus.ToString(),
            user.VisitorProfile?.Id);
    }
}
