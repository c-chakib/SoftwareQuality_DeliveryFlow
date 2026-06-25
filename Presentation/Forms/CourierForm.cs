using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DeliveryFlowManager.Domain.Entities;
using DeliveryFlowManager.Domain.Enums;
using DeliveryFlowManager.Shared.Extensions;

namespace DeliveryFlowManager.Presentation.Forms
{
    /// <summary>
    /// Formulaire de gestion des coursiers.
    /// </summary>
    public partial class CourierForm : Form
    {
        private static readonly List<Courier> _couriers = new()
        {
            new Courier { Id = Guid.NewGuid(), FullName = "Jean Dupont", Type = CourierType.Internal, IsAvailable = true },
            new Courier { Id = Guid.NewGuid(), FullName = "Alice Martin", Type = CourierType.Partner, IsAvailable = true },
            new Courier { Id = Guid.NewGuid(), FullName = "Thomas Bernard", Type = CourierType.Internal, IsAvailable = false }
        };

        public CourierForm()
        {
            InitializeComponent();
        }

        private void CourierForm_Load(object sender, EventArgs e)
        {
            cmbType.DataSource = Enum.GetValues(typeof(CourierType));
            RefreshList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var name = txtName.Text.Trim();
                var type = cmbType.SelectedItem is CourierType courierType ? courierType : CourierType.Internal;

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Le nom est obligatoire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var courier = new Courier { Id = Guid.NewGuid(), FullName = name, Type = type, IsAvailable = true };
                _couriers.Add(courier);
                MessageBox.Show($"Coursier ajouté : {courier.FullName}", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshList();
                txtName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshList()
        {
            listBoxCouriers.Items.Clear();
            foreach (var courier in _couriers)
            {
                var availability = courier.IsAvailable ? "Disponible" : "Occupé";
                listBoxCouriers.Items.Add($"{courier.FullName} [{courier.Type.ToLabel()}] [{availability}]");
            }
        }
    }
}