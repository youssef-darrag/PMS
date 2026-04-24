using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PMS.Data;
using PMS.Models;

namespace PMS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context) => _context = context;

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(role))
                return RedirectToAction("Login", "Account");

            ViewBag.Role = role;
            ViewBag.FullName = HttpContext.Session.GetString("FullName");

            var products = _context.Products.Include(p => p.Supplier).ToList();

            var activeAlerts = _context.Alerts.Where(a => !a.Resolved).ToList();

            foreach (var p in products)
            {
                if (p.ExpirationDate <= DateTime.Now.AddDays(30) && p.ExpirationDate > DateTime.Now)
                {
                    bool expiryAlertExists = activeAlerts.Any(a => a.ProductId == p.ProductId && a.Type == "Expiry");

                    if (!expiryAlertExists)
                    {
                        _context.Alerts.Add(new Alert
                        {
                            Type = "Expiry",
                            Message = $"ينتهي صلاحية {p.Name} في {p.ExpirationDate.ToShortDateString()}",
                            Priority = p.ExpirationDate <= DateTime.Now.AddDays(7) ? "High" : "Medium",
                            ProductId = p.ProductId,
                            AlertDate = DateTime.Now,
                            Resolved = false
                        });
                    }
                }
                else
                {
                    var existingExpiryAlert = activeAlerts.FirstOrDefault(a => a.ProductId == p.ProductId && a.Type == "Expiry");

                    if (existingExpiryAlert != null && !existingExpiryAlert.Resolved)
                    {
                        existingExpiryAlert.Resolved = true;
                    }
                }

                if (p.Stock <= p.MinStock)
                {
                    bool lowStockAlertExists = activeAlerts.Any(a => a.ProductId == p.ProductId && a.Type == "LowStock");

                    if (!lowStockAlertExists)
                    {
                        _context.Alerts.Add(new Alert
                        {
                            Type = "LowStock",
                            Message = $"المخزون منخفض لـ {p.Name} (المتبقي {p.Stock})",
                            Priority = p.Stock <= p.MinStock ? "High" : "Medium",
                            ProductId = p.ProductId,
                            AlertDate = DateTime.Now,
                            Resolved = false
                        });
                    }
                }
                else
                {
                    var existingLowStockAlert = activeAlerts.FirstOrDefault(a => a.ProductId == p.ProductId && a.Type == "LowStock");

                    if (existingLowStockAlert != null && !existingLowStockAlert.Resolved)
                    {
                        existingLowStockAlert.Resolved = true;
                    }
                }
            }

            _context.SaveChanges();

            ViewBag.Alerts = _context.Alerts.Include(a => a.Product).Where(a => !a.Resolved).ToList();

            return View();
        }
    }
}
