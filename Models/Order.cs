using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PizzaRendelo.Models;

public class Order
{
    public int Id { get; set; }

    // Kié a rendelés: a bejelentkezett felhasználó azonosítója az Identity felhasználói táblából.
    [Required]
    public string UserId { get; set; } = "";
    public IdentityUser? User { get; set; }

    // Mindig UTC időben tároljuk, és csak kiíráskor váltjuk helyi időre,
    // így a téli és nyári időszámítás váltása nem keveri össze a sorrendet.
    public DateTime CreatedAt { get; set; }

    [Required, StringLength(60)]
    public string CustomerName { get; set; } = "";

    [Required, StringLength(200)]
    public string Address { get; set; } = "";

    [Required, StringLength(20)]
    public string Phone { get; set; } = "";

    [StringLength(300)]
    public string? Note { get; set; }

    // Az állapotot kívülről nem lehet közvetlenül átírni (private set): csak az Advance()
    // és a Cancel() változtathatja, így az üzleti szabályokat sehol nem lehet megkerülni.
    public OrderStatus Status { get; private set; } = OrderStatus.Placed;

    public List<OrderItem> Items { get; set; } = new();

    // Nincs settere, ezért az EF nem készít neki oszlopot: mindig a tételekből számolódik,
    // így soha nem lehet eltérés a tételek és a végösszeg között.
    public int Total => Items.Sum(i => i.LineTotal);

    // ÜZLETI SZABÁLY: lemondani csak addig lehet, amíg az üzlet el nem fogadta a rendelést.
    public bool CanCancel => Status == OrderStatus.Placed;

    // ÜZLETI SZABÁLY: az állapot csak előre, egyesével léphet. Lemondott vagy kiszállított
    // rendelésnek nincs következő állapota.
    public OrderStatus? NextStatus => Status switch
    {
        OrderStatus.Placed => OrderStatus.Accepted,
        OrderStatus.Accepted => OrderStatus.InPreparation,
        OrderStatus.InPreparation => OrderStatus.OutForDelivery,
        OrderStatus.OutForDelivery => OrderStatus.Delivered,
        _ => null
    };

    public void Advance()
    {
        Status = NextStatus
            ?? throw new InvalidOperationException($"A rendelés „{Status.ToDisplayName()}” állapotból nem léptethető tovább.");
    }

    public void Cancel()
    {
        if (!CanCancel)
        {
            throw new InvalidOperationException("Csak még el nem fogadott rendelés mondható le.");
        }

        Status = OrderStatus.Cancelled;
    }
}
