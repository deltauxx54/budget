using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Guna.UI2.WinForms;

namespace GestionBudgetApp
{
    public partial class FormBudget : Form
    {
        private BudgetRepository repository;
        private int? selectedBudgetId = null;

        // Pour permettre le déplacement de la fenêtre via la barre de titre
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        public FormBudget()
        {
            InitializeComponent();
            repository = new BudgetRepository();
            
            // Événements
            this.Load += FormBudget_Load;
            this.btnAdd.Click += BtnAdd_Click;
            this.btnEdit.Click += BtnEdit_Click;
            this.btnDelete.Click += BtnDelete_Click;
            this.btnAccepter.Click += BtnAccepter_Click;
            this.btnRefuser.Click += BtnRefuser_Click;
            this.chkAdminMode.CheckedChanged += ChkAdminMode_CheckedChanged;
            this.dgvBudgets.SelectionChanged += DgvBudgets_SelectionChanged;
            this.cmbPeriode.SelectedIndexChanged += CmbPeriode_SelectedIndexChanged;
            
            // Événement pour déplacer la fenêtre
            this.panelTitleBar.MouseDown += PanelTitleBar_MouseDown;
            this.lblTitleBar.MouseDown += PanelTitleBar_MouseDown;
        }
        
        private void PanelTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void FormBudget_Load(object sender, EventArgs e)
        {
            ApplyDesign();
            LoadServices();
            RefreshGrid();
            ResetForm();
        }

