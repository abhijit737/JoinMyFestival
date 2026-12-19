using CulturalFestivals.Domain.Common;

namespace CulturalFestivals.Domain.Entities;

public sealed class FestivalSchedule
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FestivalId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int MaxCapacity { get; set; }
    public int AvailableSeats { get; set; }
    public bool IsActive { get; set; } = true;
    public byte[] RowVersion { get; set; } = [];

    public Festival Festival { get; set; } = null!;

    public void ReserveSeats(int count)
    {
        if (count <= 0)
        {
            throw new BusinessRuleException("Participant count must be at least 1.");
        }

        if (!IsActive)
        {
            throw new BusinessRuleException("This schedule is no longer active.");
        }

        if (AvailableSeats < count)
        {
            throw new BusinessRuleException($"Only {AvailableSeats} seat(s) remaining for this schedule.");
        }

        AvailableSeats -= count;
    }

    public void ReleaseSeats(int count)
    {
        if (count <= 0)
        {
            return;
        }

        AvailableSeats = Math.Min(MaxCapacity, AvailableSeats + count);
    }
}
