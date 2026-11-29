using FirstMVCWebApp.Data;
using FirstMVCWebApp.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FirstMVCWebApp.Controllers
{
    [Authorize]
    public class DashboardController(AppDbContext context) : Controller
    {
        public IActionResult Index()
        {
            var list = context.Products.Select(x => new ProductDto { Id = x.Id, ProductName = x.ProductName, Description = x.Description, Price = x.Price, Color = x.Color}).ToList();
            return View(list);
        }

        public IActionResult ProductForm()
        {
            return View();
        }

        public async Task<IActionResult> CreateProduct(ProductDto dto)
        {
            if (dto == null)
            {
                ViewBag.ErrorMessage = "Please fill all required details.";
                return View("ProductForm");
            }

            context.Products.Add(new Models.Product
            {
                ProductName = dto.ProductName,
                Description = dto.Description,
                Price = dto.Price,
                Color = dto.Color
            });

            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public IActionResult UpdateProduct(int productid)
        {
            var product = context.Products.Select(x => new ProductDto { Id = x.Id, ProductName = x.ProductName, Description = x.Description, Color = x.Color, Price = x.Price }).FirstOrDefault(x => x.Id == productid);
            return View(product);
        }

        public async Task<IActionResult> UpdateEditedProduct(ProductDto dto)
        {
            if (dto == null)
            {
                ViewBag.ErrorMessage = "Please fill all required details.";
                return View("UpdateProduct");
            }

            var product = context.Products.FirstOrDefault(x => x.Id == dto.Id);

            product.ProductName = dto.ProductName;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Color = dto.Color;

            await context.SaveChangesAsync();
            return RedirectToAction("Index");   
        }


        public async Task<IActionResult> DeleteProduct(int productid)
        {
            var product = context.Products.FirstOrDefault(x => x.Id == productid);
            context.Products.Remove(product);
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
