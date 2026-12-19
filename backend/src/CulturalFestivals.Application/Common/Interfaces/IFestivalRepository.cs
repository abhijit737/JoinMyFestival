using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Domain.Entities;
using CulturalFestivals.Domain.Enums;

namespace CulturalFestivals.Application.Common.Interfaces;

public interface IFestivalRepository
{
    Task<Festival?> GetByIdWithDetailsAsync(Guid festivalId, CancellationToken cancellationToken = default);
    Task<PagedResult<Festival>> GetByHostIdAsync(Guid hostId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<PagedResult<Festival>> GetByStatusAsync(FestivalStatus status, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FestivalCategory>> GetActiveCategoriesAsync(CancellationToken cancellationToken = default);
    Task<bool> CategoryExistsAsync(int categoryId, CancellationToken cancellationToken = default);
}
