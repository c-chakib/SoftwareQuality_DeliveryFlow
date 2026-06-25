using DeliveryFlowManager.Domain.Abstracts;
using DeliveryFlowManager.Domain.Enums;

namespace DeliveryFlowManager.Domain.Entities;

public class CustomerReturn : DeliveryOrderBase
{
    public string OriginalOrderReference { get; set; } = string.Empty;
    public ReturnReason ReturnReason { get; set; }
    public bool IsRefundRequested { get; set; }
    public DateTime? PickupDate { get; set; }

    public CustomerReturn()
    {
        Type = DeliveryType.Return;
        Status = DeliveryStatus.Created;
        CreatedAt = DateTime.Now;
        Id = Guid.NewGuid();
    }

    public void RequestReturn()
    {
        ChangeStatus(DeliveryStatus.ReturnRequested);
    }

    public void ApproveReturn()
    {
        ChangeStatus(DeliveryStatus.Returned);
    }

    public void SchedulePickup(DateTime date)
    {
        PickupDate = date;
    }

    public void ReceiveReturnedItem()
    {
        ChangeStatus(DeliveryStatus.Inspected);
    }

    public void InspectItem()
    {
        // Logic d'inspection
    }

    public void ApproveRefund()
    {
        IsRefundRequested = true;
        ChangeStatus(DeliveryStatus.RefundApproved);
    }

    public void RejectReturn(string reason)
    {
        ChangeStatus(DeliveryStatus.Closed, "Système", reason);
    }

    public override string GetSummary()
    {
        return $"Retour client: {OriginalOrderReference} - {ReturnReason} - {Status}";
    }

    public override string GetWorkflowLabel()
    {
        return "Retour Client";
    }

    protected override HashSet<DeliveryStatus> GetValidTransitions()
    {
        return Status switch
        {
            DeliveryStatus.Created => [DeliveryStatus.ReturnRequested, DeliveryStatus.Closed],
            DeliveryStatus.ReturnRequested => [DeliveryStatus.Returned, DeliveryStatus.Closed],
            DeliveryStatus.Returned => [DeliveryStatus.Inspected, DeliveryStatus.Closed],
            DeliveryStatus.Inspected => [DeliveryStatus.RefundApproved, DeliveryStatus.Closed],
            DeliveryStatus.RefundApproved => [DeliveryStatus.Closed],
            _ => []
        };
    }
}
