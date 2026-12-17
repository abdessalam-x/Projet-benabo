using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Benabo.Web.Models;

namespace Benabo.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    /// <summary>US20 : page « Données personnelles » (loi 09-08).</summary>
    public IActionResult DonneesPersonnelles()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
