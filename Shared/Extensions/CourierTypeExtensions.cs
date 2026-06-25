using DeliveryFlowManager.Domain.Enums;

namespace DeliveryFlowManager.Shared.Extensions;

public static class CourierTypeExtensions
{
    public static string ToLabel(this CourierType type)
    {
        return type switch
        {
            CourierType.Internal => "Interne",
            CourierType.Partner => "Partenaire",
            _ => type.ToString()
        };
    }
}
