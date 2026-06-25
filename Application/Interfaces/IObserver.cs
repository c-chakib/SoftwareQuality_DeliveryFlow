using DeliveryFlowManager.Domain.Abstracts;

namespace DeliveryFlowManager.Application.Interfaces;

public interface IObserver
{
    void Update(DeliveryOrderBase deliveryOrder);
}