        private void ApplyDesign()
        {
            // Les contrôles Guna sont déjà stylisés via le Designer ou ont des propriétés par défaut modernes.
            // On peut affiner ici si besoin.
            
            // Background général
            this.BackColor = Color.WhiteSmoke;

            // Header Grid personnalisé si besoin, mais Guna a ThemeStyle
            dgvBudgets.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255); // Exemple de couleur Guna défaut
            dgvBudgets.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 10.5F);
        }

        // Chargement factice des services (Dans un cas réel, ça viendrait de la BDD)
        private void LoadServices()
        {
            // Simuler des services pour l'exemple si la DB est vide ou pas connectée au Repository Service
            // Idéalement : ServiceRepository.GetAll()
            Dictionary<int, string> services = new Dictionary<int, string>();
            services.Add(1, "Direction Générale");
            services.Add(2, "Informatique");
            services.Add(3, "Marketing");

            cmbService.DataSource = new BindingSource(services, null);
            cmbService.DisplayMember = "Value";
            cmbService.ValueMember = "Key";
        }

        private void RefreshGrid()
        {
            try
            {
                var budgets = repository.GetAll();
                dgvBudgets.DataSource = budgets;
                
                // Masquer les colonnes inutiles si nécessaire
                if (dgvBudgets.Columns["Id"] != null) dgvBudgets.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des données : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetForm()
        {
            txtLibelle.Clear();
            numMontant.Value = 0;
            cmbPeriode.SelectedIndex = 0; // Mensuel par défaut
            dtpDebut.Value = DateTime.Now;
            dtpFin.Value = DateTime.Now.AddMonths(1);
            if (cmbService.Items.Count > 0) cmbService.SelectedIndex = 0;
            
            selectedBudgetId = null;
            btnAdd.Enabled = true;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
            btnAccepter.Visible = false;
            btnRefuser.Visible = false;
        }

        // Gestion de la sélection automatique des dates
        private void CmbPeriode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPeriode.SelectedItem == null) return;

            string periode = cmbPeriode.SelectedItem.ToString();
            DateTime now = DateTime.Now;

            if (periode == "Mensuel")
            {
                // Premier jour du mois courant
                dtpDebut.Value = new DateTime(now.Year, now.Month, 1);
                // Dernier jour du mois courant
                dtpFin.Value = dtpDebut.Value.AddMonths(1).AddDays(-1);
            }
            else if (periode == "Annuel")
            {
                // Premier jour de l'année
                dtpDebut.Value = new DateTime(now.Year, 1, 1);
                // Dernier jour de l'année
                dtpFin.Value = new DateTime(now.Year, 12, 31);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new FormBudgetProposal())
            {
                if (form.ShowDialog() == DialogResult.OK || true) 
                {
                    RefreshGrid();
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedBudgetId.HasValue && ValidateForm())
            {
                try
                {
                    decimal currentConso = 0;
                    if (dgvBudgets.SelectedRows.Count > 0)
                    {
                        currentConso = Convert.ToDecimal(dgvBudgets.SelectedRows[0].Cells["MontantCons"].Value);
                    }

                    if (numMontant.Value < currentConso)
                    {
                        MessageBox.Show($"Impossible de réduire le budget en dessous du montant déjà consommé ({currentConso:C}).", 
                                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }


                    string currentStatus = "EN_ATTENTE"; 
                    if (dgvBudgets.SelectedRows.Count > 0 && dgvBudgets.SelectedRows[0].Cells["Statut"].Value != null)
                    {
                        currentStatus = dgvBudgets.SelectedRows[0].Cells["Statut"].Value.ToString();
                    }

                    Budget budget = new Budget
                    {
                        Id = selectedBudgetId.Value,
                        Libelle = txtLibelle.Text,
                        MontantTotal = numMontant.Value,
                        MontantCons = currentConso,
                        DateDebut = dtpDebut.Value,
                        DateFin = dtpFin.Value,
                        Periode = cmbPeriode.SelectedItem.ToString(),
                        Statut = currentStatus, // Conserver le statut existant
                        IdService = (int)cmbService.SelectedValue
                    };

                    repository.Update(budget);
                    MessageBox.Show("Budget modifié avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedBudgetId.HasValue)
            {
                if (MessageBox.Show("Voulez-vous vraiment supprimer ce budget ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        repository.Delete(selectedBudgetId.Value);
                        RefreshGrid();
                        ResetForm();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnAccepter_Click(object sender, EventArgs e)
        {
            UpdateBudgetStatus("VALIDE");
        }

        private void BtnRefuser_Click(object sender, EventArgs e)
        {
            UpdateBudgetStatus("REFUSE");
        }

        private void UpdateBudgetStatus(string newStatus)
        {
            if (selectedBudgetId.HasValue)
            {
                try
                {
                    var row = dgvBudgets.SelectedRows[0];
                    Budget budget = new Budget
                    {
                        Id = selectedBudgetId.Value,
                        Libelle = txtLibelle.Text, // Ou row.Cells["Libelle"].Value
                        MontantTotal = numMontant.Value,
                        MontantCons = Convert.ToDecimal(row.Cells["MontantCons"].Value),
                        DateDebut = dtpDebut.Value,
                        DateFin = dtpFin.Value,
                        Periode = cmbPeriode.SelectedItem.ToString(),
                        Statut = newStatus,
                        IdService = (int)cmbService.SelectedValue
                    };

                    repository.Update(budget);
                    MessageBox.Show($"Budget {newStatus.ToLower()} avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ChkAdminMode_CheckedChanged(object sender, EventArgs e)
        {
            UpdateApprovalButtons();
        }

        private void UpdateApprovalButtons()
        {
             bool isAdmin = chkAdminMode.Checked;
             
             // Si admin, on affiche le bouton pour ouvrir l'interface de validation
             if (isAdmin)
             {
                 if (btnOpenValidation == null)
                 {
                     btnOpenValidation = new Button();
                     btnOpenValidation.Text = "Validation Admin";
                     btnOpenValidation.Size = new Size(150, 40);
                     btnOpenValidation.Location = new Point(this.Width - 180, 10); // Position approximative
                     btnOpenValidation.BackColor = Color.Orange;
                     btnOpenValidation.Click += (s, ev) => 
                     {
                         using (var form = new FormBudgetValidation())
                         {
                             form.ShowDialog();
                             RefreshGrid();
                         }
                     };
                     this.Controls.Add(btnOpenValidation);
                     btnOpenValidation.BringToFront();
                 }
                 btnOpenValidation.Visible = true;
             }
             else
             {
                 if (btnOpenValidation != null)
                     btnOpenValidation.Visible = false;
             }

             // On cache les anciens boutons d'acceptation directe sur la grille
             btnAccepter.Visible = false;
             btnRefuser.Visible = false;
        }

        private Button btnOpenValidation;

        private void DgvBudgets_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBudgets.SelectedRows.Count > 0)
            {
                var row = dgvBudgets.SelectedRows[0];
                selectedBudgetId = (int)row.Cells["Id"].Value;

                txtLibelle.Text = row.Cells["Libelle"].Value.ToString();
                numMontant.Value = Convert.ToDecimal(row.Cells["MontantTotal"].Value);
                dtpDebut.Value = Convert.ToDateTime(row.Cells["DateDebut"].Value);
                dtpFin.Value = Convert.ToDateTime(row.Cells["DateFin"].Value);
                
                // For combo box, ensure item exists or just set text/value logic
                // GunaComboBox might need index or SelectedItem set carefully
                string periode = row.Cells["Periode"].Value.ToString();
                if (cmbPeriode.Items.Contains(periode))
                {
                    cmbPeriode.SelectedItem = periode;
                }
                
                if (row.Cells["IdService"].Value != null)
                {
                    cmbService.SelectedValue = row.Cells["IdService"].Value;
                }

                btnAdd.Enabled = false;
                btnEdit.Enabled = true;
                btnDelete.Enabled = true;
                
                UpdateApprovalButtons();
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtLibelle.Text))
            {
                MessageBox.Show("Le libellé est obligatoire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (numMontant.Value <= 0)
            {
                MessageBox.Show("Le montant doit être supérieur à 0.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbService.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un service.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
