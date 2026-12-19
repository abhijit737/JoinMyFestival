using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Festivals.Commands;
using CulturalFestivals.Application.Features.Festivals.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Enums;
using MediatR;

namespace CulturalFestivals.Application.Features.Festivals.Queries;

public sealed record GetCategoriesQuery : IRequest<IReadOnlyList<CategoryDto>>;

public sealed class GetCategoriesQueryHandler(IFestivalRepository festivalRepository)
    : IRequestHandler<GetCategoriesQuery, IReadOnlyList<CategoryDto>>
{
    public async Task<IReadOnlyList<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await festivalRepository.GetActiveCategoriesAsync(cancellationToken);
        return categories.Select(c => new CategoryDto(c.Id, c.Name, c.Slug, c.Description, c.IconUrl)).ToList();
    }
}

public sealed record GetFestivalByIdQuery(Guid FestivalId) : IRequest<FestivalDetailDto>;

public sealed class GetFestivalByIdQueryHandler(
    IFestivalRepository festivalRepository,
    ICurrentUserService currentUserService)
    : IRequestHandler<GetFestivalByIdQuery, FestivalDetailDto>
{
    public async Task<FestivalDetailDto> Handle(GetFestivalByIdQuery request, CancellationToken cancellationToken)
    {
        var festival = await festivalRepository.GetByIdWithDetailsAsync(request.FestivalId, cancellationToken)
            ?? throw new NotFoundException("Festival", request.FestivalId);

        if (festival.Status != FestivalStatus.Published)
        {
            var isOwner = currentUserService.UserId == festival.Host.UserId;
            var isAdmin = currentUserService.Role == UserRole.SuperAdmin;
            if (!isOwner && !isAdmin)
            {
                throw new NotFoundException("Festival", request.FestivalId);
            }
        }

        return FestivalMapper.ToDetailDto(festival);
    }
}

public sealed record GetMyFestivalsQuery(int PageNumber = 1, int PageSize = 20) : IRequest<PagedResult<FestivalSummaryDto>>;

public sealed class GetMyFestivalsQueryHandler(
    ICurrentUserService currentUserService,
    IHostRepository hostRepository,
    IFestivalRepository festivalRepository)
    : IRequestHandler<GetMyFestivalsQuery, PagedResult<FestivalSummaryDto>>
{
    public async Task<PagedResult<FestivalSummaryDto>> Handle(GetMyFestivalsQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();
        var host = await hostRepository.GetByUserIdWithUserAsync(userId, cancellationToken)
            ?? throw new NotFoundException("HostProfile", userId);

        var paged = await festivalRepository.GetByHostIdAsync(host.Id, Math.Max(1, request.PageNumber), Math.Clamp(request.PageSize, 1, 100), cancellationToken);
        return new PagedResult<FestivalSummaryDto>(
            paged.Items.Select(FestivalMapper.ToSummaryDto).ToList(),
            paged.PageNumber,
            paged.PageSize,
            paged.TotalCount);
    }
}

public sealed record GetPendingFestivalsQuery(int PageNumber = 1, int PageSize = 20) : IRequest<PagedResult<FestivalSummaryDto>>;

public sealed class GetPendingFestivalsQueryHandler(IFestivalRepository festivalRepository)
    : IRequestHandler<GetPendingFestivalsQuery, PagedResult<FestivalSummaryDto>>
{
    public async Task<PagedResult<FestivalSummaryDto>> Handle(GetPendingFestivalsQuery request, CancellationToken cancellationToken)
    {
        var paged = await festivalRepository.GetByStatusAsync(
            FestivalStatus.PendingApproval,
            Math.Max(1, request.PageNumber),
            Math.Clamp(request.PageSize, 1, 100),
            cancellationToken);

        return new PagedResult<FestivalSummaryDto>(
            paged.Items.Select(FestivalMapper.ToSummaryDto).ToList(),
            paged.PageNumber,
            paged.PageSize,
            paged.TotalCount);
    }
}
