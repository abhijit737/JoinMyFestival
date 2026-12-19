using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Hosts.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Enums;
using MediatR;

namespace CulturalFestivals.Application.Features.Hosts.Queries;

public sealed record GetMyHostProfileQuery : IRequest<HostProfileDto>;

public sealed class GetMyHostProfileQueryHandler(
    ICurrentUserService currentUserService,
    IHostRepository hostRepository)
    : IRequestHandler<GetMyHostProfileQuery, HostProfileDto>
{
    public async Task<HostProfileDto> Handle(GetMyHostProfileQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new ForbiddenException("User is not authenticated.");

        var host = await hostRepository.GetByUserIdWithUserAsync(userId, cancellationToken)
            ?? throw new NotFoundException("HostProfile", userId);

        return new HostProfileDto(
            host.Id,
            host.UserId,
            host.User.FullName,
            host.User.Email,
            host.User.ProfileImageUrl,
            host.OrganizationName,
            host.Bio,
            host.Country,
            host.City,
            host.Address,
            host.LanguagesSpoken,
            host.GovernmentIdType,
            !string.IsNullOrWhiteSpace(host.VerificationDocUrl),
            host.ApprovalStatus.ToString(),
            host.RejectionReason,
            host.AverageRating,
            host.TotalReviews,
            host.CreatedAt);
    }
}

public sealed record GetPendingHostsQuery(int PageNumber = 1, int PageSize = 20)
    : IRequest<PagedResult<HostSummaryDto>>;

public sealed class GetPendingHostsQueryHandler(IHostRepository hostRepository)
    : IRequestHandler<GetPendingHostsQuery, PagedResult<HostSummaryDto>>
{
    public async Task<PagedResult<HostSummaryDto>> Handle(GetPendingHostsQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.PageNumber);
        var size = Math.Clamp(request.PageSize, 1, 100);

        var result = await hostRepository.GetByApprovalStatusAsync(ApprovalStatus.Pending, page, size, cancellationToken);

        var dtos = result.Items.Select(h => new HostSummaryDto(
            h.Id,
            h.User.FullName,
            h.User.Email,
            h.OrganizationName,
            h.Country,
            h.City,
            h.GovernmentIdType,
            !string.IsNullOrWhiteSpace(h.VerificationDocUrl),
            h.ApprovalStatus,
            h.CreatedAt)).ToList();

        return new PagedResult<HostSummaryDto>(dtos, result.PageNumber, result.PageSize, result.TotalCount);
    }
}

public sealed record GetHostVerificationDocumentUrlQuery(Guid HostId)
    : IRequest<VerificationDocumentUrlResponse>;

public sealed class GetHostVerificationDocumentUrlQueryHandler(
    ICurrentUserService currentUserService,
    IHostRepository hostRepository,
    IStorageService storageService,
    IDateTimeProvider dateTimeProvider)
    : IRequestHandler<GetHostVerificationDocumentUrlQuery, VerificationDocumentUrlResponse>
{
    public async Task<VerificationDocumentUrlResponse> Handle(
        GetHostVerificationDocumentUrlQuery request,
        CancellationToken cancellationToken)
    {
        var host = await hostRepository.GetByIdWithUserAsync(request.HostId, cancellationToken)
            ?? throw new NotFoundException("HostProfile", request.HostId);

        var isOwner = currentUserService.UserId == host.UserId;
        var isAdmin = currentUserService.Role == UserRole.SuperAdmin;

        if (!isOwner && !isAdmin)
        {
            throw new ForbiddenException("You are not authorized to access this verification document.");
        }

        if (string.IsNullOrWhiteSpace(host.VerificationDocUrl))
        {
            throw new NotFoundException("VerificationDocument", request.HostId);
        }

        var expiry = TimeSpan.FromMinutes(10);
        var url = await storageService.GetPrivateDocumentSasUrlAsync(host.VerificationDocUrl, expiry);
        return new VerificationDocumentUrlResponse(url, dateTimeProvider.UtcNow.Add(expiry));
    }
}
