using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GestionBudgetApp
{
    public partial class FormBudgetValidation : Form
    {
        private BudgetRepository _repository;

        public FormBudgetValidation()
        {
            InitializeComponent();
            _repository = new BudgetRepository();
            LoadPendingBudgets();
        }

        private void LoadPendingBudgets()
        {
            try
            {
                List<Budget> pendingBudgets = _repository.GetByStatus("EN_ATTENTE");
                dgvBudgets.DataSource = pendingBudgets;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des budgets : " + ex.Message);
            }
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            if (dgvBudgets.SelectedRows.Count > 0)
            {
                var selectedBudget = (Budget)dgvBudgets.SelectedRows[0].DataBoundItem;
                if (MessageBox.Show($"Voulez-vous valider le budget '{selectedBudget.Libelle}' ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        _repository.UpdateStatus(selectedBudget.Id, "ACTIF");
                        MessageBox.Show("Budget validé avec succès.");
                        LoadPendingBudgets();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur : " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un budget.");
            }
        }

        private void btnRefuser_Click(object sender, EventArgs e)
        {
            if (dgvBudgets.SelectedRows.Count > 0)
            {
                var selectedBudget = (Budget)dgvBudgets.SelectedRows[0].DataBoundItem;
                if (MessageBox.Show($"Voulez-vous refuser le budget '{selectedBudget.Libelle}' ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        _repository.UpdateStatus(selectedBudget.Id, "REFUSE");
                        MessageBox.Show("Budget refusé.");
                        LoadPendingBudgets();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur : " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un budget.");
            }
        }
    }
}
