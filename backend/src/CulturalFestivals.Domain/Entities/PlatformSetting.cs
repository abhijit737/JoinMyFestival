using CulturalFestivals.Domain.Common;

namespace CulturalFestivals.Domain.Entities;

public sealed class PlatformSetting
{
    public int Id { get; set; }
    public decimal DefaultCommissionPercent { get; set; } = 10.00m;
    public int BookingHoldMinutes { get; set; } = 15;
    public decimal MinPayoutAmountUsd { get; set; } = 50.00m;
    public Guid? UpdatedByAdminId { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public void UpdateCommission(decimal commissionPercent, Guid adminId, DateTime utcNow)
    {
        if (commissionPercent < 0 || commissionPercent > 100)
        {
            throw new BusinessRuleException("Commission percentage must be between 0 and 100.");
        }

        DefaultCommissionPercent = commissionPercent;
        UpdatedByAdminId = adminId;
        UpdatedAt = utcNow;
    }
}
