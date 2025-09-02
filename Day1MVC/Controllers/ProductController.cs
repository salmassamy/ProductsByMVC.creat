using Day1MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Day1MVC.Controllers
{
    public class ProductController : Controller
    {
        ProductBL productBL = new ProductBL();
        public IActionResult Index()
        {
            var products = productBL.GetAll();
            return View(products);
        }
        public IActionResult Details(int id)
        {
            var product = productBL.GetByID(id);
            if (product == null) return NotFound();
            return View(product);
        }
    }
}
