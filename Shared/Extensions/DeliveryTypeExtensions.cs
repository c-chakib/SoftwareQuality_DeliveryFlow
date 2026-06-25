using DeliveryFlowManager.Domain.Enums;

namespace DeliveryFlowManager.Shared.Extensions;

public static class DeliveryTypeExtensions
{
    public static string ToLabel(this DeliveryType type)
    {
        return type switch
        {
            DeliveryType.Internal => "Livraison interne",
            DeliveryType.Partner => "Livraison partenaire",
            DeliveryType.Return => "Retour client",
            _ => type.ToString()
        };
    }
}
