namespace LogiTrack.Domain.Enums;

public enum ShipmentStatus
{
    Pending,
    Assigned,
    InTransit,
    Delivered,
    Failed,
    Cancelled,
    PendingReview
}

public enum IncidentType
{
    WrongAddress,
    AbsentRecipient,
    BrokenVehicle,
    DamagedGoods,
    Accident,
    Other
}

public enum NotificationType
{
    Email,
    InApp
}

public enum NotificationEvent
{
    ShipmentCreated,
    ShipmentAssigned,
    ShipmentDelivered,
    IncidentReported,
    DelayDetected,
    ValidationApproved,
    ValidationRejected
}

public enum UserRole
{
    Admin,
    Operator,
    Driver,
    Client
}

public enum Priority
{
    Low,
    Medium,
    High,
    Urgent
}

public enum ValidationResult
{
    Approved,
    Rejected,
    PendingReview
}