using Microsoft.AspNetCore.Mvc;

namespace RoutingDemo.Controllers;
public class ProductsController : Controller
{
    public IActionResult Index()
    {
        ViewData["Message"] = "Product Catalog";
        return View();
    }

    public IActionResult Details(int id)
    {
        // Here you would typically fetch the product details from a database using the id
        ViewData["ProductId"] = id;
        ViewData["Message"] = $"Details for product with ID: {id}";
        return View();
    }
 
}