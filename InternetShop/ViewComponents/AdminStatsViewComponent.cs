using Microsoft.AspNetCore.Mvc;
using InternetShop.Data;
using Microsoft.EntityFrameworkCore;

namespace InternetShop.ViewComponents
{
    public class AdminStatsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public AdminStatsViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var totalProducts = await _context.Products.CountAsync();
            var totalOrders = await _context.Orders.CountAsync();
            var totalRevenue = await _context.Orders.SumAsync(o => o.TotalPrice);
            var activeUsers = await _context.Users.CountAsync(u => u.IsActive);

            var stats = new
            {
                TotalProducts = totalProducts,
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                ActiveUsers = activeUsers
            };
            return View(stats);
        }
    }
}