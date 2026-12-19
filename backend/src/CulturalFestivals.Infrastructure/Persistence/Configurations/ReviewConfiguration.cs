using CulturalFestivals.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CulturalFestivals.Infrastructure.Persistence.Configurations;

public sealed class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews", t =>
            t.HasCheckConstraint("CK_Review_Rating", "[Rating] >= 1 AND [Rating] <= 5"));
        builder.HasKey(r => r.Id);
        builder.HasIndex(r => r.BookingId).IsUnique();
        builder.Property(r => r.Comment).HasMaxLength(2000);
        builder.Property(r => r.HostResponse).HasMaxLength(2000);

        builder.HasOne(r => r.Booking)
            .WithMany()
            .HasForeignKey(r => r.BookingId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(r => r.Festival)
            .WithMany()
            .HasForeignKey(r => r.FestivalId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(r => r.Visitor)
            .WithMany()
            .HasForeignKey(r => r.VisitorId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
