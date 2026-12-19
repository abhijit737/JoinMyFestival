using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.UnitTests;

public sealed class DomainRuleTests
{
    [Fact]
    public void Payment_CalculateSplit_ShouldComputeCommissionAndHostEarningsAccurately()
    {
        // Example from spec: ₹2,000 * 10 visitors = ₹20,000 @ 10% commission
        var (commission, hostEarnings) = Payment.CalculateSplit(20000m, 10m);

        Assert.Equal(2000m, commission);
        Assert.Equal(18000m, hostEarnings);
    }

    [Fact]
    public void Schedule_ReserveSeats_ShouldDecrementSeats_AndPreventOverbooking()
    {
        var schedule = new FestivalSchedule
        {
            MaxCapacity = 10,
            AvailableSeats = 4,
            IsActive = true
        };

        schedule.ReserveSeats(3);
        Assert.Equal(1, schedule.AvailableSeats);

        Assert.Throws<BusinessRuleException>(() => schedule.ReserveSeats(2));
        Assert.Equal(1, schedule.AvailableSeats);
    }

    [Fact]
    public void Booking_CancelByVisitor_ShouldBlockCancellationInsideFreeCancellationWindow()
    {
        var now = new DateTime(2026, 12, 19, 10, 0, 0, DateTimeKind.Utc);
        var scheduleStart = now.AddHours(12); // Less than 48 hours

        var booking = new Booking
        {
            Status = BookingStatus.Confirmed
        };

        Assert.Throws<BusinessRuleException>(() =>
            booking.CancelByVisitor("Change of plans", freeCancellationHours: 48, scheduleStart, now));
    }

    [Fact]
    public void Festival_Lifecycle_ShouldTransitionFromDraftToPublishedAfterApproval()
    {
        var festival = new Festival
        {
            Name = "Diwali Heritage Night",
            Status = FestivalStatus.Draft,
            Schedules = [new FestivalSchedule { MaxCapacity = 20, AvailableSeats = 20 }]
        };

        festival.SubmitForApproval();
        Assert.Equal(FestivalStatus.PendingApproval, festival.Status);

        festival.Approve(Guid.NewGuid());
        Assert.Equal(FestivalStatus.Approved, festival.Status);

        festival.Publish();
        Assert.Equal(FestivalStatus.Published, festival.Status);
    }

    [Fact]
    public void User_EnsureCanAuthenticate_ShouldThrowForbidden_WhenSuspended()
    {
        var user = new User
        {
            Email = "test@example.com",
            IsActive = true,
            IsSuspended = true,
            SuspendedReason = "Policy violation"
        };

        Assert.Throws<ForbiddenException>(() => user.EnsureCanAuthenticate());
    }
}
