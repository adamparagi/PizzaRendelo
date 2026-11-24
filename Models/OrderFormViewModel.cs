using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace PizzaRendelo.Models;

// A rendelési űrlap saját modellje (view model): csak azt tartalmazza, amit a vevő megadhat.
// Árat szándékosan nem fogad: azt a szerver mindig az adatbázisból veszi, így egy
// kézzel átírt kéréssel sem lehet olcsóbban rendelni.
public class OrderFormViewModel
{
    public List<OrderLineInput> Lines { get; set; } = new();

    [Required(ErrorMessage = "A név megadása kötelező.")]
    [StringLength(60, ErrorMessage = "A név legfeljebb 60 karakter lehet.")]
    [Display(Name = "Név")]
    public string CustomerName { get; set; } = "";

    [Required(ErrorMessage = "A szállítási cím megadása kötelező.")]
    [StringLength(200, ErrorMessage = "A cím legfeljebb 200 karakter lehet.")]
    [Display(Name = "Szállítási cím")]
    public string Address { get; set; } = "";

    [Required(ErrorMessage = "A telefonszám megadása kötelező.")]
    [RegularExpression(@"^\+?[0-9 ()/-]{7,20}$", ErrorMessage = "Adj meg egy érvényes telefonszámot (pl. +36 30 123 4567).")]
    [Display(Name = "Telefonszám")]
    public string Phone { get; set; } = "";

    [StringLength(300, ErrorMessage = "A megjegyzés legfeljebb 300 karakter lehet.")]
    [Display(Name = "Megjegyzés (nem kötelező)")]
    public string? Note { get; set; }
}

public class OrderLineInput
{
    public int PizzaId { get; set; }

    public int Quantity { get; set; }

    // Csak a megjelenítéshez: ezeket mindig a szerver tölti ki az adatbázisból,
    // a [BindNever] miatt a böngészőből beküldött értéküket figyelmen kívül hagyja.
    [BindNever] public string Name { get; set; } = "";
    [BindNever] public string Description { get; set; } = "";
    [BindNever] public int Price { get; set; }
    [BindNever] public string ImagePath { get; set; } = "";
}
