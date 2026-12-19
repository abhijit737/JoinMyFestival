using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CulturalFestivals.Infrastructure.Persistence.Configurations;

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Name).HasMaxLength(50).IsRequired();
        builder.HasIndex(r => r.Name).IsUnique();
        builder.Property(r => r.Description).HasMaxLength(255);

        builder.HasData(
            new Role { Id = (int)UserRole.SuperAdmin, Name = nameof(UserRole.SuperAdmin), Description = "Platform administrator with full system control" },
            new Role { Id = (int)UserRole.Host, Name = nameof(UserRole.Host), Description = "Cultural festival and experience organizer" },
            new Role { Id = (int)UserRole.Visitor, Name = nameof(UserRole.Visitor), Description = "Tourist booking cultural experiences" }
        );
    }
}

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Email).HasMaxLength(256).IsRequired();
        builder.HasIndex(u => u.Email).IsUnique();
        builder.Property(u => u.PasswordHash).HasMaxLength(512).IsRequired();
        builder.Property(u => u.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(u => u.LastName).HasMaxLength(100).IsRequired();
        builder.Property(u => u.PhoneNumber).HasMaxLength(30);
        builder.Property(u => u.ProfileImageUrl).HasMaxLength(1000);
        builder.Property(u => u.PreferredCurrency).HasMaxLength(3).IsRequired().HasDefaultValue("USD");
        builder.Property(u => u.SuspendedReason).HasMaxLength(500);

        builder.HasQueryFilter(u => !u.IsDeleted);

        builder.HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.TokenHash).HasMaxLength(512).IsRequired();
        builder.HasIndex(t => t.TokenHash).IsUnique();
        builder.Property(t => t.ReplacedByTokenHash).HasMaxLength(512);

        builder.HasOne(t => t.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class HostProfileConfiguration : IEntityTypeConfiguration<HostProfile>
{
    public void Configure(EntityTypeBuilder<HostProfile> builder)
    {
        builder.ToTable("HostProfiles");
        builder.HasKey(h => h.Id);
        builder.HasIndex(h => h.UserId).IsUnique();
        builder.Property(h => h.OrganizationName).HasMaxLength(200);
        builder.Property(h => h.Country).HasMaxLength(100).IsRequired();
        builder.Property(h => h.City).HasMaxLength(100).IsRequired();
        builder.Property(h => h.Address).HasMaxLength(500);
        builder.Property(h => h.LanguagesSpoken).HasMaxLength(500);
        builder.Property(h => h.VerificationDocUrl).HasMaxLength(1000);
        builder.Property(h => h.GovernmentIdType).HasMaxLength(50);
        builder.Property(h => h.ApprovalStatus).HasConversion<string>().HasMaxLength(30);
        builder.Property(h => h.RejectionReason).HasMaxLength(500);
        builder.Property(h => h.StripeAccountId).HasMaxLength(100);
        builder.Property(h => h.RazorpayAccountId).HasMaxLength(100);
        builder.Property(h => h.AverageRating).HasPrecision(3, 2);

        builder.HasOne(h => h.User)
            .WithOne(u => u.HostProfile)
            .HasForeignKey<HostProfile>(h => h.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class VisitorProfileConfiguration : IEntityTypeConfiguration<VisitorProfile>
{
    public void Configure(EntityTypeBuilder<VisitorProfile> builder)
    {
        builder.ToTable("VisitorProfiles");
        builder.HasKey(v => v.Id);
        builder.HasIndex(v => v.UserId).IsUnique();
        builder.Property(v => v.Nationality).HasMaxLength(100);
        builder.Property(v => v.PassportCountry).HasMaxLength(100);
        builder.Property(v => v.EmergencyContact).HasMaxLength(200);

        builder.HasOne(v => v.User)
            .WithOne(u => u.VisitorProfile)
            .HasForeignKey<VisitorProfile>(v => v.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
