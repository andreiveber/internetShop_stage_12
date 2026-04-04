using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using InternetShop.Data;
using Microsoft.EntityFrameworkCore;

namespace InternetShop.Filters
{
    public class ProductExistsFilter : IActionFilter
    {
        private readonly ApplicationDbContext _context;

        public ProductExistsFilter(ApplicationDbContext context)
        {
            _context = context;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ActionArguments.ContainsKey("id"))
            {
                var id = (int)context.ActionArguments["id"]!;
                var product = _context.Products.Find(id);

                if (product == null)
                {
                    context.Result = new RedirectToActionResult("Error404", "Home", null);
                }
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}