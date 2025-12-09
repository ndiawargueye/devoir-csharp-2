using System;

namespace ComptesApp.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public string Type { get; set; } // "Depot" ou "Retrait"
        public double Montant { get; set; }
        public DateTime Date { get; set; }
        public int CompteId { get; set; }
        public Compte Compte { get; set; }
    }
}
