namespace CoWork.Core.Domain.Notifications.Entities;
[Flags]
public enum OutboxEventStatus
{
    Pending = 1,
    Failed = 2,
    Done = 4
}
