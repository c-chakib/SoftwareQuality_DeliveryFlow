using System;
using System.Collections.Generic;
using System.Linq;
using DeliveryFlowManager.Application.Interfaces;
using DeliveryFlowManager.Domain.Abstracts;
using DeliveryFlowManager.Shared.Extensions;

namespace DeliveryFlowManager.Application.Observers;

public class StatusBoardEntry
{
    public string Reference { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime LastUpdate { get; set; }
}

public class StatusBoardObserver : IObserver
{
    public event EventHandler<StatusBoardEntry>? BoardUpdated;
    public event Action? OnUpdate;

    public List<StatusBoardEntry> ActiveDeliveries { get; } = new();

    public void Update(DeliveryOrderBase deliveryOrder)
    {
        var existing = ActiveDeliveries.FirstOrDefault(d => d.Reference == deliveryOrder.Reference);
        var lastUpdate = deliveryOrder.History.Count > 0 
            ? deliveryOrder.History[^1].ActionDate 
            : DateTime.Now;

        if (existing != null)
        {
            existing.CustomerName = deliveryOrder.CustomerName;
            existing.Type = deliveryOrder.Type.ToLabel();
            existing.Status = deliveryOrder.Status.ToFriendlyName();
            existing.LastUpdate = lastUpdate;
            BoardUpdated?.Invoke(this, existing);
        }
        else
        {
            var entry = new StatusBoardEntry
            {
                Reference = deliveryOrder.Reference,
                CustomerName = deliveryOrder.CustomerName,
                Type = deliveryOrder.Type.ToLabel(),
                Status = deliveryOrder.Status.ToFriendlyName(),
                LastUpdate = lastUpdate
            };
            ActiveDeliveries.Add(entry);
            BoardUpdated?.Invoke(this, entry);
        }

        OnUpdate?.Invoke();
    }
}
