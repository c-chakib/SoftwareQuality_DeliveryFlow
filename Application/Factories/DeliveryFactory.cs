using DeliveryFlowManager.Domain.Abstracts;
using DeliveryFlowManager.Domain.Entities;
using DeliveryFlowManager.Domain.Enums;

namespace DeliveryFlowManager.Application.Factories;

public static class DeliveryFactory
{
    public static DeliveryOrderBase CreateDelivery(DeliveryType type)
    {
        var reference = GenerateReference(type);
        return type switch
        {
            DeliveryType.Internal => new InternalDelivery { Reference = reference },
            DeliveryType.Partner => new PartnerDelivery { Reference = reference },
            DeliveryType.Return => new CustomerReturn { Reference = reference },
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
    }

    private static string GenerateReference(DeliveryType type)
    {
        var prefix = type switch
        {
            DeliveryType.Internal => "IN",
            DeliveryType.Partner => "PA",
            DeliveryType.Return => "RE",
            _ => "XX"
        };
        var number = new Random().Next(1000, 9999);
        return $"{prefix}{number}";
    }
}
