using System;

namespace GestionBudgetApp
{
    public class Budget
    {
        public int Id { get; set; }
        public string Libelle { get; set; }
        public decimal MontantTotal { get; set; }
        public decimal MontantCons { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public string Periode { get; set; } // "MENSUEL" ou "ANNUEL"
        public string Statut { get; set; } // "ACTIF" ou "INACTIF"
        public int IdService { get; set; }
        public DateTime CreatedAt { get; set; }

        // Propriété calculée pour le reste
        public decimal MontantRestant
        {
            get { return MontantTotal - MontantCons; }
        }

        // Constructeur par défaut
        public Budget() 
        {
            CreatedAt = DateTime.Now;
        }

        // Constructeur complet
        public Budget(int id, string libelle, decimal montantTotal, decimal montantCons, DateTime dateDebut, DateTime dateFin, string periode, string statut, int idService)
        {
            Id = id;
            Libelle = libelle;
            MontantTotal = montantTotal;
            MontantCons = montantCons;
            DateDebut = dateDebut;
            DateFin = dateFin;
            Periode = periode;
            Statut = statut;
            IdService = idService;
            CreatedAt = DateTime.Now;
        }
    }
}
