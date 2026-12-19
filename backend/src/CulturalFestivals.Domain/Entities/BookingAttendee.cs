using CulturalFestivals.Domain.Common;

namespace CulturalFestivals.Domain.Entities;

public sealed class BookingAttendee
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BookingId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public int? Age { get; set; }
    public string TicketCode { get; set; } = string.Empty;
    public bool IsCheckedIn { get; set; }
    public DateTime? CheckedInAt { get; set; }

    public Booking Booking { get; set; } = null!;

    public void CheckIn(DateTime utcNow)
    {
        if (IsCheckedIn)
        {
            throw new ConflictException($"Attendee '{FullName}' (Ticket {TicketCode}) is already checked in.");
        }

        IsCheckedIn = true;
        CheckedInAt = utcNow;
    }
}
