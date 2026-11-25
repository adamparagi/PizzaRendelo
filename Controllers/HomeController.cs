using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaRendelo.Data;
using PizzaRendelo.Models;

namespace PizzaRendelo.Controllers;

public class HomeController(ApplicationDbContext db) : Controller
{
    // GET / → főoldal a három legtöbbet rendelt pizzával
    public async Task<IActionResult> Index()
    {
        // A népszerűség a valódi rendelésekből számolódik, a lemondottak nem számítanak.
        // Ha még nincs rendelés, az ár szerinti sorrend dönt, így a főoldal sosem üres.
        var favourites = await db.Pizzas
            .AsNoTracking()
            .Where(p => p.IsAvailable)
            .OrderByDescending(p => db.OrderItems
                .Where(i => i.PizzaId == p.Id && i.Order!.Status != OrderStatus.Cancelled)
                .Sum(i => (int?)i.Quantity) ?? 0)
            .ThenBy(p => p.Price)
            .Take(3)
            .ToListAsync();

        return View(favourites);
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
