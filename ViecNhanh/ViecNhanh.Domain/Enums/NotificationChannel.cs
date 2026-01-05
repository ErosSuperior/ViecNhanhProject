namespace ViecNhanh.Domain.Enums;

[Flags]
public enum NotificationChannel
{
    None = 0,
    IN_APP = 1,
    PUSH = 2,
    EMAIL = 4,
    SMS = 8
}

