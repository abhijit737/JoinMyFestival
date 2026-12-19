using System.Reflection;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CulturalFestivals.Infrastructure.Persistence;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<HostProfile> HostProfiles => Set<HostProfile>();
    public DbSet<VisitorProfile> VisitorProfiles => Set<VisitorProfile>();
    public DbSet<FestivalCategory> FestivalCategories => Set<FestivalCategory>();
    public DbSet<Festival> Festivals => Set<Festival>();
    public DbSet<FestivalImage> FestivalImages => Set<FestivalImage>();
    public DbSet<FestivalSchedule> FestivalSchedules => Set<FestivalSchedule>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingAttendee> BookingAttendees => Set<BookingAttendee>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Refund> Refunds => Set<Refund>();
    public DbSet<HostPayout> HostPayouts => Set<HostPayout>();
    public DbSet<PlatformSetting> PlatformSettings => Set<PlatformSetting>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Dispute> Disputes => Set<Dispute>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
