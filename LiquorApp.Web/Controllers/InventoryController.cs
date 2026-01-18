using Microsoft.AspNetCore.Mvc;
using LiquorApp.Domain.Entities;
using LiquorApp.Application.Interfaces;

namespace LiquorApp.Web.Controllers
{
    public class InventoryController : Controller
    {
        private readonly IProductApiService _productService;

        public InventoryController(IProductApiService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            var products = string.IsNullOrEmpty(searchString)
                ? await _productService.GetAllAsync()
                : await _productService.SearchAsync(searchString);

            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid) return View(product);

            var result = await _productService.CreateAsync(product);
            if (result) return RedirectToAction(nameof(Index));

            return View(product);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (!ModelState.IsValid) return View(product);

            var result = await _productService.UpdateAsync(id, product);
            if (result) return RedirectToAction(nameof(Index));

            return View(product);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _productService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
