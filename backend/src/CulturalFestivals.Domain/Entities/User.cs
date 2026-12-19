using CulturalFestivals.Domain.Common;

namespace CulturalFestivals.Domain.Entities;

public sealed class User : SoftDeletableEntity
{
    public int RoleId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string PreferredCurrency { get; set; } = "USD";
    public bool IsEmailVerified { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsSuspended { get; set; }
    public string? SuspendedReason { get; set; }

    public Role Role { get; set; } = null!;
    public HostProfile? HostProfile { get; set; }
    public VisitorProfile? VisitorProfile { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    public string FullName => $"{FirstName} {LastName}".Trim();

    public void EnsureCanAuthenticate()
    {
        if (IsDeleted || !IsActive)
        {
            throw new ForbiddenException("This account is inactive.");
        }

        if (IsSuspended)
        {
            throw new ForbiddenException($"This account has been suspended. Reason: {SuspendedReason ?? "Contact support."}");
        }
    }
}
