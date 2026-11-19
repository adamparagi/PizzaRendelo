using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaRendelo.Data;

namespace PizzaRendelo.Controllers;

// A DbContextet nem mi hozzuk létre: az ASP.NET minden kéréshez ad egy újat,
// és a kérés végén el is takarítja, így nem maradhat nyitva kapcsolat.
public class MenuController(ApplicationDbContext db) : Controller
{
    // GET /Menu
    public async Task<IActionResult> Index()
    {
        // A szűrés és a rendezés az adatbázisban fut le, nem a memóriában.
        // AsNoTracking: csak olvasunk, ezért az EF-nek nem kell figyelnie a változásokat.
        var pizzas = await db.Pizzas
            .AsNoTracking()
            .Where(p => p.IsAvailable)
            .OrderBy(p => p.Price)
            .ThenBy(p => p.Name)
            .ToListAsync();

        return View(pizzas);
    }
}
