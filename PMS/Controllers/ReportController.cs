using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PMS.Data;

namespace PMS.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ReportController(ApplicationDbContext context) => _context = context;
        private bool HasRole(string allowed) => allowed.Split(',').Contains(HttpContext.Session.GetString("Role"));

        public IActionResult Sales(DateTime? from, DateTime? to)
        {
            if (!HasRole("Manager,Pharmacist"))
                return RedirectToAction("AccessDenied", "Account");

            var query = _context.Sales
                .Include(s => s.SaleItems)
                .ThenInclude(si => si.Product)
                .Include(s => s.User)
                .AsQueryable();

            if (from.HasValue)
                query = query.Where(s => s.SaleDate >= from);

            if (to.HasValue)
                query = query.Where(s => s.SaleDate <= to);

            var sales = query.OrderByDescending(s => s.SaleDate).ToList();

            ViewBag.TotalSales = sales.Sum(s => s.TotalAmount);
            ViewBag.TotalTransactions = sales.Count;

            return View(sales);
        }

        public IActionResult LowStock()
        {
            if (!HasRole("Manager,Pharmacist"))
                return RedirectToAction("AccessDenied", "Account");

            var products = _context.Products
                .Where(p => p.Stock <= p.MinStock)
                .OrderBy(p => p.Stock)
                .ToList();

            return View(products);
        }

        public IActionResult Expiry()
        {
            if (!HasRole("Manager,Pharmacist"))
                return RedirectToAction("AccessDenied", "Account");

            var products = _context.Products
                .Where(p => p.ExpirationDate <= DateTime.Now.AddDays(30))
                .OrderBy(p => p.ExpirationDate)
                .ToList();

            return View(products);
        }

        public IActionResult Damages(DateTime? from, DateTime? to)
        {
            if (!HasRole("Manager"))
                return RedirectToAction("AccessDenied", "Account");

            var query = _context.DamageRecords
                .Include(d => d.Product)
                .Include(d => d.ReportedBy)
                .Where(d => d.Status == "Approved")
                .AsQueryable();

            if (from.HasValue)
                query = query.Where(d => d.DamageDate >= from);

            if (to.HasValue)
                query = query.Where(d => d.DamageDate <= to);

            var damages = query.ToList();

            ViewBag.TotalCost = damages.Sum(d => d.Cost);

            return View(damages);
        }

        public IActionResult SupplierPerformance()
        {
            if (!HasRole("Manager"))
                return RedirectToAction("AccessDenied", "Account");

            var suppliers = _context.Suppliers.ToList();

            return View(suppliers);
        }
    }
}
