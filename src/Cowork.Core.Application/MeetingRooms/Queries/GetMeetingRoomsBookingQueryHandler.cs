using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.MeetingRooms.Contracts;
using CoWork.Core.Domain.MeetingRooms.Dtos;
using CoWork.Core.Domain.MeetingRooms.Queries;

namespace CoWork.Core.Application.MeetingRooms.Queries;
public class GetMeetingRoomsBookingQueryHandler : QueryHandler<GetMeetingRoomsBookingQuery, Response<List<RoomBookingDto>>>
{
    private readonly IRoomBookingQueryRepository _roomBookingRepository;

    public GetMeetingRoomsBookingQueryHandler(IRoomBookingQueryRepository roomBookingRepository)
    {
        _roomBookingRepository = roomBookingRepository;
    }

    public override async Task<Response<List<RoomBookingDto>>> Handle(GetMeetingRoomsBookingQuery request, CancellationToken cancellationToken)
    {
        var query = await _roomBookingRepository.GetRoomBookingsAsync(request.RoomId, request.StartDate, request.EndDate, cancellationToken);


        return Response<List<RoomBookingDto>>.Success(query);
    }
}
