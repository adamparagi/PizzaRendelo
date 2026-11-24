using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaRendelo.Data;
using PizzaRendelo.Models;

namespace PizzaRendelo.Controllers;

// Rendelni csak bejelentkezve lehet: aki nincs belépve, azt a rendszer a belépés oldalra küldi.
[Authorize]
public class OrdersController(ApplicationDbContext db, UserManager<IdentityUser> userManager) : Controller
{
    private const int MaxQuantityPerPizza = 20;

    private string CurrentUserId => userManager.GetUserId(User)!;

    // GET /Orders/Create
    public async Task<IActionResult> Create()
    {
        var form = new OrderFormViewModel();

        // Kényelmi funkció: az előző rendelés szállítási adatait előre kitöltjük.
        var userId = CurrentUserId;
        var lastOrder = await db.Orders
            .AsNoTracking()
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync();
        if (lastOrder is not null)
        {
            form.CustomerName = lastOrder.CustomerName;
            form.Address = lastOrder.Address;
            form.Phone = lastOrder.Phone;
        }

        await FillLinesAsync(form);
        if (form.Lines.Count == 0)
        {
            TempData["Error"] = "Jelenleg nincs rendelhető pizza.";
            return RedirectToAction("Index", "Menu");
        }

        return View(form);
    }

    // POST /Orders/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrderFormViewModel form)
    {
        if (form.Lines.Any(l => l.Quantity < 0 || l.Quantity > MaxQuantityPerPizza))
        {
            ModelState.AddModelError(string.Empty, $"Egy pizzából 0 és {MaxQuantityPerPizza} darab között rendelhetsz.");
        }

        var wanted = form.Lines
            .Where(l => l.Quantity > 0)
            .GroupBy(l => l.PizzaId)
            .Select(g => new { PizzaId = g.Key, Quantity = g.Sum(l => l.Quantity) })
            .ToList();

        if (wanted.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Válassz legalább egy pizzát.");
        }

        // A nevet és az árat MINDIG az adatbázisból vesszük, sosem a böngészőből érkező adatból.
        var ids = wanted.Select(w => w.PizzaId).ToList();
        var pizzas = await db.Pizzas
            .Where(p => ids.Contains(p.Id) && p.IsAvailable)
            .ToDictionaryAsync(p => p.Id);

        if (pizzas.Count != ids.Count)
        {
            ModelState.AddModelError(string.Empty, "Időközben valamelyik pizza lekerült az étlapról. Kérjük, nézd át a rendelést.");
        }

        if (!ModelState.IsValid)
        {
            await FillLinesAsync(form);
            return View(form);
        }

        var order = new Order
        {
            UserId = CurrentUserId,
            CreatedAt = DateTime.UtcNow,
            CustomerName = form.CustomerName.Trim(),
            Address = form.Address.Trim(),
            Phone = form.Phone.Trim(),
            Note = string.IsNullOrWhiteSpace(form.Note) ? null : form.Note.Trim()
        };

        foreach (var line in wanted)
        {
            var pizza = pizzas[line.PizzaId];
            order.Items.Add(new OrderItem
            {
                PizzaId = pizza.Id,
                PizzaName = pizza.Name,
                UnitPrice = pizza.Price,
                Quantity = line.Quantity
            });
        }

        // A rendelés és az összes tétele egyetlen SaveChanges hívással, egy tranzakcióban kerül
        // az adatbázisba: vagy minden elmentődik, vagy semmi (nincs félig mentett rendelés).
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        TempData["Message"] = "Köszönjük, a rendelésedet megkaptuk!";
        return RedirectToAction(nameof(Details), new { id = order.Id });
    }

    // GET /Orders/Mine
    public async Task<IActionResult> Mine()
    {
        var userId = CurrentUserId;
        var orders = await db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return View(orders);
    }

    // GET /Orders/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var userId = CurrentUserId;

        // A feltételben a tulajdonos is szerepel: más vevő rendelését akkor sem látod,
        // ha kitalálod az azonosítóját és beírod a címsorba.
        var order = await db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        return order is null ? NotFound() : View(order);
    }

    // POST /Orders/Cancel/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = CurrentUserId;
        var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
        if (order is null)
        {
            return NotFound();
        }

        // A szabályt nem itt írjuk le újra, hanem a rendelés saját szabályát kérdezzük meg.
        if (!order.CanCancel)
        {
            TempData["Error"] = "Ezt a rendelést már elfogadták, ezért nem mondható le.";
        }
        else
        {
            order.Cancel();
            await db.SaveChangesAsync();
            TempData["Message"] = "A rendelést lemondtad.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    // Az űrlap pizza sorait mindig az adatbázisból építjük fel újra, a már beírt darabszámokat megtartva.
    private async Task FillLinesAsync(OrderFormViewModel form)
    {
        var quantities = form.Lines
            .GroupBy(l => l.PizzaId)
            .ToDictionary(g => g.Key, g => g.Sum(l => l.Quantity));

        var pizzas = await db.Pizzas
            .AsNoTracking()
            .Where(p => p.IsAvailable)
            .OrderBy(p => p.Price)
            .ThenBy(p => p.Name)
            .ToListAsync();

        form.Lines = pizzas.Select(p => new OrderLineInput
        {
            PizzaId = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            ImagePath = p.ImagePath,
            Quantity = quantities.GetValueOrDefault(p.Id)
        }).ToList();
    }
}
