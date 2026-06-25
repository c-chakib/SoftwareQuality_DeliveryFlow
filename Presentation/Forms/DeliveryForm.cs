using DeliveryFlowManager.Domain.Abstracts;
using DeliveryFlowManager.Domain.Entities;
using DeliveryFlowManager.Domain.Enums;
using DeliveryFlowManager.Shared.Extensions;

namespace DeliveryFlowManager.Presentation.Forms;

public partial class DeliveryForm : Form
{
    private readonly DeliveryOrderBase _delivery;

    public DeliveryForm(DeliveryOrderBase delivery)
    {
        InitializeComponent();
        _delivery = delivery;
        Load += DeliveryForm_Load;
    }

    private void DeliveryForm_Load(object? sender, EventArgs e)
    {
        txtReference.Text = _delivery.Reference;
        txtCustomerName.Text = _delivery.CustomerName;
        txtCustomerPhone.Text = _delivery.CustomerPhone;
        txtAddress.Text = _delivery.Address;
        cmbPriority.DataSource = Enum.GetValues(typeof(PriorityLevel));
        cmbPriority.SelectedItem = _delivery.Priority;
        cmbStatus.DataSource = Enum.GetValues(typeof(DeliveryStatus));
        cmbStatus.SelectedItem = _delivery.Status;

        if (_delivery is InternalDelivery internalDelivery)
        {
            txtCourier.Text = internalDelivery.InternalCourierName;
            txtVehicle.Text = internalDelivery.VehicleCode;
            groupBoxSpecific.Text = "Livraison Interne";
        }
        else if (_delivery is PartnerDelivery partnerDelivery)
        {
            txtCourier.Text = partnerDelivery.PartnerName;
            txtTracking.Text = partnerDelivery.TrackingNumber;
            groupBoxSpecific.Text = "Livraison Partenaire";
            labelVehicle.Visible = false;
            txtVehicle.Visible = false;
            labelTracking.Visible = true;
            txtTracking.Visible = true;
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        _delivery.CustomerName = txtCustomerName.Text;
        _delivery.CustomerPhone = txtCustomerPhone.Text;
        _delivery.Address = txtAddress.Text;
        _delivery.Priority = cmbPriority.SelectedItem is PriorityLevel priority ? priority : PriorityLevel.Normal;

        if (cmbStatus.SelectedItem is DeliveryStatus status && _delivery.Status != status)
        {
            _delivery.ChangeStatus(status);
        }

        if (_delivery is InternalDelivery internalDelivery)
        {
            if (!string.IsNullOrWhiteSpace(txtCourier.Text) && string.IsNullOrWhiteSpace(internalDelivery.InternalCourierName))
            {
                internalDelivery.AssignInternalCourier(txtCourier.Text);
            }
            else
            {
                internalDelivery.InternalCourierName = txtCourier.Text;
            }
            internalDelivery.VehicleCode = txtVehicle.Text;
        }
        else if (_delivery is PartnerDelivery partnerDelivery)
        {
            if (!string.IsNullOrWhiteSpace(txtCourier.Text) && string.IsNullOrWhiteSpace(partnerDelivery.PartnerName))
            {
                partnerDelivery.SetPartner(txtCourier.Text);
            }
            else
            {
                partnerDelivery.PartnerName = txtCourier.Text;
            }
            partnerDelivery.TrackingNumber = txtTracking.Text;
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
