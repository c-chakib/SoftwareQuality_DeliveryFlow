using DeliveryFlowManager.Domain.Abstracts;
using DeliveryFlowManager.Domain.Enums;

namespace DeliveryFlowManager.Domain.Entities;

public class InternalDelivery : DeliveryOrderBase
{
    public string InternalCourierName { get; set; } = string.Empty;
    public string VehicleCode { get; set; } = string.Empty;
    public DateTime? DispatchTime { get; set; }

    public InternalDelivery()
    {
        Type = DeliveryType.Internal;
        Status = DeliveryStatus.Created;
        CreatedAt = DateTime.Now;
        Id = Guid.NewGuid();
    }

    public void AssignInternalCourier(string name)
    {
        InternalCourierName = name;
        Assign(name);
    }

    public void Dispatch()
    {
        DispatchTime = DateTime.Now;
        ChangeStatus(DeliveryStatus.InTransit);
    }

    public void MarkDelivered()
    {
        ChangeStatus(DeliveryStatus.Delivered);
    }

    public override string GetSummary()
    {
        return $"Livraison interne: {Reference} - {CustomerName} - {Status}";
    }

    public override string GetWorkflowLabel()
    {
        return "Livraison Interne";
    }

    protected override HashSet<DeliveryStatus> GetValidTransitions()
    {
        return Status switch
        {
            DeliveryStatus.Created => [DeliveryStatus.Assigned, DeliveryStatus.Closed],
            DeliveryStatus.Assigned => [DeliveryStatus.Prepared, DeliveryStatus.Closed],
            DeliveryStatus.Prepared => [DeliveryStatus.InTransit, DeliveryStatus.Closed],
            DeliveryStatus.InTransit => [DeliveryStatus.Delivered, DeliveryStatus.Closed],
            DeliveryStatus.Delivered => [DeliveryStatus.Closed],
            _ => []
        };
    }
}
