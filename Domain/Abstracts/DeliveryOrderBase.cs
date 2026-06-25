using DeliveryFlowManager.Domain.Enums;
using DeliveryFlowManager.Domain.ValueObjects;

namespace DeliveryFlowManager.Domain.Abstracts;

public abstract class DeliveryOrderBase
{
    public Guid Id { get; set; }
    public string Reference { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DeliveryType Type { get; set; }
    public DeliveryStatus Status { get; set; }
    public PriorityLevel Priority { get; set; }
    public List<DeliveryHistoryEntry> History { get; set; } = [];
    public List<DeliveryNote> Notes { get; set; } = [];

    public void Start()
    {
        AddHistoryEntry("Démarrage", "Système", "Livraison démarrée");
    }

    public void Assign(string agentName)
    {
        AddHistoryEntry("Affectation", "Système", $"Affecté à {agentName}");
        Status = DeliveryStatus.Assigned;
    }

    public void ChangeStatus(DeliveryStatus newStatus, string actor = "Système", string details = "")
    {
        if (CanTransitionTo(newStatus))
        {
            AddHistoryEntry("Changement de statut", actor, $"Passage de {Status} à {newStatus}. {details}");
            Status = newStatus;
        }
    }

    public void AddNote(string note, string author)
    {
        Notes.Add(new DeliveryNote
        {
            Id = Guid.NewGuid(),
            DeliveryOrderId = Id,
            AddedAt = DateTime.Now,
            Author = author,
            Content = note
        });
    }

    public void Close()
    {
        AddHistoryEntry("Fermeture", "Système", "Livraison fermée");
        Status = DeliveryStatus.Closed;
    }

    public abstract string GetSummary();
    public abstract string GetWorkflowLabel();

    protected void AddHistoryEntry(string action, string actor, string details)
    {
        History.Add(new DeliveryHistoryEntry
        {
            Id = Guid.NewGuid(),
            DeliveryOrderId = Id,
            ActionDate = DateTime.Now,
            Action = action,
            Actor = actor,
            Details = details
        });
    }

    public virtual bool CanTransitionTo(DeliveryStatus target)
    {
        var validTransitions = GetValidTransitions();
        return validTransitions.Contains(target);
    }

    protected abstract HashSet<DeliveryStatus> GetValidTransitions();
}
