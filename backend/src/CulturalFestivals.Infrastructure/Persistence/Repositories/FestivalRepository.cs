using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CulturalFestivals.Infrastructure.Persistence.Repositories;

public sealed class FestivalRepository(ApplicationDbContext context) : IFestivalRepository
{
    public async Task<Festival?> GetByIdWithDetailsAsync(Guid festivalId, CancellationToken cancellationToken = default)
        => await context.Festivals
            .Include(f => f.Host).ThenInclude(h => h.User)
            .Include(f => f.Category)
            .Include(f => f.Images)
            .Include(f => f.Schedules)
            .FirstOrDefaultAsync(f => f.Id == festivalId, cancellationToken);

    public async Task<PagedResult<Festival>> GetByHostIdAsync(
        Guid hostId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.Festivals
            .AsNoTracking()
            .Include(f => f.Category)
            .Include(f => f.Images)
            .Include(f => f.Schedules)
            .Where(f => f.HostId == hostId)
            .OrderByDescending(f => f.CreatedAt);

        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<Festival>(items, pageNumber, pageSize, total);
    }

    public async Task<PagedResult<Festival>> GetByStatusAsync(
        FestivalStatus status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.Festivals
            .AsNoTracking()
            .Include(f => f.Category)
            .Include(f => f.Images)
            .Include(f => f.Schedules)
            .Where(f => f.Status == status)
            .OrderBy(f => f.CreatedAt);

        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<Festival>(items, pageNumber, pageSize, total);
    }

    public async Task<IReadOnlyList<FestivalCategory>> GetActiveCategoriesAsync(CancellationToken cancellationToken = default)
        => await context.FestivalCategories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync(cancellationToken);

    public async Task<bool> CategoryExistsAsync(int categoryId, CancellationToken cancellationToken = default)
        => await context.FestivalCategories.AnyAsync(c => c.Id == categoryId && c.IsActive, cancellationToken);
}
