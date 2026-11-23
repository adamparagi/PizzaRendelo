namespace PizzaRendelo.Models;

// Az admin rendelés-gombokhoz: melyik rendelés, és művelet után hova térjünk vissza.
// A visszatérés helye csak "index" vagy "details" lehet, nem tetszőleges cím,
// így a gombokkal nem lehet a felhasználót idegen oldalra átirányítani (open redirect).
public record AdminOrderActionsModel(Order Order, string ReturnTo);

public class AdminStatsViewModel
{
    public int TodayOrderCount { get; set; }
    public int TodayRevenue { get; set; }
    public int TotalRevenue { get; set; }
    public int ActiveOrderCount { get; set; }
    public List<PizzaSales> TopPizzas { get; set; } = new();
    public Dictionary<OrderStatus, int> StatusCounts { get; set; } = new();
}

public class PizzaSales
{
    public string Name { get; set; } = "";
    public int Quantity { get; set; }
    public int Revenue { get; set; }
}
