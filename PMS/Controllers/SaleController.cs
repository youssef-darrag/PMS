using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PMS.Data;
using PMS.Models;

namespace PMS.Controllers
{
    public class SaleController : Controller
    {
        private readonly ApplicationDbContext _context;
        public SaleController(ApplicationDbContext context) => _context = context;
        private bool HasRole(string allowed) => allowed.Split(',').Contains(HttpContext.Session.GetString("Role"));

        [HttpGet]
        public IActionResult Create()
        {
            if (!HasRole("Pharmacist,Manager"))
                return RedirectToAction("AccessDenied", "Account");

            ViewBag.Products = _context.Products.Where(p => p.Stock > 0).ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Sale sale, int[] productIds, int[] quantities, bool deliveryRequested, string customerAddress, string customerPhone)
        {
            if (!HasRole("Pharmacist,Manager"))
                return RedirectToAction("AccessDenied", "Account");

            sale.SaleDate = DateTime.Now;
            sale.InvoiceNumber = "INV-" + DateTime.Now.Ticks.ToString();
            sale.UserId = int.Parse(HttpContext.Session.GetString("UserId")!);
            sale.PaymentMethod = Request.Form["PaymentMethod"];
            sale.CustomerName = Request.Form["CustomerName"];

            _context.Sales.Add(sale);
            _context.SaveChanges();

            decimal total = 0;

            for (int i = 0; i < productIds.Length; i++)
            {
                var product = _context.Products.Find(productIds[i]);

                if (product == null || product.Stock < quantities[i])
                    continue;

                var item = new SaleItem
                {
                    SaleId = sale.SaleId,
                    ProductId = productIds[i],
                    Quantity = quantities[i],
                    UnitPrice = product.Price
                };

                total += item.TotalPrice;
                product.Stock -= quantities[i];

                _context.SaleItems.Add(item);
            }

            sale.TotalAmount = total;
            _context.SaveChanges();

            if (deliveryRequested && !string.IsNullOrEmpty(customerAddress))
            {
                var deliveryOrder = new DeliveryOrder
                {
                    SaleId = sale.SaleId,
                    CustomerName = sale.CustomerName ?? "عميل",
                    CustomerPhone = customerPhone,
                    CustomerAddress = customerAddress,
                    Status = "Pending",
                    CreatedDate = DateTime.Now
                };

                _context.DeliveryOrders.Add(deliveryOrder);
                _context.SaveChanges();
            }

            return RedirectToAction("Index", "Home");
        }

        public IActionResult History()
        {
            if (!HasRole("Pharmacist,Manager"))
                return RedirectToAction("AccessDenied", "Account");

            var sales = _context.Sales
                .Include(s => s.SaleItems).ThenInclude(si => si.Product)
                .Include(s => s.User)
                .Include(s => s.DeliveryOrder)
                .Where(s => s.DeliveryOrder == null || s.DeliveryOrder.Status == "Delivered")
                .OrderByDescending(s => s.SaleDate)
                .ToList();

            return View(sales);
        }
    }
}
