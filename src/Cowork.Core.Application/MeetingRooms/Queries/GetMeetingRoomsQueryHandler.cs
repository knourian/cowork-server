using CoWork.Core.Application.Base.Handlers;
using CoWork.Core.Domain.MeetingRooms.Contracts;
using CoWork.Core.Domain.MeetingRooms.Dtos;
using CoWork.Core.Domain.MeetingRooms.Queries;

namespace CoWork.Core.Application.MeetingRooms.Queries;
public class GetMeetingRoomsQueryHandler : QueryHandler<GetMeetingRoomsQuery, Response<List<MeetingRoomDto>>>
{
    private readonly IMeetingRoomQueryRepository _meetingRoomRepository;
    public GetMeetingRoomsQueryHandler(IMeetingRoomQueryRepository meetingRoomRepository)
    {
        _meetingRoomRepository = meetingRoomRepository;
    }
    public override async Task<Response<List<MeetingRoomDto>>> Handle(GetMeetingRoomsQuery request, CancellationToken cancellationToken)
    {
        var meetingRooms = await _meetingRoomRepository.GetRooms(cancellationToken);

        return Response<List<MeetingRoomDto>>.Success(meetingRooms);
    }
}
