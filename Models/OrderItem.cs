using System.ComponentModel.DataAnnotations;

namespace PizzaRendelo.Models;

// Egy rendelés egy sora: melyik pizzából hány darab, és mennyibe került akkor.
public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int PizzaId { get; set; }
    public Pizza? Pizza { get; set; }

    // Pillanatkép a rendelés pillanatából. Ha az admin később átírja a pizza nevét
    // vagy felemeli az árát, a régi rendelés és annak végösszege nem változik meg.
    [Required, StringLength(60)]
    public string PizzaName { get; set; } = "";

    public int UnitPrice { get; set; }

    [Range(1, 20)]
    public int Quantity { get; set; }

    public int LineTotal => UnitPrice * Quantity;
}
