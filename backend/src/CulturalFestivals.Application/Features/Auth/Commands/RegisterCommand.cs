using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Features.Auth.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;
using CulturalFestivals.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace CulturalFestivals.Application.Features.Auth.Commands;

public sealed record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    UserRole Role,
    string? PhoneNumber,
    string PreferredCurrency,
    string? Country,
    string? City,
    string? OrganizationName) : IRequest<AuthResponse>;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit.");
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PreferredCurrency).NotEmpty().Length(3);
        RuleFor(x => x.Role)
            .Must(r => r is UserRole.Host or UserRole.Visitor)
            .WithMessage("Public registration is only allowed for Host or Visitor roles.");

        When(x => x.Role == UserRole.Host, () =>
        {
            RuleFor(x => x.Country).NotEmpty().MaximumLength(100);
            RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        });
    }
}

public sealed class RegisterCommandHandler(
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ITokenService tokenService)
    : IRequestHandler<RegisterCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var userRepo = unitOfWork.Repository<User>();

        if (await userRepo.AnyAsync(u => u.Email == normalizedEmail, cancellationToken))
        {
            throw new ConflictException($"An account with email '{normalizedEmail}' already exists.");
        }

        var roleId = (int)request.Role;
        var roleName = request.Role.ToString();

        var user = new User
        {
            RoleId = roleId,
            Email = normalizedEmail,
            PasswordHash = passwordHasher.Hash(request.Password),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            PreferredCurrency = request.PreferredCurrency.Trim().ToUpperInvariant(),
            IsActive = true
        };

        string? hostApprovalStatus = null;

        await unitOfWork.BeginTransactionAsync(cancellationToken: cancellationToken);
        try
        {
            await userRepo.AddAsync(user, cancellationToken);

            if (request.Role == UserRole.Host)
            {
                var hostProfile = new HostProfile
                {
                    UserId = user.Id,
                    OrganizationName = request.OrganizationName?.Trim(),
                    Country = request.Country!.Trim(),
                    City = request.City!.Trim(),
                    ApprovalStatus = ApprovalStatus.Pending
                };
                await unitOfWork.Repository<HostProfile>().AddAsync(hostProfile, cancellationToken);
                hostApprovalStatus = hostProfile.ApprovalStatus.ToString();
            }
            else
            {
                var visitorProfile = new VisitorProfile
                {
                    UserId = user.Id
                };
                await unitOfWork.Repository<VisitorProfile>().AddAsync(visitorProfile, cancellationToken);
            }

            var (accessToken, accessExpiresAt) = tokenService.GenerateAccessToken(user, roleName);
            var (rawRefresh, refreshHash, refreshExpiresAt) = tokenService.GenerateRefreshToken();

            await unitOfWork.Repository<RefreshToken>().AddAsync(new RefreshToken
            {
                UserId = user.Id,
                TokenHash = refreshHash,
                ExpiresAt = refreshExpiresAt
            }, cancellationToken);

            await unitOfWork.CommitTransactionAsync(cancellationToken);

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
                hostApprovalStatus);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}
