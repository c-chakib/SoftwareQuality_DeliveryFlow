using System.Drawing;
using DeliveryFlowManager.Domain.Enums;

namespace DeliveryFlowManager.Shared.Extensions;

public static class DeliveryStatusExtensions
{
    public static string ToFriendlyName(this DeliveryStatus status)
    {
        return status switch
        {
            DeliveryStatus.Created => "Créé",
            DeliveryStatus.Assigned => "Affecté",
            DeliveryStatus.Prepared => "Préparé",
            DeliveryStatus.InTransit => "En transit",
            DeliveryStatus.Delivered => "Livré",
            DeliveryStatus.ReturnRequested => "Retour demandé",
            DeliveryStatus.Returned => "Retourné",
            DeliveryStatus.Inspected => "Inspecté",
            DeliveryStatus.RefundApproved => "Remboursement approuvé",
            DeliveryStatus.Closed => "Fermé",
            _ => status.ToString()
        };
    }

    public static Color ToBadgeColor(this DeliveryStatus status)
    {
        return status switch
        {
            DeliveryStatus.Created => Color.LightGray,
            DeliveryStatus.Assigned => Color.LightBlue,
            DeliveryStatus.Prepared => Color.LightYellow,
            DeliveryStatus.InTransit => Color.Orange,
            DeliveryStatus.Delivered => Color.Green,
            DeliveryStatus.ReturnRequested => Color.Pink,
            DeliveryStatus.Returned => Color.Red,
            DeliveryStatus.Inspected => Color.Purple,
            DeliveryStatus.RefundApproved => Color.LightGreen,
            DeliveryStatus.Closed => Color.Gray,
            _ => Color.White
        };
    }
}
