using CulturalFestivals.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CulturalFestivals.Infrastructure.Persistence.Configurations;

public sealed class FestivalCategoryConfiguration : IEntityTypeConfiguration<FestivalCategory>
{
    public void Configure(EntityTypeBuilder<FestivalCategory> builder)
    {
        builder.ToTable("FestivalCategories");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
        builder.HasIndex(c => c.Name).IsUnique();
        builder.Property(c => c.Slug).HasMaxLength(120).IsRequired();
        builder.HasIndex(c => c.Slug).IsUnique();
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.Property(c => c.IconUrl).HasMaxLength(1000);

        builder.HasData(
            new FestivalCategory { Id = 1, Name = "Traditional Festivals", Slug = "traditional-festivals", DisplayOrder = 1, IsActive = true },
            new FestivalCategory { Id = 2, Name = "Food Festivals", Slug = "food-festivals", DisplayOrder = 2, IsActive = true },
            new FestivalCategory { Id = 3, Name = "Music Festivals", Slug = "music-festivals", DisplayOrder = 3, IsActive = true },
            new FestivalCategory { Id = 4, Name = "Dance Festivals", Slug = "dance-festivals", DisplayOrder = 4, IsActive = true },
            new FestivalCategory { Id = 5, Name = "Religious & Cultural Celebrations", Slug = "religious-cultural-celebrations", DisplayOrder = 5, IsActive = true },
            new FestivalCategory { Id = 6, Name = "Traditional Clothing Experiences", Slug = "traditional-clothing-experiences", DisplayOrder = 6, IsActive = true },
            new FestivalCategory { Id = 7, Name = "Village Experiences", Slug = "village-experiences", DisplayOrder = 7, IsActive = true },
            new FestivalCategory { Id = 8, Name = "Cooking Experiences", Slug = "cooking-experiences", DisplayOrder = 8, IsActive = true },
            new FestivalCategory { Id = 9, Name = "Art & Craft Workshops", Slug = "art-craft-workshops", DisplayOrder = 9, IsActive = true },
            new FestivalCategory { Id = 10, Name = "Historical & Heritage Experiences", Slug = "historical-heritage-experiences", DisplayOrder = 10, IsActive = true }
        );
    }
}

public sealed class FestivalConfiguration : IEntityTypeConfiguration<Festival>
{
    public void Configure(EntityTypeBuilder<Festival> builder)
    {
        builder.ToTable("Festivals");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Name).HasMaxLength(200).IsRequired();
        builder.Property(f => f.Slug).HasMaxLength(250).IsRequired();
        builder.HasIndex(f => f.Slug).IsUnique();
        builder.Property(f => f.Country).HasMaxLength(100).IsRequired();
        builder.Property(f => f.State).HasMaxLength(100);
        builder.Property(f => f.City).HasMaxLength(100).IsRequired();
        builder.Property(f => f.CompleteAddress).HasMaxLength(500).IsRequired();
        builder.Property(f => f.Latitude).HasPrecision(9, 6);
        builder.Property(f => f.Longitude).HasPrecision(9, 6);
        builder.Property(f => f.PricePerPerson).HasPrecision(18, 2);
        builder.Property(f => f.Currency).HasMaxLength(3).IsRequired();
        builder.Property(f => f.AgeRestriction).HasMaxLength(100);
        builder.Property(f => f.LanguagesSupported).HasMaxLength(300).IsRequired();
        builder.Property(f => f.Status).HasConversion<string>().HasMaxLength(30);
        builder.Property(f => f.RejectionReason).HasMaxLength(500);
        builder.Property(f => f.AverageRating).HasPrecision(3, 2);

        builder.HasQueryFilter(f => !f.IsDeleted);
        builder.HasIndex(f => new { f.Country, f.City, f.CategoryId, f.Status });

        builder.HasOne(f => f.Host)
            .WithMany()
            .HasForeignKey(f => f.HostId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.Category)
            .WithMany(c => c.Festivals)
            .HasForeignKey(f => f.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class FestivalImageConfiguration : IEntityTypeConfiguration<FestivalImage>
{
    public void Configure(EntityTypeBuilder<FestivalImage> builder)
    {
        builder.ToTable("FestivalImages");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.MediaUrl).HasMaxLength(1000).IsRequired();
        builder.Property(i => i.MediaType).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(i => i.Festival)
            .WithMany(f => f.Images)
            .HasForeignKey(i => i.FestivalId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class FestivalScheduleConfiguration : IEntityTypeConfiguration<FestivalSchedule>
{
    public void Configure(EntityTypeBuilder<FestivalSchedule> builder)
    {
        builder.ToTable("FestivalSchedules", t =>
        {
            t.HasCheckConstraint("CK_Schedule_Dates", "[EndDate] >= [StartDate]");
            t.HasCheckConstraint("CK_Schedule_Seats", "[AvailableSeats] >= 0 AND [AvailableSeats] <= [MaxCapacity]");
        });
        builder.HasKey(s => s.Id);
        builder.Property(s => s.RowVersion).IsRowVersion();

        builder.HasIndex(s => new { s.FestivalId, s.StartDate, s.AvailableSeats });

        builder.HasOne(s => s.Festival)
            .WithMany(f => f.Schedules)
            .HasForeignKey(s => s.FestivalId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
