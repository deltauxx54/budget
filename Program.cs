using System;
using System.Windows.Forms;

namespace GestionBudgetApp
{
    internal static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Test de connexion à la base de données
            if (!DbConnection.TestConnection())
            {
                MessageBox.Show(
                    "Impossible de se connecter à la base de données MySQL.\n\n" +
                    "Veuillez vérifier que :\n" +
                    "1. WAMP est démarré (icône verte)\n" +
                    "2. La base de données 'suivi' existe\n" +
                    "3. MySQL est accessible sur le port 3306",
                    "Erreur de connexion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            // Mise à jour du schéma
            DbConnection.EnsureSchemaUpdate();
            
            Application.Run(new FormBudget());
        }
    }
}
