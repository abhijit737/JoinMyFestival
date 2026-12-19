using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Auth.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Auth.Commands;

public sealed record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public sealed class LoginCommandHandler(
    IUserAuthRepository userAuthRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ITokenService tokenService)
    : IRequestHandler<LoginCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await userAuthRepository.GetByEmailWithRoleAsync(normalizedEmail, cancellationToken);

        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new BusinessRuleException("Invalid email or password.");
        }

        user.EnsureCanAuthenticate();

        var roleName = user.Role.Name;
        var (accessToken, accessExpiresAt) = tokenService.GenerateAccessToken(user, roleName);
        var (rawRefresh, refreshHash, refreshExpiresAt) = tokenService.GenerateRefreshToken();

        await unitOfWork.Repository<RefreshToken>().AddAsync(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshHash,
            ExpiresAt = refreshExpiresAt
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
            rawRefresh,
            refreshExpiresAt,
            user.HostProfile?.ApprovalStatus.ToString());
    }
}
