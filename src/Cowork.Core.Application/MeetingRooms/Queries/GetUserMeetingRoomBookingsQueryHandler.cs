using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.MeetingRooms.Contracts;
using CoWork.Core.Domain.MeetingRooms.Dtos;
using CoWork.Core.Domain.MeetingRooms.Queries;

namespace CoWork.Core.Application.MeetingRooms.Queries;
public class GetUserMeetingRoomBookingsQueryHandler : QueryHandler<GetUserMeetingRoomBookingsQuery, Response<List<UserRoomBookingDto>>>
{
    private readonly IRoomBookingQueryRepository _roomBookingRepository;

    public GetUserMeetingRoomBookingsQueryHandler(IRoomBookingQueryRepository roomBookingRepository)
    {
        _roomBookingRepository = roomBookingRepository;
    }

    public override async Task<Response<List<UserRoomBookingDto>>> Handle(GetUserMeetingRoomBookingsQuery request, CancellationToken cancellationToken)
    {
        var (result, count) = await _roomBookingRepository.GetUserRoomBookingsAsync(request.UserId, request.PageNumber, request.Size, cancellationToken);

        return Response<List<UserRoomBookingDto>>.Success(result, count: count);
    }
}
