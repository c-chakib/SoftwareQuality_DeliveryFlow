namespace DeliveryFlowManager.Presentation.Forms;

partial class CourierForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.Label lblType;
    private System.Windows.Forms.ComboBox cmbType;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.ListBox listBoxCouriers;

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
        this.lblName = new System.Windows.Forms.Label();
        this.txtName = new System.Windows.Forms.TextBox();
        this.lblType = new System.Windows.Forms.Label();
        this.cmbType = new System.Windows.Forms.ComboBox();
        this.btnAdd = new System.Windows.Forms.Button();
        this.listBoxCouriers = new System.Windows.Forms.ListBox();
        this.SuspendLayout();
        // 
        // lblName
        // 
        this.lblName.AutoSize = true;
        this.lblName.Location = new System.Drawing.Point(12, 23);
        this.lblName.Name = "lblName";
        this.lblName.Size = new System.Drawing.Size(35, 13);
        this.lblName.TabIndex = 0;
        this.lblName.Text = "Nom :";
        // 
        // txtName
        // 
        this.txtName.Location = new System.Drawing.Point(60, 20);
        this.txtName.Name = "txtName";
        this.txtName.Size = new System.Drawing.Size(200, 20);
        this.txtName.TabIndex = 1;
        // 
        // lblType
        // 
        this.lblType.AutoSize = true;
        this.lblType.Location = new System.Drawing.Point(12, 53);
        this.lblType.Name = "lblType";
        this.lblType.Size = new System.Drawing.Size(37, 13);
        this.lblType.TabIndex = 2;
        this.lblType.Text = "Type :";
        // 
        // cmbType
        // 
        this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbType.FormattingEnabled = true;
        this.cmbType.Location = new System.Drawing.Point(60, 50);
        this.cmbType.Name = "cmbType";
        this.cmbType.Size = new System.Drawing.Size(200, 21);
        this.cmbType.TabIndex = 3;
        // 
        // btnAdd
        // 
        this.btnAdd.Location = new System.Drawing.Point(276, 18);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new System.Drawing.Size(96, 53);
        this.btnAdd.TabIndex = 4;
        this.btnAdd.Text = "Ajouter";
        this.btnAdd.UseVisualStyleBackColor = true;
        this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
        // 
        // listBoxCouriers
        // 
        this.listBoxCouriers.FormattingEnabled = true;
        this.listBoxCouriers.Location = new System.Drawing.Point(15, 87);
        this.listBoxCouriers.Name = "listBoxCouriers";
        this.listBoxCouriers.Size = new System.Drawing.Size(357, 160);
        this.listBoxCouriers.TabIndex = 5;
        // 
        // CourierForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(384, 261);
        this.Controls.Add(this.listBoxCouriers);
        this.Controls.Add(this.btnAdd);
        this.Controls.Add(this.cmbType);
        this.Controls.Add(this.lblType);
        this.Controls.Add(this.txtName);
        this.Controls.Add(this.lblName);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "CourierForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Gestion des Coursiers";
        this.Load += new System.EventHandler(this.CourierForm_Load);
        this.ResumeLayout(false);
        this.PerformLayout();

    }
}
