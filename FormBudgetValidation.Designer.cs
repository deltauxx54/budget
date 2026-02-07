namespace GestionBudgetApp
{
    partial class FormBudgetValidation
    {
        private System.ComponentModel.IContainer components = null;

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
            this.dgvBudgets = new System.Windows.Forms.DataGridView();
            this.btnValider = new System.Windows.Forms.Button();
            this.btnRefuser = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBudgets)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvBudgets
            // 
            this.dgvBudgets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBudgets.Location = new System.Drawing.Point(12, 50);
            this.dgvBudgets.MultiSelect = false;
            this.dgvBudgets.Name = "dgvBudgets";
            this.dgvBudgets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBudgets.Size = new System.Drawing.Size(760, 300);
            this.dgvBudgets.TabIndex = 0;
            // 
            // btnValider
            // 
            this.btnValider.BackColor = System.Drawing.Color.LightGreen;
            this.btnValider.Location = new System.Drawing.Point(12, 360);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(120, 40);
            this.btnValider.TabIndex = 1;
            this.btnValider.Text = "Valider";
            this.btnValider.UseVisualStyleBackColor = false;
            this.btnValider.Click += new System.EventHandler(this.btnValider_Click);
            // 
            // btnRefuser
            // 
            this.btnRefuser.BackColor = System.Drawing.Color.LightSalmon;
            this.btnRefuser.Location = new System.Drawing.Point(150, 360);
            this.btnRefuser.Name = "btnRefuser";
            this.btnRefuser.Size = new System.Drawing.Size(120, 40);
            this.btnRefuser.TabIndex = 2;
            this.btnRefuser.Text = "Refuser";
            this.btnRefuser.UseVisualStyleBackColor = false;
            this.btnRefuser.Click += new System.EventHandler(this.btnRefuser_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(12, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(278, 24);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "Validation des Budgets";
            // 
            // FormBudgetValidation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 420);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnRefuser);
            this.Controls.Add(this.btnValider);
            this.Controls.Add(this.dgvBudgets);
            this.Name = "FormBudgetValidation";
            this.Text = "Validation des Budgets";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.dgvBudgets)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvBudgets;
        private System.Windows.Forms.Button btnValider;
        private System.Windows.Forms.Button btnRefuser;
        private System.Windows.Forms.Label lblTitle;
    }
}
