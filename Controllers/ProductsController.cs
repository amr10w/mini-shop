using Microsoft.AspNetCore.Mvc;
using GdgBackendShop.Models;
namespace GdgBackendShop.Controllers
{
    public class ProductsController : Controller
    {
        private List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Wireless Mouse", Price = 10.99m, Category = "Electronics", Description = "A small wireless mouse with a long battery life." },
            new Product { Id = 2, Name = "Laptop Backpack", Price = 19.99m, Category = "Accessories", Description = "A backpack that fits a 15 inch laptop." },
            new Product { Id = 3, Name = "USB-C Cable", Price = 5.99m, Category = "Electronics", Description = "A 1 meter USB-C cable for charging and data." },
            new Product { Id = 4, Name = "Developer Notebook", Price = 15.49m, Category = "Stationery", Description = "A dotted notebook for notes and sketches." }
        };

        // GET: /Products?search=...&category=...
        public ActionResult Index(string? search, string? category)
        {
            var result = products;

            if (!string.IsNullOrWhiteSpace(search))
            {
                result = result.FindAll(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                result = result.FindAll(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            }

            return View(result);
        }

        // GET: /Products/Details/2
        public ActionResult Details(int id)
        {
            var product = products.Find(p => p.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }
    }
}
