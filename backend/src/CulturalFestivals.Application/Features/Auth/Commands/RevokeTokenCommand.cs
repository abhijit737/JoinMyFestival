using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Auth.Commands;

public sealed record RevokeTokenCommand(string RefreshToken) : IRequest<Unit>;

public sealed class RevokeTokenCommandValidator : AbstractValidator<RevokeTokenCommand>
{
    public RevokeTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

public sealed class RevokeTokenCommandHandler(
    IUserAuthRepository userAuthRepository,
    IUnitOfWork unitOfWork,
    ITokenService tokenService,
    ICurrentUserService currentUserService,
    IDateTimeProvider dateTimeProvider)
    : IRequestHandler<RevokeTokenCommand, Unit>
{
    public async Task<Unit> Handle(RevokeTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = tokenService.HashToken(request.RefreshToken);
        var existingToken = await userAuthRepository.GetRefreshTokenWithUserAsync(tokenHash, cancellationToken);

        if (existingToken is null || existingToken.UserId != currentUserService.UserId)
        {
            throw new ForbiddenException("Cannot revoke this token.");
        }

        if (!existingToken.IsRevoked)
        {
            existingToken.RevokedAt = dateTimeProvider.UtcNow;
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Unit.Value;
    }
}
