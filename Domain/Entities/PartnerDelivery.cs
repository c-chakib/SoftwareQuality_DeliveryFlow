using DeliveryFlowManager.Domain.Abstracts;
using DeliveryFlowManager.Domain.Enums;

namespace DeliveryFlowManager.Domain.Entities;

public class PartnerDelivery : DeliveryOrderBase
{
    public string PartnerName { get; set; } = string.Empty;
    public string TrackingNumber { get; set; } = string.Empty;
    public DateTime? HandoverDate { get; set; }

    public PartnerDelivery()
    {
        Type = DeliveryType.Partner;
        Status = DeliveryStatus.Created;
        CreatedAt = DateTime.Now;
        Id = Guid.NewGuid();
    }

    public void SetPartner(string partnerName)
    {
        PartnerName = partnerName;
        Assign(partnerName);
    }

    public void SetTrackingNumber(string trackingNumber)
    {
        TrackingNumber = trackingNumber;
    }

    public void HandoverToPartner()
    {
        HandoverDate = DateTime.Now;
        ChangeStatus(DeliveryStatus.InTransit);
    }

    public void SyncPartnerStatus(string partnerStatus)
    {
        if (partnerStatus == "DELIVERED")
        {
            ChangeStatus(DeliveryStatus.Delivered);
        }
    }

    public override string GetSummary()
    {
        return $"Livraison partenaire: {Reference} - {PartnerName} - {TrackingNumber} - {Status}";
    }

    public override string GetWorkflowLabel()
    {
        return "Livraison Partenaire";
    }

    protected override HashSet<DeliveryStatus> GetValidTransitions()
    {
        return Status switch
        {
            DeliveryStatus.Created => [DeliveryStatus.Assigned, DeliveryStatus.Closed],
            DeliveryStatus.Assigned => [DeliveryStatus.InTransit, DeliveryStatus.Closed],
            DeliveryStatus.InTransit => [DeliveryStatus.Delivered, DeliveryStatus.Closed],
            DeliveryStatus.Delivered => [DeliveryStatus.Closed],
            _ => []
        };
    }
}
