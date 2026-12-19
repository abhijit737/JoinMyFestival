using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Auth.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Auth.Commands;

public sealed record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResponse>;

public sealed class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

public sealed class RefreshTokenCommandHandler(
    IUserAuthRepository userAuthRepository,
    IUnitOfWork unitOfWork,
    ITokenService tokenService,
    IDateTimeProvider dateTimeProvider)
    : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = tokenService.HashToken(request.RefreshToken);
        var existingToken = await userAuthRepository.GetRefreshTokenWithUserAsync(tokenHash, cancellationToken);

        if (existingToken is null)
        {
            throw new ForbiddenException("Invalid refresh token.");
        }

        // Reuse detection: if a revoked token is presented again, revoke all active tokens for this user.
        if (existingToken.IsRevoked)
        {
            await userAuthRepository.RevokeAllActiveRefreshTokensAsync(existingToken.UserId, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw new ForbiddenException("Refresh token reuse detected. Please log in again.");
        }

        if (existingToken.IsExpired)
        {
            throw new ForbiddenException("Refresh token has expired.");
        }

        var user = existingToken.User;
        user.EnsureCanAuthenticate();

        var roleName = user.Role.Name;
        var (accessToken, accessExpiresAt) = tokenService.GenerateAccessToken(user, roleName);
        var (newRawRefresh, newRefreshHash, newRefreshExpiresAt) = tokenService.GenerateRefreshToken();

        existingToken.RevokedAt = dateTimeProvider.UtcNow;
        existingToken.ReplacedByTokenHash = newRefreshHash;

        await unitOfWork.Repository<RefreshToken>().AddAsync(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = newRefreshHash,
            ExpiresAt = newRefreshExpiresAt
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            user.Id,
            user.Email,
            user.FullName,
            roleName,
            user.PreferredCurrency,
            accessToken,
            accessExpiresAt,
            newRawRefresh,
            newRefreshExpiresAt,
            user.HostProfile?.ApprovalStatus.ToString());
    }
}
