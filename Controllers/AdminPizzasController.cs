using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaRendelo.Data;
using PizzaRendelo.Models;

namespace PizzaRendelo.Controllers;

// Az egész controller csak adminnak érhető el. A menüpont elrejtése a felületen nem védelem,
// hiszen a címet bárki beírhatja: ez a sor az, a szerver minden kérésnél ellenőrzi a szerepkört.
[Authorize(Roles = Roles.Admin)]
public class AdminPizzasController(ApplicationDbContext db, IWebHostEnvironment env) : Controller
{
    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];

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
    public IActionResult Create()
    {
        LoadImageOptions();
        return View(new Pizza());
    }

    // A [Bind] csak a felsorolt mezőket engedi át az űrlapból. Így egy kézzel összerakott
    // kéréssel sem lehet olyan mezőt beállítani, ami nincs az űrlapon (pl. az Id-t).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind(nameof(Pizza.Name), nameof(Pizza.Description), nameof(Pizza.Price), nameof(Pizza.IsAvailable), nameof(Pizza.ImageFileName))] Pizza pizza)
    {
        ValidateImage(pizza.ImageFileName);
        if (!ModelState.IsValid)
        {
            LoadImageOptions();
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
        if (pizza is null)
        {
            return NotFound();
        }

        LoadImageOptions();
        return View(pizza);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind(nameof(Pizza.Name), nameof(Pizza.Description), nameof(Pizza.Price), nameof(Pizza.IsAvailable), nameof(Pizza.ImageFileName))] Pizza input)
    {
        var pizza = await db.Pizzas.FindAsync(id);
        if (pizza is null)
        {
            return NotFound();
        }

        ValidateImage(input.ImageFileName);
        if (!ModelState.IsValid)
        {
            input.Id = id;
            LoadImageOptions();
            return View(input);
        }

        // A meglévő sort módosítjuk mezőnként, így biztosan csak az űrlap mezői változnak.
        pizza.Name = input.Name;
        pizza.Description = input.Description;
        pizza.Price = input.Price;
        pizza.IsAvailable = input.IsAvailable;
        pizza.ImageFileName = input.ImageFileName;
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

    // A választható képek: a wwwroot/images/pizzas mappa képfájljai.
    private List<string> AvailableImages()
    {
        var folder = Path.Combine(env.WebRootPath, "images", "pizzas");
        if (!Directory.Exists(folder))
        {
            return [];
        }

        return Directory.EnumerateFiles(folder)
            .Where(f => AllowedImageExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
            .Select(f => Path.GetFileName(f))
            .Order()
            .ToList();
    }

    private void LoadImageOptions() => ViewData["Images"] = AvailableImages();

    // Csak a listában szereplő fájlnév fogadható el. Így egy kézzel összerakott kéréssel sem
    // lehet képnek például "../../appsettings.json"-t megadni (path traversal támadás).
    private void ValidateImage(string? fileName)
    {
        if (!string.IsNullOrEmpty(fileName) && !AvailableImages().Contains(fileName))
        {
            ModelState.AddModelError(nameof(Pizza.ImageFileName), "Válassz a listából egy létező képet.");
        }
    }
}
