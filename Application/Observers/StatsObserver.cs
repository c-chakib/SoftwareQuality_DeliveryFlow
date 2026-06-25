using DeliveryFlowManager.Application.Interfaces;
using DeliveryFlowManager.Domain.Abstracts;

namespace DeliveryFlowManager.Application.Observers;

public class StatsObserver : IObserver
{
    public event Action? OnUpdate;

    public void Update(DeliveryOrderBase deliveryOrder)
    {
        OnUpdate?.Invoke();
    }
}
