using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PizzaRendelo.Models;

namespace PizzaRendelo.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Pizza> Pizzas => Set<Pizza>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Az Identity itt állítja be a saját tábláit (felhasználók, szerepkörök).
        // Ennek kell az elsőnek lennie, különben a bejelentkezés táblái hibásak lesznek.
        base.OnModelCreating(builder);

        // Kezdő étlap. Az Id-t kézzel adjuk meg, mert ez a migráció része lesz,
        // és az EF csak így ismeri fel később, ha valamelyik sor megváltozott.
        builder.Entity<Pizza>().HasData(
            new Pizza { Id = 1, Name = "Margherita", Description = "Paradicsomszósz, mozzarella, friss bazsalikom", Price = 2490 },
            new Pizza { Id = 2, Name = "Sonkás", Description = "Paradicsomszósz, mozzarella, főtt sonka", Price = 2790 },
            new Pizza { Id = 3, Name = "Songoku", Description = "Paradicsomszósz, mozzarella, sonka, gomba, kukorica", Price = 2990 },
            new Pizza { Id = 4, Name = "Hawaii", Description = "Paradicsomszósz, mozzarella, sonka, ananász", Price = 2990 },
            new Pizza { Id = 5, Name = "Pepperoni", Description = "Paradicsomszósz, mozzarella, csípős pepperoni szalámi", Price = 3190 },
            new Pizza { Id = 6, Name = "Négysajtos", Description = "Tejfölös alap, mozzarella, trappista, gorgonzola, parmezán", Price = 3290 }
        );
    }
}
