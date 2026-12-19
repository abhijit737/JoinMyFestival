using CulturalFestivals.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CulturalFestivals.Infrastructure.Persistence.Configurations;

public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.BookingReference).HasMaxLength(30).IsRequired();
        builder.HasIndex(b => b.BookingReference).IsUnique();
        builder.Property(b => b.UnitPrice).HasPrecision(18, 2);
        builder.Property(b => b.TotalAmount).HasPrecision(18, 2);
        builder.Property(b => b.Currency).HasMaxLength(3).IsRequired();
        builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(30);
        builder.Property(b => b.CancellationReason).HasMaxLength(500);
        builder.Property(b => b.RowVersion).IsRowVersion();

        builder.HasOne(b => b.Visitor)
            .WithMany()
            .HasForeignKey(b => b.VisitorId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(b => b.Festival)
            .WithMany()
            .HasForeignKey(b => b.FestivalId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(b => b.Schedule)
            .WithMany()
            .HasForeignKey(b => b.ScheduleId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}

public sealed class BookingAttendeeConfiguration : IEntityTypeConfiguration<BookingAttendee>
{
    public void Configure(EntityTypeBuilder<BookingAttendee> builder)
    {
        builder.ToTable("BookingAttendees");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.FullName).HasMaxLength(150).IsRequired();
        builder.Property(a => a.Email).HasMaxLength(256);
        builder.Property(a => a.TicketCode).HasMaxLength(50).IsRequired();
        builder.HasIndex(a => a.TicketCode).IsUnique();

        builder.HasOne(a => a.Booking)
            .WithMany(b => b.Attendees)
            .HasForeignKey(a => a.BookingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
