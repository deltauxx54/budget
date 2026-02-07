using System;
using System.Windows.Forms;

namespace GestionBudgetApp
{
    public partial class FormBudgetProposal : Form
    {
        private BudgetRepository _repository;

        public FormBudgetProposal()
        {
            InitializeComponent();
            _repository = new BudgetRepository();
            LoadServices();
        }

        private void LoadServices()
        {
            // Assuming we have a ServiceRepository or just hardcoding for now/fetching from DB
            // For now, let's just populate with the enum/strings from the DB structure
            // In a real app, we'd fetch from 'services' table.
            
            // Simulating services fetch or manual add based on database.sql
            cmbService.Items.Add(new ComboBoxItem { Value = 1, Text = "Direction Générale" });
            cmbService.Items.Add(new ComboBoxItem { Value = 2, Text = "Informatique" });
            cmbService.Items.Add(new ComboBoxItem { Value = 3, Text = "Marketing" });
            cmbService.Items.Add(new ComboBoxItem { Value = 4, Text = "Ressources Humaines" });
            cmbService.SelectedIndex = 0;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLibelle.Text) || numMontant.Value <= 0)
            {
                MessageBox.Show("Veuillez remplir correctement tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var budget = new Budget
                {
                    Libelle = txtLibelle.Text,
                    MontantTotal = numMontant.Value,
                    DateDebut = dtpDebut.Value,
                    DateFin = dtpFin.Value,
                    Periode = cmbPeriode.SelectedItem.ToString(),
                    IdService = (cmbService.SelectedItem as ComboBoxItem).Value,
                    MontantCons = 0,
                    Statut = "EN_ATTENTE" // Explicitly handled in Repo but good to be clear
                };

                _repository.Add(budget);
                MessageBox.Show("Budget soumis avec succès ! Il est maintenant en attente de validation.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la soumission : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Helper class for ComboBox
    public class ComboBoxItem
    {
        public int Value { get; set; }
        public string Text { get; set; }
        public override string ToString() { return Text; }
    }
}
