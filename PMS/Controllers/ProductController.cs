using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PMS.Data;
using PMS.Models;

namespace PMS.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProductController(ApplicationDbContext context) => _context = context;
        private bool HasRole(string allowed) => allowed.Split(',').Contains(HttpContext.Session.GetString("Role"));

        public IActionResult Index()
        {
            if (!HasRole("Manager,Pharmacist"))
                return RedirectToAction("AccessDenied", "Account");

            var products = _context.Products.Include(p => p.Supplier).ToList();

            ViewBag.ExpiryAlerts = products.Where(p => p.ExpirationDate <= DateTime.Now.AddDays(30) && p.ExpirationDate > DateTime.Now).ToList();
            ViewBag.LowStockAlerts = products.Where(p => p.Stock <= p.MinStock).ToList();

            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!HasRole("Manager,Pharmacist"))
                return RedirectToAction("AccessDenied", "Account");

            ViewBag.Suppliers = _context.Suppliers.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (!HasRole("Manager,Pharmacist"))
                return RedirectToAction("AccessDenied", "Account");

            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Suppliers = _context.Suppliers.ToList();

            return View(product);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!HasRole("Manager,Pharmacist"))
                return RedirectToAction("AccessDenied", "Account");

            var product = _context.Products.Find(id);

            if (product == null)
                return NotFound();

            ViewBag.Suppliers = _context.Suppliers.ToList();

            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (!HasRole("Manager,Pharmacist"))
                return RedirectToAction("AccessDenied", "Account");

            if (ModelState.IsValid)
            {
                _context.Products.Update(product);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Suppliers = _context.Suppliers.ToList();

            return View(product);
        }

        public IActionResult Delete(int id)
        {
            if (!HasRole("Manager"))
                return RedirectToAction("AccessDenied", "Account");

            var product = _context.Products.Find(id);

            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Search(string term)
        {
            if (!HasRole("Manager,Pharmacist"))
                return Json(new { error = "Unauthorized" });

            var results = _context.Products
                .Where(p => p.Name.Contains(term) || (p.ActiveIngredient != null && p.ActiveIngredient.Contains(term)))
                .Select(p => new { p.ProductId, p.Name, p.Price, p.Stock, p.ActiveIngredient })
                .ToList();

            return Json(results);
        }
    }
}