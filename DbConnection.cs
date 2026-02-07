using System;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace GestionBudgetApp
{
    public static class DbConnection
    {
        // Récupère la chaîne de connexion depuis App.config
        private static readonly string connectionString = ConfigurationManager.ConnectionStrings["SuiviDepensesDB"].ConnectionString;

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        // Méthode utilitaire pour tester la connexion
        public static bool TestConnection()
        {
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        // Met à jour le schéma de la base de données
        public static void EnsureSchemaUpdate()
        {
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    // Mise à jour de la colonne statut pour inclure les nouveaux états
                    string query = "ALTER TABLE budgets MODIFY COLUMN statut ENUM('EN_ATTENTE', 'VALIDE', 'REFUSE', 'ACTIF', 'INACTIF') NOT NULL DEFAULT 'EN_ATTENTE'";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Mettre à jour les anciens statuts 'ACTIF' vers 'VALIDE' pour cohérence
                    string updateQuery = "UPDATE budgets SET statut = 'VALIDE' WHERE statut = 'ACTIF'";
                    using (var cmd = new MySqlCommand(updateQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception)
                {
                    // On ignore les erreurs ici (si la colonne est déjà ok ou autre souci mineur)
                }
            }
        }
    }
}
