namespace CulturalFestivals.Domain.Enums;

public enum UserRole
{
    SuperAdmin = 1,
    Host = 2,
    Visitor = 3
}

public enum ApprovalStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

public enum FestivalStatus
{
    Draft = 0,
    PendingApproval = 1,
    Approved = 2,
    Rejected = 3,
    Published = 4,
    Completed = 5,
    Cancelled = 6
}

public enum MediaType
{
    Image = 0,
    Video = 1
}

public enum BookingStatus
{
    PendingPayment = 0,
    Confirmed = 1,
    CancelledByVisitor = 2,
    CancelledByHost = 3,
    Completed = 4,
    Expired = 5
}

public enum PaymentProvider
{
    Stripe = 1,
    Razorpay = 2
}

public enum PaymentStatus
{
    Pending = 0,
    Succeeded = 1,
    Failed = 2,
    PartiallyRefunded = 3,
    Refunded = 4
}

public enum RefundStatus
{
    Pending = 0,
    Succeeded = 1,
    Failed = 2
}

public enum PayoutStatus
{
    Pending = 0,
    Processing = 1,
    Paid = 2,
    Rejected = 3
}

public enum DisputeStatus
{
    Open = 0,
    UnderReview = 1,
    Resolved = 2,
    Closed = 3
}

public enum NotificationType
{
    Booking = 0,
    Payment = 1,
    Approval = 2,
    System = 3
}
