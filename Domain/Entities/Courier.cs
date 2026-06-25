using DeliveryFlowManager.Domain.Enums;

namespace DeliveryFlowManager.Domain.Entities;

public class Courier
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public CourierType Type { get; set; }
    public bool IsAvailable { get; set; }

    public void Assign()
    {
        IsAvailable = false;
    }

    public void Release()
    {
        IsAvailable = true;
    }

    public void MarkUnavailable()
    {
        IsAvailable = false;
    }

    public void MarkAvailable()
    {
        IsAvailable = true;
    }
}
