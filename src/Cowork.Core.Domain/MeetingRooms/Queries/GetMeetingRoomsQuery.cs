using CoWork.Core.Domain.MeetingRooms.Dtos;
using CoWork.Framework.MediatR.Contracts;

namespace CoWork.Core.Domain.MeetingRooms.Queries;
public record GetMeetingRoomsQuery : IQuery<Response<List<MeetingRoomDto>>>
{
}
