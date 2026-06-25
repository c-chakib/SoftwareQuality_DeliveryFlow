namespace DeliveryFlowManager.Presentation.Forms;

partial class ReturnForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label labelReference;
    private System.Windows.Forms.TextBox txtReference;
    private System.Windows.Forms.Label labelOriginalOrder;
    private System.Windows.Forms.TextBox txtOriginalOrder;
    private System.Windows.Forms.Label labelCustomerName;
    private System.Windows.Forms.TextBox txtCustomerName;
    private System.Windows.Forms.Label labelReason;
    private System.Windows.Forms.ComboBox cmbReason;
    private System.Windows.Forms.Label labelStatus;
    private System.Windows.Forms.ComboBox cmbStatus;
    private System.Windows.Forms.CheckBox chkRefund;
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
        this.labelOriginalOrder = new System.Windows.Forms.Label();
        this.txtOriginalOrder = new System.Windows.Forms.TextBox();
        this.labelCustomerName = new System.Windows.Forms.Label();
        this.txtCustomerName = new System.Windows.Forms.TextBox();
        this.labelReason = new System.Windows.Forms.Label();
        this.cmbReason = new System.Windows.Forms.ComboBox();
        this.labelStatus = new System.Windows.Forms.Label();
        this.cmbStatus = new System.Windows.Forms.ComboBox();
        this.chkRefund = new System.Windows.Forms.CheckBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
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
        this.txtReference.Location = new System.Drawing.Point(120, 12);
        this.txtReference.Name = "txtReference";
        this.txtReference.ReadOnly = true;
        this.txtReference.Size = new System.Drawing.Size(200, 20);
        this.txtReference.TabIndex = 1;
        // 
        // labelOriginalOrder
        // 
        this.labelOriginalOrder.AutoSize = true;
        this.labelOriginalOrder.Location = new System.Drawing.Point(12, 41);
        this.labelOriginalOrder.Name = "labelOriginalOrder";
        this.labelOriginalOrder.Size = new System.Drawing.Size(102, 13);
        this.labelOriginalOrder.TabIndex = 2;
        this.labelOriginalOrder.Text = "Commande initiale:";
        // 
        // txtOriginalOrder
        // 
        this.txtOriginalOrder.Location = new System.Drawing.Point(120, 38);
        this.txtOriginalOrder.Name = "txtOriginalOrder";
        this.txtOriginalOrder.Size = new System.Drawing.Size(200, 20);
        this.txtOriginalOrder.TabIndex = 3;
        // 
        // labelCustomerName
        // 
        this.labelCustomerName.AutoSize = true;
        this.labelCustomerName.Location = new System.Drawing.Point(12, 67);
        this.labelCustomerName.Name = "labelCustomerName";
        this.labelCustomerName.Size = new System.Drawing.Size(79, 13);
        this.labelCustomerName.TabIndex = 4;
        this.labelCustomerName.Text = "Nom du client:";
        // 
        // txtCustomerName
        // 
        this.txtCustomerName.Location = new System.Drawing.Point(120, 64);
        this.txtCustomerName.Name = "txtCustomerName";
        this.txtCustomerName.Size = new System.Drawing.Size(200, 20);
        this.txtCustomerName.TabIndex = 5;
        // 
        // labelReason
        // 
        this.labelReason.AutoSize = true;
        this.labelReason.Location = new System.Drawing.Point(12, 93);
        this.labelReason.Name = "labelReason";
        this.labelReason.Size = new System.Drawing.Size(50, 13);
        this.labelReason.TabIndex = 6;
        this.labelReason.Text = "Raison:";
        // 
        // cmbReason
        // 
        this.cmbReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbReason.FormattingEnabled = true;
        this.cmbReason.Location = new System.Drawing.Point(120, 90);
        this.cmbReason.Name = "cmbReason";
        this.cmbReason.Size = new System.Drawing.Size(200, 21);
        this.cmbReason.TabIndex = 7;
        // 
        // labelStatus
        // 
        this.labelStatus.AutoSize = true;
        this.labelStatus.Location = new System.Drawing.Point(12, 120);
        this.labelStatus.Name = "labelStatus";
        this.labelStatus.Size = new System.Drawing.Size(43, 13);
        this.labelStatus.TabIndex = 8;
        this.labelStatus.Text = "Statut:";
        // 
        // cmbStatus
        // 
        this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbStatus.FormattingEnabled = true;
        this.cmbStatus.Location = new System.Drawing.Point(120, 117);
        this.cmbStatus.Name = "cmbStatus";
        this.cmbStatus.Size = new System.Drawing.Size(200, 21);
        this.cmbStatus.TabIndex = 9;
        // 
        // chkRefund
        // 
        this.chkRefund.AutoSize = true;
        this.chkRefund.Location = new System.Drawing.Point(12, 144);
        this.chkRefund.Name = "chkRefund";
        this.chkRefund.Size = new System.Drawing.Size(135, 17);
        this.chkRefund.TabIndex = 10;
        this.chkRefund.Text = "Demande de remboursement";
        this.chkRefund.UseVisualStyleBackColor = true;
        // 
        // btnSave
        // 
        this.btnSave.Location = new System.Drawing.Point(164, 177);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(75, 23);
        this.btnSave.TabIndex = 11;
        this.btnSave.Text = "Sauvegarder";
        this.btnSave.UseVisualStyleBackColor = true;
        this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
        // 
        // btnCancel
        // 
        this.btnCancel.Location = new System.Drawing.Point(245, 177);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(75, 23);
        this.btnCancel.TabIndex = 12;
        this.btnCancel.Text = "Annuler";
        this.btnCancel.UseVisualStyleBackColor = true;
        this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
        // 
        // ReturnForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(332, 212);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.chkRefund);
        this.Controls.Add(this.cmbStatus);
        this.Controls.Add(this.labelStatus);
        this.Controls.Add(this.cmbReason);
        this.Controls.Add(this.labelReason);
        this.Controls.Add(this.txtCustomerName);
        this.Controls.Add(this.labelCustomerName);
        this.Controls.Add(this.txtOriginalOrder);
        this.Controls.Add(this.labelOriginalOrder);
        this.Controls.Add(this.txtReference);
        this.Controls.Add(this.labelReference);
        this.Name = "ReturnForm";
        this.Text = "Retour Client";
        this.ResumeLayout(false);
        this.PerformLayout();

    }
}
