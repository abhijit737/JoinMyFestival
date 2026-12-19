using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Domain.Entities;

public sealed class Booking : BaseEntity
{
    public string BookingReference { get; set; } = string.Empty;
    public Guid VisitorId { get; set; }
    public Guid FestivalId { get; set; }
    public Guid ScheduleId { get; set; }
    public int ParticipantCount { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "USD";
    public BookingStatus Status { get; set; } = BookingStatus.PendingPayment;
    public string? QrCodeData { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime? CancelledAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public byte[] RowVersion { get; set; } = [];

    public VisitorProfile Visitor { get; set; } = null!;
    public Festival Festival { get; set; } = null!;
    public FestivalSchedule Schedule { get; set; } = null!;
    public ICollection<BookingAttendee> Attendees { get; set; } = new List<BookingAttendee>();

    public void Confirm(string qrCodeBase64)
    {
        if (Status != BookingStatus.PendingPayment)
        {
            throw new BusinessRuleException($"Cannot confirm booking in '{Status}' status.");
        }

        Status = BookingStatus.Confirmed;
        QrCodeData = qrCodeBase64;
        ExpiresAt = null;
    }

    public void CancelByVisitor(string reason, int freeCancellationHours, DateTime scheduleStartUtc, DateTime utcNow)
    {
        if (Status is not (BookingStatus.PendingPayment or BookingStatus.Confirmed))
        {
            throw new BusinessRuleException($"Cannot cancel booking in '{Status}' status.");
        }

        if (Status == BookingStatus.Confirmed && scheduleStartUtc.Subtract(utcNow).TotalHours < freeCancellationHours)
        {
            throw new BusinessRuleException(
                $"Free cancellation is only allowed at least {freeCancellationHours} hours before the festival starts.");
        }

        Status = BookingStatus.CancelledByVisitor;
        CancellationReason = reason.Trim();
        CancelledAt = utcNow;
    }

    public void CancelByHost(string reason, DateTime utcNow)
    {
        if (Status is not (BookingStatus.PendingPayment or BookingStatus.Confirmed))
        {
            throw new BusinessRuleException($"Cannot cancel booking in '{Status}' status.");
        }

        Status = BookingStatus.CancelledByHost;
        CancellationReason = reason.Trim();
        CancelledAt = utcNow;
    }
}
