namespace PizzaRendelo.Models;

// A rendelés lehetséges állapotai. A sorrend a valódi folyamatot követi.
// Az adatbázisba szövegként kerül (pl. "Placed"), lásd ApplicationDbContext.
public enum OrderStatus
{
    Placed,          // Leadva
    Accepted,        // Elfogadva
    InPreparation,   // Készül
    OutForDelivery,  // Kiszállítás alatt
    Delivered,       // Kiszállítva
    Cancelled        // Lemondva
}

public static class OrderStatusExtensions
{
    // A felületen megjelenő magyar név. Egy helyen van, így minden oldal ugyanazt írja ki.
    public static string ToDisplayName(this OrderStatus status) => status switch
    {
        OrderStatus.Placed => "Leadva",
        OrderStatus.Accepted => "Elfogadva",
        OrderStatus.InPreparation => "Készül",
        OrderStatus.OutForDelivery => "Kiszállítás alatt",
        OrderStatus.Delivered => "Kiszállítva",
        OrderStatus.Cancelled => "Lemondva",
        _ => status.ToString()
    };

    // A státusz címke színe (Bootstrap osztály).
    public static string ToBadgeClass(this OrderStatus status) => status switch
    {
        OrderStatus.Placed => "text-bg-primary",
        OrderStatus.Accepted => "text-bg-info",
        OrderStatus.InPreparation => "text-bg-warning",
        OrderStatus.OutForDelivery => "text-bg-warning",
        OrderStatus.Delivered => "text-bg-success",
        OrderStatus.Cancelled => "text-bg-secondary",
        _ => "text-bg-light"
    };
}
