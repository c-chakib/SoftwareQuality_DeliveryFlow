namespace DeliveryFlowManager.Presentation.Forms;

partial class StatusBoardForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.DataGridView dataGridView;
    private System.Windows.Forms.DataGridViewTextBoxColumn colReference;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCustomer;
    private System.Windows.Forms.DataGridViewTextBoxColumn colType;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLastUpdate;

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
        this.dataGridView = new System.Windows.Forms.DataGridView();
        this.colReference = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colLastUpdate = new System.Windows.Forms.DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
        this.SuspendLayout();
        // 
        // dataGridView
        // 
        this.dataGridView.AllowUserToAddRows = false;
        this.dataGridView.AllowUserToDeleteRows = false;
        this.dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colReference,
            this.colCustomer,
            this.colType,
            this.colStatus,
            this.colLastUpdate
        });
        this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dataGridView.Location = new System.Drawing.Point(0, 0);
        this.dataGridView.Name = "dataGridView";
        this.dataGridView.ReadOnly = true;
        this.dataGridView.Size = new System.Drawing.Size(684, 361);
        this.dataGridView.TabIndex = 0;
        // 
        // colReference
        // 
        this.colReference.HeaderText = "Référence";
        this.colReference.Name = "colReference";
        this.colReference.ReadOnly = true;
        // 
        // colCustomer
        // 
        this.colCustomer.HeaderText = "Client";
        this.colCustomer.Name = "colCustomer";
        this.colCustomer.ReadOnly = true;
        // 
        // colType
        // 
        this.colType.HeaderText = "Type";
        this.colType.Name = "colType";
        this.colType.ReadOnly = true;
        // 
        // colStatus
        // 
        this.colStatus.HeaderText = "Statut";
        this.colStatus.Name = "colStatus";
        this.colStatus.ReadOnly = true;
        // 
        // colLastUpdate
        // 
        this.colLastUpdate.HeaderText = "Dernière mise à jour";
        this.colLastUpdate.Name = "colLastUpdate";
        this.colLastUpdate.ReadOnly = true;
        // 
        // StatusBoardForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(684, 361);
        this.Controls.Add(this.dataGridView);
        this.Name = "StatusBoardForm";
        this.Text = "Tableau de Suivi en Temps Réel";
        this.Load += new System.EventHandler(this.StatusBoardForm_Load);
        ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
        this.ResumeLayout(false);

    }
}
