using Microsoft.AspNetCore.Mvc;
using LiquorApp.Domain.Entities;
using LiquorApp.Application.Interfaces;

namespace LiquorApp.Web.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerApiService _customerService;

        public CustomerController(ICustomerApiService customerService)
        {
            _customerService = customerService;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            var customers = string.IsNullOrEmpty(searchString)
                ? await _customerService.GetAllAsync()
                : await _customerService.SearchAsync(searchString);

            return View(customers);
        }

        public async Task<IActionResult> Details(int id)
        {
            var customer = await _customerService.GetByIdAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (!ModelState.IsValid) return View(customer);

            var result = await _customerService.CreateAsync(customer);
            if (result) return RedirectToAction(nameof(Index));

            return View(customer);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _customerService.GetByIdAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            if (!ModelState.IsValid) return View(customer);

            var result = await _customerService.UpdateAsync(id, customer);
            if (result) return RedirectToAction(nameof(Index));

            return View(customer);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _customerService.GetByIdAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _customerService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
