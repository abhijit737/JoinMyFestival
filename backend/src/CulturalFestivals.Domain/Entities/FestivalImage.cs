using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Domain.Entities;

public sealed class FestivalImage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FestivalId { get; set; }
    public string MediaUrl { get; set; } = string.Empty;
    public MediaType MediaType { get; set; } = MediaType.Image;
    public bool IsPrimary { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Festival Festival { get; set; } = null!;
}
