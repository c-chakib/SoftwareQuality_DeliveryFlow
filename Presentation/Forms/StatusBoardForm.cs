using System;
using System.Windows.Forms;
using DeliveryFlowManager.Application.Observers;

namespace DeliveryFlowManager.Presentation.Forms
{
    /// <summary>
    /// Formulaire du tableau de suivi en temps réel.
    /// </summary>
    public partial class StatusBoardForm : Form
    {
        private readonly StatusBoardObserver _statusBoardObserver;

        public StatusBoardForm(StatusBoardObserver statusBoardObserver)
        {
            InitializeComponent();
            _statusBoardObserver = statusBoardObserver;
            _statusBoardObserver.BoardUpdated += OnBoardUpdated;
        }

        private void StatusBoardForm_Load(object sender, EventArgs e)
        {
            RefreshBoard();
        }

        private void OnBoardUpdated(object? sender, StatusBoardEntry e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnBoardUpdated(sender, e)));
                return;
            }

            RefreshBoard();
        }

        private void RefreshBoard()
        {
            dataGridView.Rows.Clear();
            foreach (var entry in _statusBoardObserver.ActiveDeliveries)
            {
                dataGridView.Rows.Add(
                    entry.Reference,
                    entry.CustomerName,
                    entry.Type,
                    entry.Status,
                    entry.LastUpdate.ToString("dd/MM/yyyy HH:mm")
                );
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _statusBoardObserver.BoardUpdated -= OnBoardUpdated;
            base.OnFormClosing(e);
        }
    }
}