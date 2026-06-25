using DeliveryFlowManager.Domain.Abstracts;
using DeliveryFlowManager.Shared.Extensions;

namespace DeliveryFlowManager.Presentation.Forms;

public partial class HistoryForm : Form
{
    private readonly DeliveryOrderBase _delivery;

    public HistoryForm(DeliveryOrderBase delivery)
    {
        InitializeComponent();
        _delivery = delivery;
        Load += HistoryForm_Load;
    }

    private void HistoryForm_Load(object? sender, EventArgs e)
    {
        dgvHistory.DataSource = _delivery.History.Select(h => new
        {
            Date = h.ActionDate.ToShortDateTime(),
            h.Action,
            h.Actor,
            h.Details
        }).ToList();
    }
}
