using Microsoft.AspNetCore.Mvc;
using InternetShop.Models;
using InternetShop.Services;
using InternetShop.ViewModels;
using InternetShop.Data;
using Microsoft.EntityFrameworkCore;

namespace InternetShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ProductService _productService;
        private readonly ApplicationDbContext _context;

        public HomeController(ProductService productService, ApplicationDbContext context)
        {
            _productService = productService;
            _context = context;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Главная";
            var viewModel = _productService.GetHomeViewModel();
            return View(viewModel);
        }

        [Route("catalog")]
        [Route("Home/Products")]
        public async Task<IActionResult> Products()
        {
            ViewData["Title"] = "Товары";
            var products = await _context.Products.Include(p => p.Category).ToListAsync();
            System.Diagnostics.Debug.WriteLine($"Загружено товаров: {products.Count}");

            return View(products);
        }

        [Route("product/{id:int}")]
        public async Task<IActionResult> ProductDetails(int id)
        {
            ViewData["Title"] = $"Товар #{id}";
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return RedirectToAction("Error404", "Home");
            }

            return View(product);
        }

        [Route("contact")]
        [Route("Home/Contact")]
        [Route("feedback/{name?}")]
        public IActionResult Contact(string name = null)
        {
            ViewData["Title"] = "Контакты";
            var viewModel = _productService.GetContactViewModel(name);
            return View(viewModel);
        }

        [Route("about")]
        public IActionResult About()
        {
            ViewData["Title"] = "О нас";
            return View();
        }

        [Route("error404")]
        public IActionResult Error404()
        {
            ViewData["Title"] = "Страница не найдена";
            return View("Error");
        }

        [HttpGet]
        public async Task<IActionResult> ProductSuggestions(string term)
        {
            if (string.IsNullOrEmpty(term) || term.Length < 2)
                return Json(new List<string>());

            var suggestions = await _context.Products
                .Where(p => p.Name.Contains(term))
                .Select(p => p.Name)
                .Distinct()
                .Take(10)
                .ToListAsync();

            return Json(suggestions);
        }
    }
}