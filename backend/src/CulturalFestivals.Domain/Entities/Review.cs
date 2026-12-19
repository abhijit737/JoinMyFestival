using CulturalFestivals.Domain.Common;

namespace CulturalFestivals.Domain.Entities;

public sealed class Review
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BookingId { get; set; }
    public Guid FestivalId { get; set; }
    public Guid VisitorId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public string? HostResponse { get; set; }
    public DateTime? HostRespondedAt { get; set; }
    public bool IsVisible { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Booking Booking { get; set; } = null!;
    public Festival Festival { get; set; } = null!;
    public VisitorProfile Visitor { get; set; } = null!;

    public void AddHostResponse(string response, DateTime utcNow)
    {
        if (string.IsNullOrWhiteSpace(response))
        {
            throw new BusinessRuleException("Host response cannot be empty.");
        }

        HostResponse = response.Trim();
        HostRespondedAt = utcNow;
    }
}
