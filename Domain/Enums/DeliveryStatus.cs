namespace DeliveryFlowManager.Domain.Enums;

public enum DeliveryStatus
{
    Created,
    Assigned,
    Prepared,
    InTransit,
    Delivered,
    ReturnRequested,
    Returned,
    Inspected,
    RefundApproved,
    Closed
}
