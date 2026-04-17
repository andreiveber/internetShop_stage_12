using Microsoft.AspNetCore.Mvc;
using InternetShop.Services;

namespace InternetShop.Controllers
{
    public class OrderController : Controller
    {
        private readonly CartService _cartService;

        public OrderController(CartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var cart = await _cartService.GetCartByUserIdAsync(userId.Value);
            if (cart?.CartItems == null || !cart.CartItems.Any())
            {
                TempData["Error"] = "Ваша корзина пуста";
                return RedirectToAction("Index", "Cart");
            }

            var total = await _cartService.GetCartTotalAsync(userId.Value);
            ViewBag.Total = total;
            ViewBag.CartItems = cart.CartItems;

            ViewData["Title"] = "Оформление заказа";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string customerName, string phone, string email, string address)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrEmpty(customerName) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(address))
            {
                TempData["Error"] = "Все поля обязательны для заполнения";
                return RedirectToAction("Create");
            }

            await _cartService.ClearCartAsync(userId.Value);

            TempData["Success"] = "Заказ успешно оформлен!";
            return RedirectToAction("Success");
        }

        [HttpGet]
        public IActionResult Success()
        {
            ViewData["Title"] = "Заказ оформлен";
            return View();
        }
    }
}