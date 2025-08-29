using Microsoft.AspNetCore.Mvc;
using Bar.Data;
using Bar.Models;
using System.Linq;

namespace Bar.Controllers
{
    public class CreatingOrdersController : Controller
    {
        private readonly Context _context;

        public CreatingOrdersController(Context context)
        {
            _context = context;
        }

        // Main page shows both menu and queue
        public IActionResult Index()
        {
            var drinks = _context.Drinks.ToList();
            var orders = _context.Orders.OrderBy(o => o.OrderTime).ToList();
            ViewBag.Drinks = drinks;
            return View(orders);
        }

        // Create a new order
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(int drinkId, string customerName)
        {
            var drink = _context.Drinks.FirstOrDefault(d => d.Id == drinkId);
            if (drink == null) return NotFound();

            var order = new Order
            {
                DrinkName = drink.DrinkName,
                CustomerName = customerName,
                OrderTime = DateTime.Now,
                OrderStatus = "Pending"
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Update status
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string status)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound();

            order.OrderStatus = status;
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // Delete order
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}