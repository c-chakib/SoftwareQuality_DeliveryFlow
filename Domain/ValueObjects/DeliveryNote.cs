namespace DeliveryFlowManager.Domain.ValueObjects;

public class DeliveryNote
{
    public Guid Id { get; set; }
    public Guid DeliveryOrderId { get; set; }
    public DateTime AddedAt { get; set; }
    public string Author { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}
