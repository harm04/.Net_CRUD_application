using AdminDashboardUi.Models;
using Microsoft.AspNetCore.Mvc;

namespace AdminDashboardUi.Controllers
{
    public class ProductController : Controller
    {
		private readonly ApplicationDbContext _context;
		public ProductController(ApplicationDbContext context)
        {
            _context = context;
		}
        public IActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddProductItem(string productName, string description, decimal price, string color)
        {
            var newProducts = new Products
            {
                ProductName = productName,
                Description = description,
                Price = price,
                Color = color
            };
            _context.Products.Add(newProducts);
			_context.SaveChanges();
            
            ViewBag.Message = "Product added successfully!";
            return RedirectToAction("Dashboard","Home");
        }


        public IActionResult DeleteProduct(int productid)
        {
            var product = _context.Products.FirstOrDefault(p=>p.ProductId==productid);
            _context.Products.Remove(product);
			_context.SaveChanges();
            return RedirectToAction("Dashboard","Home");
		}

        public IActionResult UpdateProduct(int productid)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == productid);
            return View(product);
		}
        [HttpPost]
		public IActionResult UpdateProductItem(string productname,string description,decimal price,string color,int productid)
		{
			var product = _context.Products.FirstOrDefault(p => p.ProductId == productid);
            product.ProductName = productname;
            product.Description = description;
            product.Price = price;
            product.Color = color;
            _context.Products.Update(product);
            _context.SaveChanges();

			return RedirectToAction("dashboard","Home");
		}
	}
}
