using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Nayloth.Web.Models;
using Microsoft.EntityFrameworkCore;
using Nayloth.Data.Entities;

namespace Nayloth.Web.Controllers;

public class HomeController : Controller
{
    private readonly NaylothContext _db;

    public HomeController(NaylothContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        // Count the users stored in MySQL to prove the connection works.
        ViewBag.UserCount = await _db.Users.CountAsync();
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