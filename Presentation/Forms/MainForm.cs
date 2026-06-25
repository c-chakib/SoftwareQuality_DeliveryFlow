using System.ComponentModel;
using DeliveryFlowManager.Application.Factories;
using DeliveryFlowManager.Application.Interfaces;
using DeliveryFlowManager.Application.Observers;
using DeliveryFlowManager.Application.Services;
using DeliveryFlowManager.Domain.Abstracts;
using DeliveryFlowManager.Domain.Enums;
using DeliveryFlowManager.Infrastructure.Repositories;
using DeliveryFlowManager.Shared.Extensions;

namespace DeliveryFlowManager.Presentation.Forms;

public partial class MainForm : Form
{
    private readonly IRepository<DeliveryOrderBase> _repository;
    private readonly DeliveryWorkflowService _workflowService;
    private readonly DashboardObserver _dashboardObserver;
    private readonly HistoryObserver _historyObserver;
    private readonly StatusBoardObserver _statusBoardObserver;
    private readonly StatsObserver _statsObserver;

    private BindingList<DeliveryOrderBase> _deliveries = new();

    public MainForm()
    {
        InitializeComponent();
        var jsonPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "deliveries.json");
        _repository = new JsonDeliveryRepository(jsonPath);
        _workflowService = new DeliveryWorkflowService();
        _dashboardObserver = new DashboardObserver();
        _historyObserver = new HistoryObserver();
        _statusBoardObserver = new StatusBoardObserver();
        _statsObserver = new StatsObserver();

        _workflowService.Attach(_dashboardObserver);
        _workflowService.Attach(_historyObserver);
        _workflowService.Attach(_statusBoardObserver);
        _workflowService.Attach(_statsObserver);

        Load += MainForm_Load;
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        await LoadDeliveriesAsync();
    }

    private async Task LoadDeliveriesAsync()
    {
        var deliveries = await _repository.GetAllAsync();
        _deliveries = new BindingList<DeliveryOrderBase>(deliveries.ToList());
        dgvDeliveries.DataSource = _deliveries;

        // Pre-populate observers with existing deliveries
        foreach (var delivery in _deliveries)
        {
            _statusBoardObserver.Update(delivery);
        }
    }

    private void BtnCreateInternal_Click(object? sender, EventArgs e)
    {
        var delivery = DeliveryFactory.CreateDelivery(DeliveryType.Internal);
        using var form = new DeliveryForm(delivery);
        if (form.ShowDialog() == DialogResult.OK)
        {
            _deliveries.Add(delivery);
            _workflowService.ProcessDelivery(delivery);
        }
    }

    private void BtnCreatePartner_Click(object? sender, EventArgs e)
    {
        var delivery = DeliveryFactory.CreateDelivery(DeliveryType.Partner);
        using var form = new DeliveryForm(delivery);
        if (form.ShowDialog() == DialogResult.OK)
        {
            _deliveries.Add(delivery);
            _workflowService.ProcessDelivery(delivery);
        }
    }

    private void BtnCreateReturn_Click(object? sender, EventArgs e)
    {
        var delivery = DeliveryFactory.CreateDelivery(DeliveryType.Return);
        using var form = new ReturnForm(delivery as Domain.Entities.CustomerReturn ?? new Domain.Entities.CustomerReturn());
        if (form.ShowDialog() == DialogResult.OK)
        {
            _deliveries.Add(delivery);
            _workflowService.ProcessDelivery(delivery);
        }
    }

    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        foreach (var delivery in _deliveries)
        {
            var existing = await _repository.GetByIdAsync(delivery.Id);
            if (existing == null)
            {
                await _repository.AddAsync(delivery);
            }
            else
            {
                await _repository.UpdateAsync(delivery);
            }
        }
        await _repository.SaveChangesAsync();
        MessageBox.Show("Données sauvegardées!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnDashboard_Click(object? sender, EventArgs e)
    {
        using var form = new DashboardForm(_deliveries, _dashboardObserver);
        form.ShowDialog();
    }

    private void BtnHistory_Click(object? sender, EventArgs e)
    {
        if (dgvDeliveries.SelectedRows.Count > 0)
        {
            var delivery = dgvDeliveries.SelectedRows[0].DataBoundItem as DeliveryOrderBase;
            if (delivery != null)
            {
                using var form = new HistoryForm(delivery);
                form.ShowDialog();
            }
        }
    }

    private void DgvDeliveries_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.RowIndex < dgvDeliveries.Rows.Count)
        {
            var delivery = dgvDeliveries.Rows[e.RowIndex].DataBoundItem as DeliveryOrderBase;
            if (delivery != null)
            {
                if (delivery is Domain.Entities.CustomerReturn returnDelivery)
                {
                    using var form = new ReturnForm(returnDelivery);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        _workflowService.ProcessDelivery(delivery);
                    }
                }
                else
                {
                    using var form = new DeliveryForm(delivery);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        _workflowService.ProcessDelivery(delivery);
                    }
                }
            }
        }
    }

    private void BtnStatusBoard_Click(object? sender, EventArgs e)
    {
        using var form = new StatusBoardForm(_statusBoardObserver);
        form.ShowDialog();
    }

    private void BtnManageCouriers_Click(object? sender, EventArgs e)
    {
        using var form = new CourierForm();
        form.ShowDialog();
    }

    private void DgvDeliveries_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvDeliveries.SelectedRows.Count > 0)
        {
            var delivery = dgvDeliveries.SelectedRows[0].DataBoundItem as DeliveryOrderBase;
            if (delivery != null)
            {
                lblSummary.Text = delivery.GetSummary();
            }
            else
            {
                lblSummary.Text = "Sélectionnez une livraison pour voir le résumé...";
            }
        }
        else
        {
            lblSummary.Text = "Sélectionnez une livraison pour voir le résumé...";
        }
    }
}
