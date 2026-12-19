using CulturalFestivals.Domain.Common;

namespace CulturalFestivals.Domain.Entities;

public sealed class VisitorProfile : BaseEntity
{
    public Guid UserId { get; set; }
    public string? Nationality { get; set; }
    public string? PassportCountry { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? EmergencyContact { get; set; }
    public string? InterestsJson { get; set; }

    public User User { get; set; } = null!;
}
