namespace CoWork.Framework.Notifications.Models;
public enum NotificationStatus
{
    Unread = 1,     // Default for new in-app notifications
    Read = 2,       // When the user has seen the notification
    Archived = 3,   // When notifications are stored but not active
    Failed = 4,     // For failed notifications (useful for retry logic)
    Pending = 5     // When notification is queued or awaiting processing
}
