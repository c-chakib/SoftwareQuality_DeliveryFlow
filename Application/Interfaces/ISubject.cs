using DeliveryFlowManager.Application.Interfaces;

namespace DeliveryFlowManager.Application.Interfaces;

public interface ISubject
{
    void Attach(IObserver observer);
    void Detach(IObserver observer);
    void NotifyObservers();
}
