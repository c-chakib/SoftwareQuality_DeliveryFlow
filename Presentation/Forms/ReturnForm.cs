using DeliveryFlowManager.Domain.Entities;
using DeliveryFlowManager.Domain.Enums;

namespace DeliveryFlowManager.Presentation.Forms;

public partial class ReturnForm : Form
{
    private readonly CustomerReturn _return;

    public ReturnForm(CustomerReturn returnDelivery)
    {
        InitializeComponent();
        _return = returnDelivery;
        Load += ReturnForm_Load;
    }

    private void ReturnForm_Load(object? sender, EventArgs e)
    {
        txtReference.Text = _return.Reference;
        txtOriginalOrder.Text = _return.OriginalOrderReference;
        txtCustomerName.Text = _return.CustomerName;
        cmbReason.DataSource = Enum.GetValues(typeof(ReturnReason));
        cmbReason.SelectedItem = _return.ReturnReason;
        cmbStatus.DataSource = Enum.GetValues(typeof(DeliveryStatus));
        cmbStatus.SelectedItem = _return.Status;
        chkRefund.Checked = _return.IsRefundRequested;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        _return.OriginalOrderReference = txtOriginalOrder.Text;
        _return.CustomerName = txtCustomerName.Text;
        _return.ReturnReason = cmbReason.SelectedItem is ReturnReason reason ? reason : ReturnReason.Damaged;
        _return.IsRefundRequested = chkRefund.Checked;

        if (cmbStatus.SelectedItem is DeliveryStatus status && _return.Status != status)
        {
            _return.ChangeStatus(status);
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
