using Microsoft.AspNetCore.Mvc;
using ProductManagementApp.Data;
using ProductManagementApp.Models;

namespace ProductManagementApp.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ProductDataAccess _productDataAccess = new ProductDataAccess();

        public IActionResult Index()
        {
            var products = _productDataAccess.GetAllProducts();
            return View(products);
        }

        public IActionResult Details(int id)
        {
            var product = _productDataAccess.GetById(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}