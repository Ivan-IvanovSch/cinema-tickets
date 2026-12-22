using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace cinemaTickets.Controllers;

public class HomeController(ILogger<HomeController> logger) : Controller
{
    public IActionResult Index() => View();
    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [IgnoreAntiforgeryToken]
    public IActionResult Error()
    {
        logger.LogError("Unhandled application error for request {TraceId}", HttpContext.TraceIdentifier);
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [IgnoreAntiforgeryToken]
    public IActionResult StatusCode(int id)
    {
        Response.StatusCode = id;
        return id == 404 ? View("NotFound") : View("StatusCode", id);
    }
}
