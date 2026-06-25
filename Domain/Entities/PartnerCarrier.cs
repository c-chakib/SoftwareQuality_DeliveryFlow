namespace DeliveryFlowManager.Domain.Entities;

public class PartnerCarrier
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string ApiCode { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public string GetDisplayLabel()
    {
        return Name;
    }
}
