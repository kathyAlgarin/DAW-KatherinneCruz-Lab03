using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using KatherinneCruz_Lab03_SourcingManager.Models;

namespace KatherinneCruz_Lab03_SourcingManager.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
