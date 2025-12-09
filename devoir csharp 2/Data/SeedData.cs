using System;
using System.Linq;
using ComptesApp.Models;

namespace ComptesApp.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext ctx)
        {
            if (ctx.Comptes.Any()) return;

            var rnd = new Random();
            for (int i = 1; i <= 5; i++)
            {
                var compte = new Compte
                {
                    NumeroCompte = $"ACC{1000 + i}",
                    Nom = $"Client{i}",
                    Solde = Math.Round(rnd.Next(20000, 100000), 2)
                };
                ctx.Comptes.Add(compte);
                ctx.SaveChanges();

                for (int t = 0; t < 15; t++)
                {
                    bool isDepot = rnd.NextDouble() > 0.4;
                    double montant = Math.Round(rnd.Next(1000, 20000), 2);
                    var trans = new Transaction
                    {
                        Type = isDepot ? "Depot" : "Retrait",
                        Montant = montant,
                        Date = DateTime.Now.AddDays(-rnd.Next(0, 365)),
                        CompteId = compte.Id
                    };
                    ctx.Transactions.Add(trans);
                    if (trans.Type == "Depot") compte.Solde += montant;
                    else compte.Solde -= montant;
                }

                ctx.SaveChanges();
            }
        }
    }
}
