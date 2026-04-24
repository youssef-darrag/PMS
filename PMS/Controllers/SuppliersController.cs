using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PMS.Data;
using PMS.Models;

namespace PMS.Controllers
{
    public class SuppliersController : Controller
    {
        private readonly ApplicationDbContext _context;
        public SuppliersController(ApplicationDbContext context) => _context = context;

        private bool IsManager() => HttpContext.Session.GetString("Role") == "Manager";

        public IActionResult Index()
        {
            if (!IsManager())
                return RedirectToAction("AccessDenied", "Account");

            var suppliers = _context.Suppliers.Include(s => s.Products).ToList();

            return View(suppliers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsManager())
                return RedirectToAction("AccessDenied", "Account");

            return View();
        }

        [HttpPost]
        public IActionResult Create(Supplier supplier)
        {
            if (!IsManager())
                return RedirectToAction("AccessDenied", "Account");

            if (ModelState.IsValid)
            {
                _context.Suppliers.Add(supplier);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(supplier);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!IsManager())
                return RedirectToAction("AccessDenied", "Account");

            var supplier = _context.Suppliers.Find(id);

            if (supplier == null)
                return NotFound();

            return View(supplier);
        }

        [HttpPost]
        public IActionResult Edit(Supplier supplier)
        {
            if (!IsManager())
                return RedirectToAction("AccessDenied", "Account");

            if (ModelState.IsValid)
            {
                _context.Suppliers.Update(supplier);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(supplier);
        }

        public IActionResult Delete(int id)
        {
            if (!IsManager())
                return RedirectToAction("AccessDenied", "Account");

            var supplier = _context.Suppliers.Find(id);

            if (supplier != null)
            {
                _context.Suppliers.Remove(supplier);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
