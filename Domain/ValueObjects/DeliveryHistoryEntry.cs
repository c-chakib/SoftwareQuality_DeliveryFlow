namespace DeliveryFlowManager.Domain.ValueObjects;

public class DeliveryHistoryEntry
{
    public Guid Id { get; set; }
    public Guid DeliveryOrderId { get; set; }
    public DateTime ActionDate { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Actor { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;

    public string ToDisplayText()
    {
        return $"{ActionDate:dd/MM/yyyy HH:mm} - {Actor}: {Action} - {Details}";
    }
}
