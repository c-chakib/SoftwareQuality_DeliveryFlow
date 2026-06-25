namespace DeliveryFlowManager.Presentation.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.DataGridView dgvDeliveries;
    private System.Windows.Forms.Button btnCreateInternal;
    private System.Windows.Forms.Button btnCreatePartner;
    private System.Windows.Forms.Button btnCreateReturn;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnDashboard;
    private System.Windows.Forms.Button btnHistory;
    private System.Windows.Forms.Button btnStatusBoard;
    private System.Windows.Forms.Button btnManageCouriers;
    private System.Windows.Forms.Label lblSummary;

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
        this.dgvDeliveries = new System.Windows.Forms.DataGridView();
        this.btnCreateInternal = new System.Windows.Forms.Button();
        this.btnCreatePartner = new System.Windows.Forms.Button();
        this.btnCreateReturn = new System.Windows.Forms.Button();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnDashboard = new System.Windows.Forms.Button();
        this.btnHistory = new System.Windows.Forms.Button();
        this.btnStatusBoard = new System.Windows.Forms.Button();
        this.btnManageCouriers = new System.Windows.Forms.Button();
        this.lblSummary = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)(this.dgvDeliveries)).BeginInit();
        this.SuspendLayout();
        // 
        // dgvDeliveries
        // 
        this.dgvDeliveries.AllowUserToAddRows = false;
        this.dgvDeliveries.AllowUserToDeleteRows = false;
        this.dgvDeliveries.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.dgvDeliveries.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvDeliveries.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvDeliveries.Location = new System.Drawing.Point(12, 110);
        this.dgvDeliveries.Name = "dgvDeliveries";
        this.dgvDeliveries.ReadOnly = true;
        this.dgvDeliveries.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvDeliveries.Size = new System.Drawing.Size(760, 290);
        this.dgvDeliveries.TabIndex = 0;
        this.dgvDeliveries.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvDeliveries_CellDoubleClick);
        this.dgvDeliveries.SelectionChanged += new System.EventHandler(this.DgvDeliveries_SelectionChanged);
        // 
        // btnCreateInternal
        // 
        this.btnCreateInternal.Location = new System.Drawing.Point(12, 12);
        this.btnCreateInternal.Name = "btnCreateInternal";
        this.btnCreateInternal.Size = new System.Drawing.Size(120, 40);
        this.btnCreateInternal.TabIndex = 1;
        this.btnCreateInternal.Text = "Livraison Interne";
        this.btnCreateInternal.UseVisualStyleBackColor = true;
        this.btnCreateInternal.Click += new System.EventHandler(this.BtnCreateInternal_Click);
        // 
        // btnCreatePartner
        // 
        this.btnCreatePartner.Location = new System.Drawing.Point(138, 12);
        this.btnCreatePartner.Name = "btnCreatePartner";
        this.btnCreatePartner.Size = new System.Drawing.Size(120, 40);
        this.btnCreatePartner.TabIndex = 2;
        this.btnCreatePartner.Text = "Livraison Partenaire";
        this.btnCreatePartner.UseVisualStyleBackColor = true;
        this.btnCreatePartner.Click += new System.EventHandler(this.BtnCreatePartner_Click);
        // 
        // btnCreateReturn
        // 
        this.btnCreateReturn.Location = new System.Drawing.Point(264, 12);
        this.btnCreateReturn.Name = "btnCreateReturn";
        this.btnCreateReturn.Size = new System.Drawing.Size(120, 40);
        this.btnCreateReturn.TabIndex = 3;
        this.btnCreateReturn.Text = "Retour Client";
        this.btnCreateReturn.UseVisualStyleBackColor = true;
        this.btnCreateReturn.Click += new System.EventHandler(this.BtnCreateReturn_Click);
        // 
        // btnSave
        // 
        this.btnSave.Location = new System.Drawing.Point(390, 12);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(120, 40);
        this.btnSave.TabIndex = 4;
        this.btnSave.Text = "Sauvegarder";
        this.btnSave.UseVisualStyleBackColor = true;
        this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
        // 
        // btnDashboard
        // 
        this.btnDashboard.Location = new System.Drawing.Point(516, 12);
        this.btnDashboard.Name = "btnDashboard";
        this.btnDashboard.Size = new System.Drawing.Size(120, 40);
        this.btnDashboard.TabIndex = 5;
        this.btnDashboard.Text = "Tableau de bord";
        this.btnDashboard.UseVisualStyleBackColor = true;
        this.btnDashboard.Click += new System.EventHandler(this.BtnDashboard_Click);
        // 
        // btnHistory
        // 
        this.btnHistory.Location = new System.Drawing.Point(642, 12);
        this.btnHistory.Name = "btnHistory";
        this.btnHistory.Size = new System.Drawing.Size(120, 40);
        this.btnHistory.TabIndex = 6;
        this.btnHistory.Text = "Historique";
        this.btnHistory.UseVisualStyleBackColor = true;
        this.btnHistory.Click += new System.EventHandler(this.BtnHistory_Click);
        // 
        // btnStatusBoard
        // 
        this.btnStatusBoard.Location = new System.Drawing.Point(12, 58);
        this.btnStatusBoard.Name = "btnStatusBoard";
        this.btnStatusBoard.Size = new System.Drawing.Size(150, 40);
        this.btnStatusBoard.TabIndex = 7;
        this.btnStatusBoard.Text = "Tableau de Suivi";
        this.btnStatusBoard.UseVisualStyleBackColor = true;
        this.btnStatusBoard.Click += new System.EventHandler(this.BtnStatusBoard_Click);
        // 
        // btnManageCouriers
        // 
        this.btnManageCouriers.Location = new System.Drawing.Point(168, 58);
        this.btnManageCouriers.Name = "btnManageCouriers";
        this.btnManageCouriers.Size = new System.Drawing.Size(150, 40);
        this.btnManageCouriers.TabIndex = 8;
        this.btnManageCouriers.Text = "Gérer les Coursiers";
        this.btnManageCouriers.UseVisualStyleBackColor = true;
        this.btnManageCouriers.Click += new System.EventHandler(this.BtnManageCouriers_Click);
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(784, 450);
        // 
        // lblSummary
        // 
        this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
        this.lblSummary.ForeColor = System.Drawing.Color.Navy;
        this.lblSummary.Location = new System.Drawing.Point(12, 412);
        this.lblSummary.Name = "lblSummary";
        this.lblSummary.Size = new System.Drawing.Size(760, 28);
        this.lblSummary.TabIndex = 9;
        this.lblSummary.Text = "Sélectionnez une livraison pour voir le résumé...";
        this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(784, 450);
        this.Controls.Add(this.lblSummary);
        this.Controls.Add(this.btnManageCouriers);
        this.Controls.Add(this.btnStatusBoard);
        this.Controls.Add(this.btnHistory);
        this.Controls.Add(this.btnDashboard);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnCreateReturn);
        this.Controls.Add(this.btnCreatePartner);
        this.Controls.Add(this.btnCreateInternal);
        this.Controls.Add(this.dgvDeliveries);
        this.Name = "MainForm";
        this.Text = "DeliveryFlowManager - Groupe MIAGE (N. Bellarab, C. Cheikhi, S. El Khatib)";
        ((System.ComponentModel.ISupportInitialize)(this.dgvDeliveries)).EndInit();
        this.ResumeLayout(false);

    }
}
