using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaRendelo.Data;
using PizzaRendelo.Models;

namespace PizzaRendelo.Controllers;

// Az egész controller csak adminnak érhető el. A menüpont elrejtése a felületen nem védelem,
// hiszen a címet bárki beírhatja: ez a sor az, a szerver minden kérésnél ellenőrzi a szerepkört.
[Authorize(Roles = Roles.Admin)]
public class AdminPizzasController(ApplicationDbContext db) : Controller
{
    // GET /AdminPizzas
    public async Task<IActionResult> Index()
    {
        var pizzas = await db.Pizzas
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ToListAsync();

        return View(pizzas);
    }

    // GET /AdminPizzas/Create
    public IActionResult Create() => View(new Pizza());

    // A [Bind] csak a felsorolt mezőket engedi át az űrlapból. Így egy kézzel összerakott
    // kéréssel sem lehet olyan mezőt beállítani, ami nincs az űrlapon (pl. az Id-t).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind(nameof(Pizza.Name), nameof(Pizza.Description), nameof(Pizza.Price), nameof(Pizza.IsAvailable))] Pizza pizza)
    {
        if (!ModelState.IsValid)
        {
            return View(pizza);
        }

        db.Pizzas.Add(pizza);
        await db.SaveChangesAsync();

        TempData["Message"] = $"A(z) {pizza.Name} pizza elmentve.";
        return RedirectToAction(nameof(Index));
    }

    // GET /AdminPizzas/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var pizza = await db.Pizzas.FindAsync(id);
        return pizza is null ? NotFound() : View(pizza);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind(nameof(Pizza.Name), nameof(Pizza.Description), nameof(Pizza.Price), nameof(Pizza.IsAvailable))] Pizza input)
    {
        var pizza = await db.Pizzas.FindAsync(id);
        if (pizza is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            input.Id = id;
            return View(input);
        }

        // A meglévő sort módosítjuk mezőnként, így biztosan csak az űrlap mezői változnak.
        pizza.Name = input.Name;
        pizza.Description = input.Description;
        pizza.Price = input.Price;
        pizza.IsAvailable = input.IsAvailable;
        await db.SaveChangesAsync();

        TempData["Message"] = $"A(z) {pizza.Name} pizza módosítva.";
        return RedirectToAction(nameof(Index));
    }

    // Törlés helyett ki- és bekapcsolás: a múltbeli rendelések tételei így mindig
    // megtalálják a pizzájukat. Csak POST, mert állapotot változtat (egy link ezt nem tehetné meg).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAvailability(int id)
    {
        var pizza = await db.Pizzas.FindAsync(id);
        if (pizza is null)
        {
            return NotFound();
        }

        pizza.IsAvailable = !pizza.IsAvailable;
        await db.SaveChangesAsync();

        TempData["Message"] = pizza.IsAvailable
            ? $"A(z) {pizza.Name} újra rendelhető."
            : $"A(z) {pizza.Name} lekerült az étlapról.";
        return RedirectToAction(nameof(Index));
    }
}
