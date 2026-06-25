using System.Text.Json;
using System.Text.Json.Serialization;
using DeliveryFlowManager.Application.Interfaces;
using DeliveryFlowManager.Domain.Abstracts;
using DeliveryFlowManager.Domain.Entities;

namespace DeliveryFlowManager.Infrastructure.Repositories;

public class JsonDeliveryRepository : IRepository<DeliveryOrderBase>
{
    private readonly string _filePath;
    private List<DeliveryOrderBase> _deliveries = [];

    public JsonDeliveryRepository(string filePath)
    {
        _filePath = filePath;
        LoadFromFile().Wait();
    }

    private async Task LoadFromFile()
    {
        if (File.Exists(_filePath))
        {
            var json = await File.ReadAllTextAsync(_filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                TypeInfoResolver = SourceGenerationContext.Default
            };
            var data = JsonSerializer.Deserialize<List<DeliveryOrderWrapper>>(json, options);
            _deliveries = data?.Select(w => w.ToDeliveryOrder()).Where(d => d != null).Cast<DeliveryOrderBase>().ToList() ?? [];
        }
    }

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

    public async Task SaveChangesAsync()
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            TypeInfoResolver = SourceGenerationContext.Default
        };
        var wrappers = _deliveries.Select(d => DeliveryOrderWrapper.FromDeliveryOrder(d)).ToList();
        var json = JsonSerializer.Serialize(wrappers, options);
        await File.WriteAllTextAsync(_filePath, json);
    }
}

public class DeliveryOrderWrapper
{
    public string Type { get; set; } = string.Empty;
    public InternalDelivery? InternalDelivery { get; set; }
    public PartnerDelivery? PartnerDelivery { get; set; }
    public CustomerReturn? CustomerReturn { get; set; }

    public static DeliveryOrderWrapper FromDeliveryOrder(DeliveryOrderBase delivery)
    {
        return delivery switch
        {
            InternalDelivery d => new DeliveryOrderWrapper { Type = "Internal", InternalDelivery = d },
            PartnerDelivery d => new DeliveryOrderWrapper { Type = "Partner", PartnerDelivery = d },
            CustomerReturn d => new DeliveryOrderWrapper { Type = "Return", CustomerReturn = d },
            _ => throw new NotSupportedException()
        };
    }

    public DeliveryOrderBase? ToDeliveryOrder()
    {
        return Type switch
        {
            "Internal" => InternalDelivery,
            "Partner" => PartnerDelivery,
            "Return" => CustomerReturn,
            _ => null
        };
    }
}

[JsonSerializable(typeof(List<DeliveryOrderWrapper>))]
[JsonSerializable(typeof(InternalDelivery))]
[JsonSerializable(typeof(PartnerDelivery))]
[JsonSerializable(typeof(CustomerReturn))]
public partial class SourceGenerationContext : JsonSerializerContext;
