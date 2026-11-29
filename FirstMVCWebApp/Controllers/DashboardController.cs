using FirstMVCWebApp.Data;
using FirstMVCWebApp.Dto;
using Microsoft.AspNetCore.Mvc;

namespace FirstMVCWebApp.Controllers
{
    public class DashboardController(AppDbContext context) : Controller
    {
        public IActionResult Index()
        {
            var list = context.Products.Select(x => new ProductDto { Id = x.Id, ProductName = x.ProductName, Description = x.Description, Price = x.Price, Color = x.Color}).ToList();
            return View(list);
        }
    }
}
