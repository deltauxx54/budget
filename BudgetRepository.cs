using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;

namespace GestionBudgetApp
{
    public class BudgetRepository
    {
        // Lister tous les budgets
        public List<Budget> GetAll()
        {
            var budgets = new List<Budget>();

            using (var conn = DbConnection.GetConnection())
            {
                string query = "SELECT * FROM budgets";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                try
                {
                    conn.Open();
                    MySqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        budgets.Add(new Budget
                        {
                            Id = Convert.ToInt32(reader["id_budget"]),
                            Libelle = reader["libelle"].ToString(),
                            MontantTotal = Convert.ToDecimal(reader["montant_total"]),
                            MontantCons = Convert.ToDecimal(reader["montant_consomme"]),
                            DateDebut = Convert.ToDateTime(reader["date_debut"]),
                            DateFin = Convert.ToDateTime(reader["date_fin"]),
                            Periode = reader["periode"].ToString(),
                            Statut = reader["statut"].ToString(),
                            IdService = Convert.ToInt32(reader["id_service"])
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Erreur lors de la récupération des budgets : " + ex.Message);
                }
            }

            return budgets;
        }

        // Ajouter un nouveau budget
        public void Add(Budget budget)
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = @"INSERT INTO budgets (libelle, montant_total, montant_consomme, periode, date_debut, date_fin, id_service, statut, created_at) 
                                 VALUES (@Libelle, @MontantTotal, @MontantCons, @Periode, @DateDebut, @DateFin, @IdService, @Statut, @CreatedAt)";
                
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Libelle", budget.Libelle);
                cmd.Parameters.AddWithValue("@MontantTotal", budget.MontantTotal);
                cmd.Parameters.AddWithValue("@MontantCons", budget.MontantCons);
                cmd.Parameters.AddWithValue("@DateDebut", budget.DateDebut);
                cmd.Parameters.AddWithValue("@DateFin", budget.DateFin);
                cmd.Parameters.AddWithValue("@Periode", budget.Periode.ToUpper());
                // Par défaut, un nouveau budget est EN_ATTENTE
                cmd.Parameters.AddWithValue("@Statut", "EN_ATTENTE");
                cmd.Parameters.AddWithValue("@IdService", budget.IdService);
                cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception("Erreur lors de l'ajout du budget : " + ex.Message);
                }
            }
        }

        // Modifier un budget existant
        public void Update(Budget budget)
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = @"UPDATE budgets SET 
                                 libelle = @Libelle, 
                                 montant_total = @MontantTotal, 
                                 montant_consomme = @MontantCons, 
                                 date_debut = @DateDebut, 
                                 date_fin = @DateFin, 
                                 periode = @Periode, 
                                 statut = @Statut, 
                                 id_service = @IdService 
                                 WHERE id_budget = @Id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", budget.Id);
                cmd.Parameters.AddWithValue("@Libelle", budget.Libelle);
                cmd.Parameters.AddWithValue("@MontantTotal", budget.MontantTotal);
                cmd.Parameters.AddWithValue("@MontantCons", budget.MontantCons);
                cmd.Parameters.AddWithValue("@DateDebut", budget.DateDebut);
                cmd.Parameters.AddWithValue("@DateFin", budget.DateFin);
                cmd.Parameters.AddWithValue("@Periode", budget.Periode.ToUpper());
                cmd.Parameters.AddWithValue("@Statut", budget.Statut.ToUpper());
                cmd.Parameters.AddWithValue("@IdService", budget.IdService);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception("Erreur lors de la modification du budget : " + ex.Message);
                }
            }
        }

        // Supprimer un budget
        public void Delete(int id)
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = "DELETE FROM budgets WHERE id_budget = @Id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception("Erreur lors de la suppression du budget : " + ex.Message);
                }
            }
        }

        // Récupérer un budget par son ID
        public Budget GetById(int id)
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = "SELECT * FROM budgets WHERE id_budget = @Id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                try
                {
                    conn.Open();
                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        return new Budget
                        {
                            Id = Convert.ToInt32(reader["id_budget"]),
                            Libelle = reader["libelle"].ToString(),
                            MontantTotal = Convert.ToDecimal(reader["montant_total"]),
                            MontantCons = Convert.ToDecimal(reader["montant_consomme"]),
                            DateDebut = Convert.ToDateTime(reader["date_debut"]),
                            DateFin = Convert.ToDateTime(reader["date_fin"]),
                            Periode = reader["periode"].ToString(),
                            Statut = reader["statut"].ToString(),
                            IdService = Convert.ToInt32(reader["id_service"])
                        };
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Erreur lors de la récupération du budget : " + ex.Message);
                }
            }
            return null;
        }


        // Récupérer les budgets par statut
        public List<Budget> GetByStatus(string status)
        {
            var budgets = new List<Budget>();
            using (var conn = DbConnection.GetConnection())
            {
                string query = "SELECT * FROM budgets WHERE statut = @Statut";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Statut", status);

                try
                {
                    conn.Open();
                    MySqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        budgets.Add(new Budget
                        {
                            Id = Convert.ToInt32(reader["id_budget"]),
                            Libelle = reader["libelle"].ToString(),
                            MontantTotal = Convert.ToDecimal(reader["montant_total"]),
                            MontantCons = Convert.ToDecimal(reader["montant_consomme"]),
                            DateDebut = Convert.ToDateTime(reader["date_debut"]),
                            DateFin = Convert.ToDateTime(reader["date_fin"]),
                            Periode = reader["periode"].ToString(),
                            Statut = reader["statut"].ToString(),
                            IdService = Convert.ToInt32(reader["id_service"])
                        });
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Erreur lors de la récupération des budgets par statut : " + ex.Message);
                }
            }
            return budgets;
        }

        // Mettre à jour le statut d'un budget
        public void UpdateStatus(int id, string statut)
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = "UPDATE budgets SET statut = @Statut WHERE id_budget = @Id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Statut", statut);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception("Erreur lors de la mise à jour du statut : " + ex.Message);
                }
            }
        }
    }
}
