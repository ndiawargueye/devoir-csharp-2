using System.Collections.Generic;
using ComptesApp.Models;

namespace ComptesApp.ViewModels
{
    public class CompteDetailsViewModel
    {
        public string NumeroCompte { get; set; }
        public Compte Compte { get; set; }
        public IEnumerable<Transaction> Transactions { get; set; }
        public int Page { get; set; }
        public int TotalPages { get; set; }
        public string Filter { get; set; } // "All", "Depot", "Retrait"
        public double TotalDepots { get; set; }
        public double TotalRetraits { get; set; }
    }
}
