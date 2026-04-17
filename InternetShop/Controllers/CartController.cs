using Microsoft.AspNetCore.Mvc;
using InternetShop.Services;

namespace InternetShop.Controllers
{
    public class CartController : Controller
    {
        private readonly CartService _cartService;

        public CartController(CartService cartService)
        {
            _cartService = cartService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var cart = await _cartService.GetCartByUserIdAsync(userId.Value);
            var total = await _cartService.GetCartTotalAsync(userId.Value);

            ViewBag.Total = total;
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return Json(new { success = false, message = "Необходимо войти в систему" });

            await _cartService.AddToCartAsync(userId.Value, productId, quantity);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var success = await _cartService.UpdateQuantityAsync(userId.Value, productId, quantity);
            if (!success)
            {
                TempData["Error"] = "Ошибка при обновлении количества";
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int productId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            await _cartService.RemoveFromCartAsync(userId.Value, productId);
            return RedirectToAction("Index");
        }
    }
}