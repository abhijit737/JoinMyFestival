namespace CulturalFestivals.Domain.Entities;

public sealed class FestivalCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }

    public ICollection<Festival> Festivals { get; set; } = new List<Festival>();
}
