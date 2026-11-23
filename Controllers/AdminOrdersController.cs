using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaRendelo.Data;
using PizzaRendelo.Models;

namespace PizzaRendelo.Controllers;

// Az üzlet oldala: rendelések fogadása, léptetése és a statisztika. Csak adminnak.
[Authorize(Roles = Roles.Admin)]
public class AdminOrdersController(ApplicationDbContext db) : Controller
{
    // GET /AdminOrders            → a még folyamatban lévő rendelések
    // GET /AdminOrders?show=all   → minden rendelés
    public async Task<IActionResult> Index(string? show)
    {
        var showAll = show == "all";

        var query = db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Include(o => o.User)
            .AsQueryable();

        if (showAll)
        {
            query = query.OrderByDescending(o => o.CreatedAt);
        }
        else
        {
            // A folyamatban lévők közül a legrégebbi van felül: a konyha érkezési sorrendben dolgozik.
            query = query
                .Where(o => o.Status != OrderStatus.Delivered && o.Status != OrderStatus.Cancelled)
                .OrderBy(o => o.CreatedAt);
        }

        ViewData["ShowAll"] = showAll;
        return View(await query.ToListAsync());
    }

    // GET /AdminOrders/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var order = await db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == id);

        return order is null ? NotFound() : View(order);
    }

    // POST /AdminOrders/Advance/5 → a rendelés a következő állapotba lép.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Advance(int id, string? returnTo)
    {
        var order = await db.Orders.FindAsync(id);
        if (order is null)
        {
            return NotFound();
        }

        // Hogy melyik a következő állapot, azt nem itt döntjük el, hanem a rendelés saját szabálya.
        if (order.NextStatus is null)
        {
            TempData["Error"] = $"A #{order.Id} rendelés „{order.Status.ToDisplayName()}” állapotban van, nem léptethető tovább.";
        }
        else
        {
            order.Advance();
            await db.SaveChangesAsync();
            TempData["Message"] = $"#{order.Id} rendelés: {order.Status.ToDisplayName()}.";
        }

        return BackTo(returnTo, id);
    }

    // POST /AdminOrders/Reject/5 → az üzlet elutasítja (lemondja) a még el nem fogadott rendelést.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? returnTo)
    {
        var order = await db.Orders.FindAsync(id);
        if (order is null)
        {
            return NotFound();
        }

        if (!order.CanCancel)
        {
            TempData["Error"] = $"A #{order.Id} rendelést már elfogadták, ezért nem utasítható el.";
        }
        else
        {
            order.Cancel();
            await db.SaveChangesAsync();
            TempData["Message"] = $"A #{order.Id} rendelést elutasítottad.";
        }

        return BackTo(returnTo, id);
    }

    // GET /AdminOrders/Stats
    public async Task<IActionResult> Stats()
    {
        // A "ma" a helyi nap kezdete UTC-re váltva, mert a rendelések ideje UTC-ben van tárolva.
        var todayStartUtc = DateTime.Today.ToUniversalTime();

        // A lemondott rendelések nem számítanak bele a bevételbe.
        var validItems = db.OrderItems
            .AsNoTracking()
            .Where(i => i.Order!.Status != OrderStatus.Cancelled);

        // Minden összesítés (Count, Sum, GroupBy) SQL-lé fordul, és az adatbázisban fut le:
        // nem töltjük be az összes rendelést a memóriába csak azért, hogy megszámoljuk őket.
        var model = new AdminStatsViewModel
        {
            TodayOrderCount = await db.Orders.CountAsync(o =>
                o.CreatedAt >= todayStartUtc && o.Status != OrderStatus.Cancelled),

            TodayRevenue = await validItems
                .Where(i => i.Order!.CreatedAt >= todayStartUtc)
                .SumAsync(i => i.UnitPrice * i.Quantity),

            TotalRevenue = await validItems.SumAsync(i => i.UnitPrice * i.Quantity),

            ActiveOrderCount = await db.Orders.CountAsync(o =>
                o.Status != OrderStatus.Delivered && o.Status != OrderStatus.Cancelled),

            TopPizzas = await validItems
                .GroupBy(i => i.PizzaName)
                .OrderByDescending(g => g.Sum(i => i.Quantity))
                .ThenBy(g => g.Key)
                .Take(5)
                .Select(g => new PizzaSales
                {
                    Name = g.Key,
                    Quantity = g.Sum(i => i.Quantity),
                    Revenue = g.Sum(i => i.UnitPrice * i.Quantity)
                })
                .ToListAsync()
        };

        var statusCounts = await db.Orders
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();
        model.StatusCounts = statusCounts.ToDictionary(s => s.Status, s => s.Count);

        return View(model);
    }

    // Csak két előre ismert helyre térhetünk vissza, tetszőleges címre nem.
    private IActionResult BackTo(string? returnTo, int id) =>
        returnTo == "details"
            ? RedirectToAction(nameof(Details), new { id })
            : RedirectToAction(nameof(Index));
}
