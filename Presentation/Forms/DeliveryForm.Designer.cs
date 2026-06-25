namespace DeliveryFlowManager.Presentation.Forms;

partial class DeliveryForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label labelReference;
    private System.Windows.Forms.TextBox txtReference;
    private System.Windows.Forms.Label labelCustomerName;
    private System.Windows.Forms.TextBox txtCustomerName;
    private System.Windows.Forms.Label labelCustomerPhone;
    private System.Windows.Forms.TextBox txtCustomerPhone;
    private System.Windows.Forms.Label labelAddress;
    private System.Windows.Forms.TextBox txtAddress;
    private System.Windows.Forms.Label labelPriority;
    private System.Windows.Forms.ComboBox cmbPriority;
    private System.Windows.Forms.Label labelStatus;
    private System.Windows.Forms.ComboBox cmbStatus;
    private System.Windows.Forms.GroupBox groupBoxSpecific;
    private System.Windows.Forms.Label labelCourier;
    private System.Windows.Forms.TextBox txtCourier;
    private System.Windows.Forms.Label labelVehicle;
    private System.Windows.Forms.TextBox txtVehicle;
    private System.Windows.Forms.Label labelTracking;
    private System.Windows.Forms.TextBox txtTracking;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.labelReference = new System.Windows.Forms.Label();
        this.txtReference = new System.Windows.Forms.TextBox();
        this.labelCustomerName = new System.Windows.Forms.Label();
        this.txtCustomerName = new System.Windows.Forms.TextBox();
        this.labelCustomerPhone = new System.Windows.Forms.Label();
        this.txtCustomerPhone = new System.Windows.Forms.TextBox();
        this.labelAddress = new System.Windows.Forms.Label();
        this.txtAddress = new System.Windows.Forms.TextBox();
        this.labelPriority = new System.Windows.Forms.Label();
        this.cmbPriority = new System.Windows.Forms.ComboBox();
        this.labelStatus = new System.Windows.Forms.Label();
        this.cmbStatus = new System.Windows.Forms.ComboBox();
        this.groupBoxSpecific = new System.Windows.Forms.GroupBox();
        this.labelTracking = new System.Windows.Forms.Label();
        this.txtTracking = new System.Windows.Forms.TextBox();
        this.labelVehicle = new System.Windows.Forms.Label();
        this.txtVehicle = new System.Windows.Forms.TextBox();
        this.labelCourier = new System.Windows.Forms.Label();
        this.txtCourier = new System.Windows.Forms.TextBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.groupBoxSpecific.SuspendLayout();
        this.SuspendLayout();
        // 
        // labelReference
        // 
        this.labelReference.AutoSize = true;
        this.labelReference.Location = new System.Drawing.Point(12, 15);
        this.labelReference.Name = "labelReference";
        this.labelReference.Size = new System.Drawing.Size(60, 13);
        this.labelReference.TabIndex = 0;
        this.labelReference.Text = "Référence:";
        // 
        // txtReference
        // 
        this.txtReference.Location = new System.Drawing.Point(100, 12);
        this.txtReference.Name = "txtReference";
        this.txtReference.ReadOnly = true;
        this.txtReference.Size = new System.Drawing.Size(200, 20);
        this.txtReference.TabIndex = 1;
        // 
        // labelCustomerName
        // 
        this.labelCustomerName.AutoSize = true;
        this.labelCustomerName.Location = new System.Drawing.Point(12, 41);
        this.labelCustomerName.Name = "labelCustomerName";
        this.labelCustomerName.Size = new System.Drawing.Size(79, 13);
        this.labelCustomerName.TabIndex = 2;
        this.labelCustomerName.Text = "Nom du client:";
        // 
        // txtCustomerName
        // 
        this.txtCustomerName.Location = new System.Drawing.Point(100, 38);
        this.txtCustomerName.Name = "txtCustomerName";
        this.txtCustomerName.Size = new System.Drawing.Size(200, 20);
        this.txtCustomerName.TabIndex = 3;
        // 
        // labelCustomerPhone
        // 
        this.labelCustomerPhone.AutoSize = true;
        this.labelCustomerPhone.Location = new System.Drawing.Point(12, 67);
        this.labelCustomerPhone.Name = "labelCustomerPhone";
        this.labelCustomerPhone.Size = new System.Drawing.Size(61, 13);
        this.labelCustomerPhone.TabIndex = 4;
        this.labelCustomerPhone.Text = "Téléphone:";
        // 
        // txtCustomerPhone
        // 
        this.txtCustomerPhone.Location = new System.Drawing.Point(100, 64);
        this.txtCustomerPhone.Name = "txtCustomerPhone";
        this.txtCustomerPhone.Size = new System.Drawing.Size(200, 20);
        this.txtCustomerPhone.TabIndex = 5;
        // 
        // labelAddress
        // 
        this.labelAddress.AutoSize = true;
        this.labelAddress.Location = new System.Drawing.Point(12, 93);
        this.labelAddress.Name = "labelAddress";
        this.labelAddress.Size = new System.Drawing.Size(48, 13);
        this.labelAddress.TabIndex = 6;
        this.labelAddress.Text = "Adresse:";
        // 
        // txtAddress
        // 
        this.txtAddress.Location = new System.Drawing.Point(100, 90);
        this.txtAddress.Multiline = true;
        this.txtAddress.Name = "txtAddress";
        this.txtAddress.Size = new System.Drawing.Size(200, 50);
        this.txtAddress.TabIndex = 7;
        // 
        // labelPriority
        // 
        this.labelPriority.AutoSize = true;
        this.labelPriority.Location = new System.Drawing.Point(12, 149);
        this.labelPriority.Name = "labelPriority";
        this.labelPriority.Size = new System.Drawing.Size(49, 13);
        this.labelPriority.TabIndex = 8;
        this.labelPriority.Text = "Priorité:";
        // 
        // cmbPriority
        // 
        this.cmbPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbPriority.FormattingEnabled = true;
        this.cmbPriority.Location = new System.Drawing.Point(100, 146);
        this.cmbPriority.Name = "cmbPriority";
        this.cmbPriority.Size = new System.Drawing.Size(200, 21);
        this.cmbPriority.TabIndex = 9;
        // 
        // labelStatus
        // 
        this.labelStatus.AutoSize = true;
        this.labelStatus.Location = new System.Drawing.Point(12, 176);
        this.labelStatus.Name = "labelStatus";
        this.labelStatus.Size = new System.Drawing.Size(43, 13);
        this.labelStatus.TabIndex = 10;
        this.labelStatus.Text = "Statut:";
        // 
        // cmbStatus
        // 
        this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbStatus.FormattingEnabled = true;
        this.cmbStatus.Location = new System.Drawing.Point(100, 173);
        this.cmbStatus.Name = "cmbStatus";
        this.cmbStatus.Size = new System.Drawing.Size(200, 21);
        this.cmbStatus.TabIndex = 11;
        // 
        // groupBoxSpecific
        // 
        this.groupBoxSpecific.Controls.Add(this.labelTracking);
        this.groupBoxSpecific.Controls.Add(this.txtTracking);
        this.groupBoxSpecific.Controls.Add(this.labelVehicle);
        this.groupBoxSpecific.Controls.Add(this.txtVehicle);
        this.groupBoxSpecific.Controls.Add(this.labelCourier);
        this.groupBoxSpecific.Controls.Add(this.txtCourier);
        this.groupBoxSpecific.Location = new System.Drawing.Point(12, 200);
        this.groupBoxSpecific.Name = "groupBoxSpecific";
        this.groupBoxSpecific.Size = new System.Drawing.Size(288, 110);
        this.groupBoxSpecific.TabIndex = 12;
        this.groupBoxSpecific.TabStop = false;
        this.groupBoxSpecific.Text = "Détails spécifiques";
        // 
        // labelTracking
        // 
        this.labelTracking.AutoSize = true;
        this.labelTracking.Location = new System.Drawing.Point(10, 75);
        this.labelTracking.Name = "labelTracking";
        this.labelTracking.Size = new System.Drawing.Size(76, 13);
        this.labelTracking.TabIndex = 5;
        this.labelTracking.Text = "Tracking No:";
        this.labelTracking.Visible = false;
        // 
        // txtTracking
        // 
        this.txtTracking.Location = new System.Drawing.Point(100, 72);
        this.txtTracking.Name = "txtTracking";
        this.txtTracking.Size = new System.Drawing.Size(172, 20);
        this.txtTracking.TabIndex = 4;
        this.txtTracking.Visible = false;
        // 
        // labelVehicle
        // 
        this.labelVehicle.AutoSize = true;
        this.labelVehicle.Location = new System.Drawing.Point(10, 49);
        this.labelVehicle.Name = "labelVehicle";
        this.labelVehicle.Size = new System.Drawing.Size(63, 13);
        this.labelVehicle.TabIndex = 3;
        this.labelVehicle.Text = "Véhicule:";
        // 
        // txtVehicle
        // 
        this.txtVehicle.Location = new System.Drawing.Point(100, 46);
        this.txtVehicle.Name = "txtVehicle";
        this.txtVehicle.Size = new System.Drawing.Size(172, 20);
        this.txtVehicle.TabIndex = 2;
        // 
        // labelCourier
        // 
        this.labelCourier.AutoSize = true;
        this.labelCourier.Location = new System.Drawing.Point(10, 23);
        this.labelCourier.Name = "labelCourier";
        this.labelCourier.Size = new System.Drawing.Size(64, 13);
        this.labelCourier.TabIndex = 1;
        this.labelCourier.Text = "Livreur/Partenaire:";
        // 
        // txtCourier
        // 
        this.txtCourier.Location = new System.Drawing.Point(100, 20);
        this.txtCourier.Name = "txtCourier";
        this.txtCourier.Size = new System.Drawing.Size(172, 20);
        this.txtCourier.TabIndex = 0;
        // 
        // btnSave
        // 
        this.btnSave.Location = new System.Drawing.Point(144, 320);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(75, 23);
        this.btnSave.TabIndex = 13;
        this.btnSave.Text = "Sauvegarder";
        this.btnSave.UseVisualStyleBackColor = true;
        this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
        // 
        // btnCancel
        // 
        this.btnCancel.Location = new System.Drawing.Point(225, 320);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(75, 23);
        this.btnCancel.TabIndex = 14;
        this.btnCancel.Text = "Annuler";
        this.btnCancel.UseVisualStyleBackColor = true;
        this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
        // 
        // DeliveryForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(312, 355);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.groupBoxSpecific);
        this.Controls.Add(this.cmbStatus);
        this.Controls.Add(this.labelStatus);
        this.Controls.Add(this.cmbPriority);
        this.Controls.Add(this.labelPriority);
        this.Controls.Add(this.txtAddress);
        this.Controls.Add(this.labelAddress);
        this.Controls.Add(this.txtCustomerPhone);
        this.Controls.Add(this.labelCustomerPhone);
        this.Controls.Add(this.txtCustomerName);
        this.Controls.Add(this.labelCustomerName);
        this.Controls.Add(this.txtReference);
        this.Controls.Add(this.labelReference);
        this.Name = "DeliveryForm";
        this.Text = "Détails de la livraison";
        this.groupBoxSpecific.ResumeLayout(false);
        this.groupBoxSpecific.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();

    }
}
