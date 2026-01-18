using Microsoft.AspNetCore.Mvc;
using LiquorApp.Domain.Entities;
using LiquorApp.Application.Interfaces;

namespace LiquorApp.Web.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderApiService _orderService;

        public OrderController(IOrderApiService orderService)
        {
            _orderService = orderService;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            var orders = string.IsNullOrEmpty(searchString)
                ? await _orderService.GetAllAsync()
                : await _orderService.SearchAsync(searchString);

            return View(orders);
        }

        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null) return NotFound();
            return View(order);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Order order)
        {
            if (!ModelState.IsValid) return View(order);

            var result = await _orderService.CreateAsync(order);
            if (result) return RedirectToAction(nameof(Index));

            return View(order);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Order order)
        {
            if (!ModelState.IsValid) return View(order);

            var result = await _orderService.UpdateAsync(id, order);
            if (result) return RedirectToAction(nameof(Index));

            return View(order);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _orderService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
