using Microsoft.AspNetCore.Mvc;
using MVC01.Models;

namespace MVC01.Controllers
{
    public class ProductsController : Controller
    {
        private static List<Product> products = new()
        {
            new Product
            {
                Id = 1,
                Name = "Keyboard",
                Price = 800,
                Description = "Mechanical Keyboard"
            },
            new Product
            {
                Id = 2,
                Name = "Mouse",
                Price = 350,
                Description = "Gaming Mouse"
            }
        };

        
        public IActionResult Index()
        {
            return View(products);
        }

        
        public IActionResult Details(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        
    }
}
