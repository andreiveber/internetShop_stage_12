using Microsoft.AspNetCore.Mvc;
using InternetShop.Services;
using InternetShop.Models;

namespace InternetShop.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly CategoryService _categoryService;
        private readonly CartService _cartService;

        public CategoriesController(CategoryService categoryService, CartService cartService)
        {
            _categoryService = categoryService;
            _cartService = cartService;
        }

        [Route("category/{slug}")]
        public async Task<IActionResult> Index(string slug)
        {
            var category = await _categoryService.GetCategoryBySlugAsync(slug);
            if (category == null)
                return RedirectToAction("Error404", "Home");

            ViewData["Title"] = category.Name;
            ViewBag.Category = category;
            ViewBag.BackgroundImage = GetBackgroundImage(slug);

            return View(category);
        }

        private string GetBackgroundImage(string slug)
        {
            return slug switch
            {
                "ps5-games" => "https://i.playground.ru/e/HlTSulx1iLSBNjDg9bo-Ow.png",
                "xbox-games" => "https://i.ebayimg.com/images/g/MmUAAOSwwrRh4G0B/s-l1600.jpg",
                "consoles" => "https://i.ytimg.com/vi/vaUGk5Lge5Y/maxresdefault.jpg",
                "accessories" => "https://gamemag.ru/images/cache/News/News157999/271cdd05f3-2_1390x600.jpg",
                _ => ""
            };
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            await _cartService.AddToCartAsync(userId.Value, productId, quantity);
            return RedirectToAction("Index", "Cart");
        }
    }
}