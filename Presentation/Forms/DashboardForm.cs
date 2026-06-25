using System.ComponentModel;
using DeliveryFlowManager.Application.Observers;
using DeliveryFlowManager.Domain.Abstracts;
using DeliveryFlowManager.Domain.Enums;

namespace DeliveryFlowManager.Presentation.Forms;

public partial class DashboardForm : Form
{
    private readonly BindingList<DeliveryOrderBase> _deliveries;
    private readonly DashboardObserver _observer;

    public DashboardForm(BindingList<DeliveryOrderBase> deliveries, DashboardObserver observer)
    {
        InitializeComponent();
        _deliveries = deliveries;
        _observer = observer;
        _observer.OnUpdate += UpdateDashboard;
        Load += DashboardForm_Load;
    }

    private void DashboardForm_Load(object? sender, EventArgs e)
    {
        UpdateDashboard();
    }

    private void UpdateDashboard()
    {
        lblTotal.Text = $"Total: {_deliveries.Count}";
        lblCreated.Text = $"Créé: {_deliveries.Count(d => d.Status == DeliveryStatus.Created)}";
        lblAssigned.Text = $"Affecté: {_deliveries.Count(d => d.Status == DeliveryStatus.Assigned)}";
        lblInTransit.Text = $"En transit: {_deliveries.Count(d => d.Status == DeliveryStatus.InTransit)}";
        lblDelivered.Text = $"Livré: {_deliveries.Count(d => d.Status == DeliveryStatus.Delivered)}";
        lblClosed.Text = $"Fermé: {_deliveries.Count(d => d.Status == DeliveryStatus.Closed)}";
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _observer.OnUpdate -= UpdateDashboard;
        base.OnFormClosing(e);
    }
}
