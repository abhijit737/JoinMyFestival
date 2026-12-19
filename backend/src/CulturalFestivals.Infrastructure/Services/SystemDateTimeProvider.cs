using CulturalFestivals.Application.Common.Interfaces;

namespace CulturalFestivals.Infrastructure.Services;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
