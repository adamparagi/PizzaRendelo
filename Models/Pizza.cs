using System.ComponentModel.DataAnnotations;

namespace PizzaRendelo.Models;

public class Pizza
{
    // Az "Id" nevű tulajdonságot az EF automatikusan elsődleges kulcsnak veszi,
    // az értékét pedig az adatbázis osztja ki.
    public int Id { get; set; }

    [Required(ErrorMessage = "A név megadása kötelező.")]
    [StringLength(60, ErrorMessage = "A név legfeljebb 60 karakter lehet.")]
    [Display(Name = "Név")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "A feltétek megadása kötelező.")]
    [StringLength(300, ErrorMessage = "A leírás legfeljebb 300 karakter lehet.")]
    [Display(Name = "Leírás (feltétek)")]
    public string Description { get; set; } = "";

    // Egész forintban tároljuk: a forintnak nincs fillére, és az SQLite a tizedes
    // (decimal) típussal nem tud rendezni és összegezni, az egész számmal igen.
    [Range(1, 100000, ErrorMessage = "Az ár 1 és 100 000 Ft között lehet.")]
    [Display(Name = "Ár (Ft)")]
    public int Price { get; set; }

    // Pizzát soha nem törlünk, csak levesszük az étlapról. Ha törölnénk,
    // a múltbeli rendelések tételei elveszítenék, melyik pizzára vonatkoztak.
    [Display(Name = "Rendelhető")]
    public bool IsAvailable { get; set; } = true;

    // A kép fájlneve a wwwroot/images/pizzas mappában. Nem kötelező: kép nélkül
    // egy általános pizza rajz jelenik meg, így egy új pizza sosem néz ki hibásan.
    [StringLength(100)]
    [Display(Name = "Kép")]
    public string? ImageFileName { get; set; }

    // A böngészőnek szóló útvonal. Nincs settere, ezért nem lesz belőle adatbázis oszlop.
    public string ImagePath => string.IsNullOrEmpty(ImageFileName)
        ? "/images/pizzas/placeholder.svg"
        : $"/images/pizzas/{ImageFileName}";
}
