using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PMS.Data;
using PMS.Models;

namespace PMS.Controllers
{
    public class DeliveryController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DeliveryController(ApplicationDbContext context) => _context = context;
        private bool HasRole(string allowed) => allowed.Split(',').Contains(HttpContext.Session.GetString("Role"));

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(role))
                return RedirectToAction("Login", "Account");

            List<DeliveryOrder> orders;

            if (role == "Delivery")
            {
                int userId = int.Parse(HttpContext.Session.GetString("UserId")!);

                orders = _context.DeliveryOrders
                    .Include(d => d.Sale)
                    .Include(d => d.DeliveryPerson)
                    .Where(d => d.DeliveryPersonId == userId || d.Status == "Pending")
                    .ToList();
            }
            else if (HasRole("Pharmacist,Manager"))
                orders = _context.DeliveryOrders
                    .Include(d => d.Sale)
                    .Include(d => d.DeliveryPerson)
                    .ToList();
            else
                return RedirectToAction("AccessDenied", "Account");

            ViewBag.DeliveryStaff = _context.Users.Where(u => u.Role == "Delivery").ToList();

            return View(orders);
        }

        [HttpPost]
        public IActionResult Assign(int id, int deliveryPersonId)
        {
            if (!HasRole("Pharmacist,Manager"))
                return Json(new { success = false });

            var order = _context.DeliveryOrders.Find(id);

            if (order != null && order.Status == "Pending")
            {
                order.DeliveryPersonId = deliveryPersonId;
                order.Status = "Assigned";

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateStatus(int id, string status)
        {
            var order = _context.DeliveryOrders.Find(id);

            if (order == null)
                return Json(new { success = false });

            var role = HttpContext.Session.GetString("Role");

            if ((role == "Delivery" && order.DeliveryPersonId == int.Parse(HttpContext.Session.GetString("UserId")!)) || HasRole("Pharmacist,Manager"))
            {
                order.Status = status;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
