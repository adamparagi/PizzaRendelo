using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PizzaRendelo.Models;

namespace PizzaRendelo.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Pizza> Pizzas => Set<Pizza>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Az Identity itt állítja be a saját tábláit (felhasználók, szerepkörök).
        // Ennek kell az elsőnek lennie, különben a bejelentkezés táblái hibásak lesznek.
        base.OnModelCreating(builder);

        builder.Entity<Order>(order =>
        {
            // Az állapot szövegként kerül az adatbázisba ("Placed"), nem számként:
            // így olvasható, és nem romlik el, ha az enum sorrendje később változik.
            order.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);

            order.HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Egy rendelés, sok tétel (1:N). A tételek a rendelés nélkül értelmetlenek.
            order.HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // A "Rendeléseim" oldal felhasználó és dátum szerint keres, ez az index gyorsítja.
            order.HasIndex(o => new { o.UserId, o.CreatedAt });
        });

        // Pizzát nem lehet törölni, amíg rendelési tétel hivatkozik rá (Restrict).
        // Így a régi rendelések soha nem sérülhetnek.
        builder.Entity<OrderItem>()
            .HasOne(i => i.Pizza)
            .WithMany()
            .HasForeignKey(i => i.PizzaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Kezdő étlap. Az Id-t kézzel adjuk meg, mert ez a migráció része lesz,
        // és az EF csak így ismeri fel később, ha valamelyik sor megváltozott.
        builder.Entity<Pizza>().HasData(
            new Pizza { Id = 1, Name = "Margherita", Description = "Paradicsomszósz, mozzarella, oregánó", Price = 2490, ImageFileName = "margherita.jpg" },
            new Pizza { Id = 2, Name = "Prosciutto Funghi", Description = "Paradicsomszósz, mozzarella, sonka, gomba", Price = 2990, ImageFileName = "prosciutto-funghi.jpg" },
            new Pizza { Id = 3, Name = "Texas BBQ", Description = "BBQ szósz, mozzarella, színes kaliforniai paprika, lilahagyma", Price = 3390, ImageFileName = "texas-bbq.jpg" },
            new Pizza { Id = 4, Name = "Hawaii", Description = "Paradicsomszósz, mozzarella, sonka, ananász", Price = 2990, ImageFileName = "hawaii.jpg" },
            new Pizza { Id = 5, Name = "Pepperoni", Description = "Paradicsomszósz, mozzarella, csípős pepperoni szalámi", Price = 3190, ImageFileName = "pepperoni.jpg" },
            new Pizza { Id = 6, Name = "Vegetáriánus", Description = "Paradicsomszósz, mozzarella, gomba, kaliforniai paprika, lilahagyma, fekete olívabogyó", Price = 2890, ImageFileName = "vegetarianus.jpg" }
        );
    }
}
