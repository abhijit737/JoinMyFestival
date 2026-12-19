using CulturalFestivals.Application.Common.Interfaces;
using CulturalFestivals.Application.Common.Models;
using CulturalFestivals.Application.Features.Bookings.Commands;
using CulturalFestivals.Application.Features.Bookings.DTOs;
using CulturalFestivals.Domain.Common;
using CulturalFestivals.Domain.Enums;
using MediatR;

namespace CulturalFestivals.Application.Features.Bookings.Queries;

public sealed record GetMyBookingsQuery(int PageNumber = 1, int PageSize = 20) : IRequest<PagedResult<BookingDto>>;

public sealed class GetMyBookingsQueryHandler(
    ICurrentUserService currentUserService,
    IBookingRepository bookingRepository)
    : IRequestHandler<GetMyBookingsQuery, PagedResult<BookingDto>>
{
    public async Task<PagedResult<BookingDto>> Handle(GetMyBookingsQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();
        var visitor = await bookingRepository.GetVisitorProfileByUserIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException("VisitorProfile", userId);

        var paged = await bookingRepository.GetByVisitorIdAsync(
            visitor.Id, Math.Max(1, request.PageNumber), Math.Clamp(request.PageSize, 1, 100), cancellationToken);

        return new PagedResult<BookingDto>(
            paged.Items.Select(BookingMapper.ToDto).ToList(),
            paged.PageNumber,
            paged.PageSize,
            paged.TotalCount);
    }
}

public sealed record GetBookingByIdQuery(Guid BookingId) : IRequest<BookingDto>;

public sealed class GetBookingByIdQueryHandler(
    ICurrentUserService currentUserService,
    IBookingRepository bookingRepository)
    : IRequestHandler<GetBookingByIdQuery, BookingDto>
{
    public async Task<BookingDto> Handle(GetBookingByIdQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();
        var booking = await bookingRepository.GetByIdWithDetailsAsync(request.BookingId, cancellationToken)
            ?? throw new NotFoundException("Booking", request.BookingId);

        var isAllowed = booking.Visitor.UserId == userId
                        || booking.Festival.Host.UserId == userId
                        || currentUserService.Role == UserRole.SuperAdmin;

        if (!isAllowed)
        {
            throw new ForbiddenException("You do not have access to this booking.");
        }

        return BookingMapper.ToDto(booking);
    }
}

public sealed record GetFestivalBookingsForHostQuery(Guid FestivalId, int PageNumber = 1, int PageSize = 20)
    : IRequest<PagedResult<BookingDto>>;

public sealed class GetFestivalBookingsForHostQueryHandler(
    ICurrentUserService currentUserService,
    IFestivalRepository festivalRepository,
    IBookingRepository bookingRepository)
    : IRequestHandler<GetFestivalBookingsForHostQuery, PagedResult<BookingDto>>
{
    public async Task<PagedResult<BookingDto>> Handle(
        GetFestivalBookingsForHostQuery request,
        CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId ?? throw new ForbiddenException();
        var festival = await festivalRepository.GetByIdWithDetailsAsync(request.FestivalId, cancellationToken)
            ?? throw new NotFoundException("Festival", request.FestivalId);

        if (festival.Host.UserId != userId && currentUserService.Role != UserRole.SuperAdmin)
        {
            throw new ForbiddenException("You can only view bookings for your own festivals.");
        }

        var paged = await bookingRepository.GetByFestivalIdAsync(
            request.FestivalId, Math.Max(1, request.PageNumber), Math.Clamp(request.PageSize, 1, 100), cancellationToken);

        return new PagedResult<BookingDto>(
            paged.Items.Select(BookingMapper.ToDto).ToList(),
            paged.PageNumber,
            paged.PageSize,
            paged.TotalCount);
    }
}
