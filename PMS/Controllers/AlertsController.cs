using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PMS.Data;

namespace PMS.Controllers
{
    public class AlertsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AlertsController(ApplicationDbContext context) => _context = context;

        private bool HasAccess() => HttpContext.Session.GetString("Role") == "Manager" || HttpContext.Session.GetString("Role") == "Pharmacist";

        public IActionResult Index()
        {
            if (!HasAccess())
                return RedirectToAction("AccessDenied", "Account");

            var alerts = _context.Alerts
                .Include(a => a.Product)
                .Where(a => !a.Resolved)
                .OrderByDescending(a => a.Priority)
                .ThenByDescending(a => a.AlertDate)
                .ToList();

            return View(alerts);
        }

        public IActionResult Resolve(int id)
        {
            if (!HasAccess())return RedirectToAction("AccessDenied", "Account");

            var alert = _context.Alerts.Find(id);

            if (alert != null)
            {
                alert.Resolved = true;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult History()
        {
            if (!HasAccess())
                return RedirectToAction("AccessDenied", "Account");

            var alerts = _context.Alerts
                .Include(a => a.Product)
                .OrderByDescending(a => a.AlertDate)
                .Take(100)
                .ToList();

            return View(alerts);
        }
    }
}
