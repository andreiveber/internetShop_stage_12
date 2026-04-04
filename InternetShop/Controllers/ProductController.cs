using Microsoft.AspNetCore.Mvc;
using InternetShop.Models;
using InternetShop.Data;
using InternetShop.Services;

namespace InternetShop.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ProductService _productService;

        public ProductController(ApplicationDbContext context, ProductService productService)
        {
            _context = context;
            _productService = productService;
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewData["Title"] = "Добавление товара";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Товар успешно добавлен в базу данных!";
                return RedirectToAction("Products", "Home");
            }

            return View(product);
        }
    }
}