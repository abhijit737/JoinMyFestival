using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Discovery.DTOs;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CulturalFestivals.Infrastructure.Persistence.Repositories;

public sealed class DiscoveryRepository(ApplicationDbContext context) : IDiscoveryRepository
{
    public async Task<PagedResult<Festival>> SearchPublishedFestivalsAsync(
        FestivalSearchFilter filter,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var query = context.Festivals
            .AsNoTracking()
            .Include(f => f.Category)
            .Include(f => f.Images)
            .Include(f => f.Schedules)
            .Where(f => f.Status == FestivalStatus.Published);

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.Trim().ToLower();
            query = query.Where(f =>
                f.Name.ToLower().Contains(term) ||
                f.Description.ToLower().Contains(term) ||
                f.City.ToLower().Contains(term) ||
                f.Country.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(filter.Country))
        {
            var country = filter.Country.Trim().ToLower();
            query = query.Where(f => f.Country.ToLower() == country);
        }

        if (!string.IsNullOrWhiteSpace(filter.City))
        {
            var city = filter.City.Trim().ToLower();
            query = query.Where(f => f.City.ToLower() == city);
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(f => f.CategoryId == filter.CategoryId.Value);
        }

        if (filter.MinPrice.HasValue)
        {
            query = query.Where(f => f.PricePerPerson >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(f => f.PricePerPerson <= filter.MaxPrice.Value);
        }

        if (filter.MinRating.HasValue)
        {
            query = query.Where(f => f.AverageRating >= filter.MinRating.Value);
        }

        if (filter.FromDate.HasValue || filter.ToDate.HasValue)
        {
            var from = filter.FromDate ?? today;
            var to = filter.ToDate ?? DateOnly.MaxValue;
            query = query.Where(f => f.Schedules.Any(s =>
                s.IsActive &&
                s.AvailableSeats > 0 &&
                s.EndDate >= from &&
                s.StartDate <= to));
        }

        query = filter.SortBy?.ToLowerInvariant() switch
        {
            "price_asc" => query.OrderBy(f => f.PricePerPerson),
            "price_desc" => query.OrderByDescending(f => f.PricePerPerson),
            "rating" => query.OrderByDescending(f => f.AverageRating).ThenByDescending(f => f.TotalReviews),
            _ => query.OrderBy(f => f.Schedules
                .Where(s => s.IsActive && s.EndDate >= today)
                .Min(s => (DateOnly?)s.StartDate) ?? DateOnly.MaxValue)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Festival>(items, filter.PageNumber, filter.PageSize, totalCount);
    }

    public async Task<IReadOnlyList<PopularDestinationDto>> GetPopularDestinationsAsync(
        int count,
        CancellationToken cancellationToken = default)
    {
        return await context.Festivals
            .AsNoTracking()
            .Where(f => f.Status == FestivalStatus.Published)
            .GroupBy(f => new { f.Country, f.City })
            .Select(g => new PopularDestinationDto(
                g.Key.Country,
                g.Key.City,
                g.Count(),
                g.SelectMany(f => f.Images)
                    .Where(i => i.IsPrimary)
                    .Select(i => i.MediaUrl)
                    .FirstOrDefault()))
            .OrderByDescending(d => d.FestivalCount)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Festival>> GetFeaturedFestivalsAsync(
        int count,
        CancellationToken cancellationToken = default)
        => await context.Festivals
            .AsNoTracking()
            .Include(f => f.Category)
            .Include(f => f.Images)
            .Include(f => f.Schedules)
            .Where(f => f.Status == FestivalStatus.Published)
            .OrderByDescending(f => f.AverageRating)
            .ThenByDescending(f => f.TotalReviews)
            .Take(count)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Festival>> GetUpcomingFestivalsAsync(
        int count,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return await context.Festivals
            .AsNoTracking()
            .Include(f => f.Category)
            .Include(f => f.Images)
            .Include(f => f.Schedules)
            .Where(f => f.Status == FestivalStatus.Published &&
                        f.Schedules.Any(s => s.IsActive && s.AvailableSeats > 0 && s.EndDate >= today))
            .OrderBy(f => f.Schedules
                .Where(s => s.IsActive && s.EndDate >= today)
                .Min(s => s.StartDate))
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TopHostDto>> GetTopRatedHostsAsync(
        int count,
        CancellationToken cancellationToken = default)
        => await context.HostProfiles
            .AsNoTracking()
            .Include(h => h.User)
            .Where(h => h.ApprovalStatus == ApprovalStatus.Approved && h.User.IsActive && !h.User.IsSuspended)
            .OrderByDescending(h => h.AverageRating)
            .ThenByDescending(h => h.TotalReviews)
            .Take(count)
            .Select(h => new TopHostDto(
                h.Id,
                h.User.FirstName + " " + h.User.LastName,
                h.OrganizationName,
                h.Country,
                h.City,
                h.User.ProfileImageUrl,
                h.AverageRating,
                h.TotalReviews))
            .ToListAsync(cancellationToken);
}
