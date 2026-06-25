using DeliveryFlowManager.Application.Interfaces;
using DeliveryFlowManager.Domain.Abstracts;

namespace DeliveryFlowManager.Infrastructure.Repositories;

public class InMemoryDeliveryRepository : IRepository<DeliveryOrderBase>
{
    private readonly List<DeliveryOrderBase> _deliveries = [];

    public Task<IEnumerable<DeliveryOrderBase>> GetAllAsync()
    {
        return Task.FromResult(_deliveries.AsEnumerable());
    }

    public Task<DeliveryOrderBase?> GetByIdAsync(Guid id)
    {
        return Task.FromResult(_deliveries.FirstOrDefault(d => d.Id == id));
    }

    public Task AddAsync(DeliveryOrderBase entity)
    {
        _deliveries.Add(entity);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(DeliveryOrderBase entity)
    {
        var index = _deliveries.FindIndex(d => d.Id == entity.Id);
        if (index != -1)
        {
            _deliveries[index] = entity;
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        var delivery = _deliveries.FirstOrDefault(d => d.Id == id);
        if (delivery != null)
        {
            _deliveries.Remove(delivery);
        }
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync()
    {
        return Task.CompletedTask;
    }
}
