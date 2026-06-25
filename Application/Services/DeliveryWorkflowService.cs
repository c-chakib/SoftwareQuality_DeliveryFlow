using DeliveryFlowManager.Application.Interfaces;
using DeliveryFlowManager.Application.Observers;
using DeliveryFlowManager.Domain.Abstracts;

namespace DeliveryFlowManager.Application.Services;

public class DeliveryWorkflowService : ISubject
{
    private readonly List<IObserver> _observers = [];
    private DeliveryOrderBase? _currentDelivery;

    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void NotifyObservers()
    {
        if (_currentDelivery != null)
        {
            foreach (var observer in _observers)
            {
                observer.Update(_currentDelivery);
            }
        }
    }

    public void ProcessDelivery(DeliveryOrderBase delivery)
    {
        _currentDelivery = delivery;
        NotifyObservers();
    }
}
