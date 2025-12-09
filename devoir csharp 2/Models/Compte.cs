namespace ComptesApp.Models
{
    public class Compte
    {
        public int Id { get; set; }
        public string NumeroCompte { get; set; }
        public string Nom { get; set; }
        public double Solde { get; set; }
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
