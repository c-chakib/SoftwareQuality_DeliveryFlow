namespace DeliveryFlowManager.Presentation.Forms;

partial class DashboardForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label lblTotal;
    private System.Windows.Forms.Label lblCreated;
    private System.Windows.Forms.Label lblAssigned;
    private System.Windows.Forms.Label lblInTransit;
    private System.Windows.Forms.Label lblDelivered;
    private System.Windows.Forms.Label lblClosed;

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
        this.lblTotal = new System.Windows.Forms.Label();
        this.lblCreated = new System.Windows.Forms.Label();
        this.lblAssigned = new System.Windows.Forms.Label();
        this.lblInTransit = new System.Windows.Forms.Label();
        this.lblDelivered = new System.Windows.Forms.Label();
        this.lblClosed = new System.Windows.Forms.Label();
        this.SuspendLayout();
        // 
        // lblTotal
        // 
        this.lblTotal.AutoSize = true;
        this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.lblTotal.Location = new System.Drawing.Point(12, 20);
        this.lblTotal.Name = "lblTotal";
        this.lblTotal.Size = new System.Drawing.Size(57, 20);
        this.lblTotal.TabIndex = 0;
        this.lblTotal.Text = "Total: 0";
        // 
        // lblCreated
        // 
        this.lblCreated.AutoSize = true;
        this.lblCreated.Location = new System.Drawing.Point(12, 60);
        this.lblCreated.Name = "lblCreated";
        this.lblCreated.Size = new System.Drawing.Size(46, 13);
        this.lblCreated.TabIndex = 1;
        this.lblCreated.Text = "Créé: 0";
        // 
        // lblAssigned
        // 
        this.lblAssigned.AutoSize = true;
        this.lblAssigned.Location = new System.Drawing.Point(12, 90);
        this.lblAssigned.Name = "lblAssigned";
        this.lblAssigned.Size = new System.Drawing.Size(56, 13);
        this.lblAssigned.TabIndex = 2;
        this.lblAssigned.Text = "Affecté: 0";
        // 
        // lblInTransit
        // 
        this.lblInTransit.AutoSize = true;
        this.lblInTransit.Location = new System.Drawing.Point(12, 120);
        this.lblInTransit.Name = "lblInTransit";
        this.lblInTransit.Size = new System.Drawing.Size(69, 13);
        this.lblInTransit.TabIndex = 3;
        this.lblInTransit.Text = "En transit: 0";
        // 
        // lblDelivered
        // 
        this.lblDelivered.AutoSize = true;
        this.lblDelivered.Location = new System.Drawing.Point(12, 150);
        this.lblDelivered.Name = "lblDelivered";
        this.lblDelivered.Size = new System.Drawing.Size(46, 13);
        this.lblDelivered.TabIndex = 4;
        this.lblDelivered.Text = "Livré: 0";
        // 
        // lblClosed
        // 
        this.lblClosed.AutoSize = true;
        this.lblClosed.Location = new System.Drawing.Point(12, 180);
        this.lblClosed.Name = "lblClosed";
        this.lblClosed.Size = new System.Drawing.Size(48, 13);
        this.lblClosed.TabIndex = 5;
        this.lblClosed.Text = "Fermé: 0";
        // 
        // DashboardForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(284, 261);
        this.Controls.Add(this.lblClosed);
        this.Controls.Add(this.lblDelivered);
        this.Controls.Add(this.lblInTransit);
        this.Controls.Add(this.lblAssigned);
        this.Controls.Add(this.lblCreated);
        this.Controls.Add(this.lblTotal);
        this.Name = "DashboardForm";
        this.Text = "Tableau de bord";
        this.ResumeLayout(false);
        this.PerformLayout();

    }
}
