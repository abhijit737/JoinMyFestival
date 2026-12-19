using CulturalFestivals.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CulturalFestivals.Infrastructure.Persistence.Configurations;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.PaymentProvider).HasConversion<string>().HasMaxLength(30);
        builder.Property(p => p.ProviderOrderId).HasMaxLength(150);
        builder.Property(p => p.ProviderPaymentId).HasMaxLength(150);
        builder.Property(p => p.IdempotencyKey).HasMaxLength(100).IsRequired();
        builder.HasIndex(p => p.IdempotencyKey).IsUnique();
        builder.Property(p => p.Amount).HasPrecision(18, 2);
        builder.Property(p => p.Currency).HasMaxLength(3).IsRequired();
        builder.Property(p => p.PlatformCommissionPercent).HasPrecision(5, 2);
        builder.Property(p => p.PlatformCommissionAmount).HasPrecision(18, 2);
        builder.Property(p => p.HostEarningsAmount).HasPrecision(18, 2);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(30);
        builder.Property(p => p.FailureReason).HasMaxLength(500);

        builder.HasIndex(p => p.ProviderOrderId);
        builder.HasIndex(p => p.ProviderPaymentId);

        builder.HasOne(p => p.Booking)
            .WithMany()
            .HasForeignKey(p => p.BookingId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public sealed class RefundConfiguration : IEntityTypeConfiguration<Refund>
{
    public void Configure(EntityTypeBuilder<Refund> builder)
    {
        builder.ToTable("Refunds");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.ProviderRefundId).HasMaxLength(150);
        builder.Property(r => r.RefundAmount).HasPrecision(18, 2);
        builder.Property(r => r.Currency).HasMaxLength(3).IsRequired();
        builder.Property(r => r.Reason).HasMaxLength(500).IsRequired();
        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(30);

        builder.HasOne(r => r.Payment)
            .WithMany(p => p.Refunds)
            .HasForeignKey(r => r.PaymentId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(r => r.Booking)
            .WithMany()
            .HasForeignKey(r => r.BookingId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public sealed class HostPayoutConfiguration : IEntityTypeConfiguration<HostPayout>
{
    public void Configure(EntityTypeBuilder<HostPayout> builder)
    {
        builder.ToTable("HostPayouts");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.RequestedAmount).HasPrecision(18, 2);
        builder.Property(p => p.Currency).HasMaxLength(3).IsRequired();
        builder.Property(p => p.PaymentProvider).HasConversion<string>().HasMaxLength(30);
        builder.Property(p => p.ProviderTransferId).HasMaxLength(150);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(30);
        builder.Property(p => p.AdminNotes).HasMaxLength(500);

        builder.HasOne(p => p.Host)
            .WithMany()
            .HasForeignKey(p => p.HostId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public sealed class PlatformSettingConfiguration : IEntityTypeConfiguration<PlatformSetting>
{
    public void Configure(EntityTypeBuilder<PlatformSetting> builder)
    {
        builder.ToTable("PlatformSettings");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.DefaultCommissionPercent).HasPrecision(5, 2);
        builder.Property(s => s.MinPayoutAmountUsd).HasPrecision(18, 2);

        builder.HasData(new PlatformSetting
        {
            Id = 1,
            DefaultCommissionPercent = 10.00m,
            BookingHoldMinutes = 15,
            MinPayoutAmountUsd = 50.00m,
            UpdatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}
