using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ComptesApp.Data;
using ComptesApp.ViewModels;
using System.Linq;

namespace ComptesApp.Controllers
{
    public class CompteController : Controller
    {
        private readonly AppDbContext _ctx;
        private const int PageSize = 5;

        public CompteController(AppDbContext ctx)
        {
            _ctx = ctx;
        }

        [HttpGet]
        public IActionResult Details(string numeroCompte, int page = 1, string filter = "All")
        {
            var vm = new CompteDetailsViewModel
            {
                NumeroCompte = numeroCompte,
                Page = page,
                Filter = filter
            };

            if (string.IsNullOrWhiteSpace(numeroCompte))
                return View(vm);

            var compte = _ctx.Comptes
                .Include(c => c.Transactions)
                .FirstOrDefault(c => c.NumeroCompte == numeroCompte);

            if (compte == null)
                return View(vm);

            vm.Compte = compte;
            var query = compte.Transactions.AsQueryable();

            if (filter == "Depot") query = query.Where(t => t.Type == "Depot");
            if (filter == "Retrait") query = query.Where(t => t.Type == "Retrait");

            var totalTransactions = query.Count();
            vm.TotalPages = (int)System.Math.Ceiling(totalTransactions / (double)PageSize);
            vm.Transactions = query
                .OrderByDescending(t => t.Date)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            vm.TotalDepots = compte.Transactions.Where(t => t.Type == "Depot").Sum(t => t.Montant);
            vm.TotalRetraits = compte.Transactions.Where(t => t.Type == "Retrait").Sum(t => t.Montant);

            return View(vm);
        }
    }
}
