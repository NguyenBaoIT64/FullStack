// src/MyApp/Controllers/HomeController.cs
using Microsoft.AspNetCore.Mvc;

namespace MyApp.Controllers;

/// <summary>
/// MVC controller for views. Inherits Controller and returns View(); it is NOT included in Swagger.
/// </summary>
public sealed class HomeController : Controller
{
    public IActionResult Index()
    {
        // return a view (Views/Home/Index.cshtml)
        return View();
    }

    public IActionResult About()
    {
        ViewData["Message"] = "About page.";
        return View();
    }
}
