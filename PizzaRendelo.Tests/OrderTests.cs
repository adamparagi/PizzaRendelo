using PizzaRendelo.Models;
using Xunit;

namespace PizzaRendelo.Tests;

// Egységtesztek a rendelés üzleti szabályaira. Nincs bennük adatbázis, böngésző vagy controller:
// a szabályok az Order osztályban élnek, ezért önmagukban, gyorsan ellenőrizhetők.
// Minden teszt három részből áll: előkészítés (Arrange), művelet (Act), ellenőrzés (Assert).
public class OrderTests
{
    // Segédfüggvény: egy rendelés, amit a megadott számú lépéssel már továbbléptettek.
    private static Order OrderAdvanced(int steps)
    {
        var order = new Order();
        for (var i = 0; i < steps; i++)
        {
            order.Advance();
        }
        return order;
    }

    [Fact]
    public void UjRendeles_LeadvaAllapotbanIndul()
    {
        var order = new Order();

        Assert.Equal(OrderStatus.Placed, order.Status);
    }

    // A teljes folyamat: hányadik lépés után milyen állapotban kell lennie a rendelésnek.
    [Theory]
    [InlineData(1, OrderStatus.Accepted)]
    [InlineData(2, OrderStatus.InPreparation)]
    [InlineData(3, OrderStatus.OutForDelivery)]
    [InlineData(4, OrderStatus.Delivered)]
    public void Leptetes_MindigEgyLepessselVisziElore(int steps, OrderStatus expected)
    {
        var order = OrderAdvanced(steps);

        Assert.Equal(expected, order.Status);
    }

    [Fact]
    public void KiszallitottRendeles_NemLeptethetoTovabb()
    {
        var order = OrderAdvanced(4);

        Assert.Null(order.NextStatus);
        Assert.Throws<InvalidOperationException>(() => order.Advance());
        Assert.Equal(OrderStatus.Delivered, order.Status);
    }

    [Fact]
    public void LeadottRendeles_Lemondhato()
    {
        var order = new Order();

        Assert.True(order.CanCancel);
        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    // A legfontosabb üzleti szabály: elfogadás után már semmilyen állapotból nem lehet lemondani.
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void ElfogadottRendeles_NemMondhatoLe(int steps)
    {
        var order = OrderAdvanced(steps);
        var statusBefore = order.Status;

        Assert.False(order.CanCancel);
        Assert.Throws<InvalidOperationException>(() => order.Cancel());
        Assert.Equal(statusBefore, order.Status);
    }

    [Fact]
    public void LemondottRendeles_NemLeptetheto_EsNemMondhatoLeUjra()
    {
        var order = new Order();
        order.Cancel();

        Assert.Null(order.NextStatus);
        Assert.False(order.CanCancel);
        Assert.Throws<InvalidOperationException>(() => order.Advance());
        Assert.Throws<InvalidOperationException>(() => order.Cancel());
    }

    [Fact]
    public void Vegosszeg_ATetelekbolSzamolodik()
    {
        var order = new Order();
        order.Items.Add(new OrderItem { PizzaName = "Margherita", UnitPrice = 2490, Quantity = 2 });
        order.Items.Add(new OrderItem { PizzaName = "Hawaii", UnitPrice = 2990, Quantity = 1 });

        Assert.Equal(7970, order.Total);
    }

    [Fact]
    public void UresRendeles_VegosszegeNulla()
    {
        var order = new Order();

        Assert.Equal(0, order.Total);
    }

    [Fact]
    public void Tetel_SorosszegeAzEgysegarSzorozvaADarabszammal()
    {
        var item = new OrderItem { UnitPrice = 3190, Quantity = 3 };

        Assert.Equal(9570, item.LineTotal);
    }

    // A felületen minden állapotnak magyar neve van, egyik sem maradhat angol belső név.
    [Theory]
    [InlineData(OrderStatus.Placed, "Leadva")]
    [InlineData(OrderStatus.Accepted, "Elfogadva")]
    [InlineData(OrderStatus.InPreparation, "Készül")]
    [InlineData(OrderStatus.OutForDelivery, "Kiszállítás alatt")]
    [InlineData(OrderStatus.Delivered, "Kiszállítva")]
    [InlineData(OrderStatus.Cancelled, "Lemondva")]
    public void Allapotok_MagyarNevetKapnak(OrderStatus status, string expected)
    {
        Assert.Equal(expected, status.ToDisplayName());
    }

    [Fact]
    public void Pizza_KepNelkulAltalanosRajzotMutat()
    {
        var pizza = new Pizza { Name = "Új pizza" };

        Assert.Equal("/images/pizzas/placeholder.svg", pizza.ImagePath);
    }
}
