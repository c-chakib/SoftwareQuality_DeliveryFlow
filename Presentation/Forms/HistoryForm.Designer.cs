namespace DeliveryFlowManager.Presentation.Forms;

partial class HistoryForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.DataGridView dgvHistory;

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
        this.dgvHistory = new System.Windows.Forms.DataGridView();
        ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
        this.SuspendLayout();
        // 
        // dgvHistory
        // 
        this.dgvHistory.AllowUserToAddRows = false;
        this.dgvHistory.AllowUserToDeleteRows = false;
        this.dgvHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvHistory.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvHistory.Location = new System.Drawing.Point(0, 0);
        this.dgvHistory.Name = "dgvHistory";
        this.dgvHistory.ReadOnly = true;
        this.dgvHistory.Size = new System.Drawing.Size(484, 261);
        this.dgvHistory.TabIndex = 0;
        // 
        // HistoryForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(484, 261);
        this.Controls.Add(this.dgvHistory);
        this.Name = "HistoryForm";
        this.Text = "Historique";
        ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
        this.ResumeLayout(false);

    }
}
