namespace CulturalFestivals.Application.Features.Bookings.DTOs;

public sealed record AttendeeInput(string FullName, string? Email, int? Age);

public sealed record CreateBookingRequest(
    Guid ScheduleId,
    int ParticipantCount,
    IReadOnlyList<AttendeeInput> Attendees);

public sealed record CancelBookingRequest(string Reason);

public sealed record CheckInAttendeeRequest(string TicketCode);

public sealed record BookingAttendeeDto(
    Guid Id,
    string FullName,
    string? Email,
    int? Age,
    string TicketCode,
    bool IsCheckedIn,
    DateTime? CheckedInAt);

public sealed record BookingDto(
    Guid Id,
    string BookingReference,
    Guid FestivalId,
    string FestivalName,
    string City,
    string Country,
    Guid ScheduleId,
    DateOnly StartDate,
    DateOnly EndDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int ParticipantCount,
    decimal UnitPrice,
    decimal TotalAmount,
    string Currency,
    string Status,
    string? QrCodeData,
    DateTime? ExpiresAt,
    IReadOnlyList<BookingAttendeeDto> Attendees,
    DateTime CreatedAt);
