# PizzaRendelő

Online pizzarendelő webalkalmazás egy kitalált pizzéria számára. A vevők az étlapról rendelhetnek és követhetik a rendelésük állapotát, az üzlet (admin) fogadja és lépteti a rendeléseket, kezeli az étlapot és statisztikát lát.

Egyetemi féléves projekt: *Üzleti alkalmazások fejlesztése*, SZTE FOSZK, programtervező informatikus, 2026 ősz. Készítette: **Paragi Ádám**.

A részletes fejlesztői dokumentáció: [docs/DOKUMENTACIO.md](docs/DOKUMENTACIO.md)

## Funkciók

| Szereplő | Mit tud |
|---|---|
| Látogató | Főoldal, étlap képekkel, regisztráció, belépés |
| Vevő (bejelentkezve) | Rendelés leadása, rendelései és azok állapota, lemondás az elfogadásig |
| Admin | Rendelések fogadása, léptetése és elutasítása, pizzák felvétele és szerkesztése, levétel az étlapról, statisztika |

A rendelés üzleti folyamata: **Leadva → Elfogadva → Készül → Kiszállítás alatt → Kiszállítva**, illetve **Lemondva** (csak a még el nem fogadott rendelés).

## Technológia

- ASP.NET Core MVC, .NET 10, C# 14
- Entity Framework Core 10, SQLite, migrációk
- ASP.NET Core Identity (bejelentkezés, Admin szerepkör)
- Bootstrap 5, saját arculat, saját tárhelyről betöltött betűtípusok
- xUnit egységtesztek, GitHub Actions (automatikus build és teszt)

## Indítás nulláról

Szükséges: [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) és Git.

```bash
# 1. A projekt letöltése
git clone git@github.com:adamparagi/PizzaRendelo.git
cd PizzaRendelo

# 2. A projekthez tartozó eszközök (dotnet-ef) telepítése a tool-manifest alapján
dotnet tool restore

# 3. Az adatbázis felépítése a migrációkból (létrejön az app.db, benne a kezdő étlap)
dotnet ef database update

# 4. Az admin jelszavának beállítása (a jelszó a felhasználói profilban tárolódik, nem a repóban)
#    Legalább 6 karakter, kis- és nagybetű, szám és speciális karakter.
dotnet user-secrets set "Seed:AdminPassword" "Valami-Eros-Jelszo1"

# 5. Indítás
dotnet run
```

Ezután a böngészőben: `http://localhost:5073`

**Admin belépés:** `admin@pizzarendelo.local` és a 4. lépésben megadott jelszó. Az admin fiókot és az Admin szerepkört az alkalmazás az első indításkor automatikusan létrehozza. Vevőként a **Regisztráció** menüponttal lehet fiókot nyitni.

**Tesztek futtatása:**

```bash
dotnet test PizzaRendelo.Tests
```

## Projekt szerkezete

```
PizzaRendelo/
├── Controllers/        Kérések kezelése (Home, Menu, Orders, AdminPizzas, AdminOrders)
├── Models/             Pizza, Order, OrderItem, OrderStatus, űrlap modellek
├── Data/               DbContext, migrációk, Admin szerepkör és fiók létrehozása
├── Views/              Razor nézetek
├── wwwroot/            Stílus, betűtípusok, pizza képek, favicon
├── PizzaRendelo.Tests/ xUnit egységtesztek
├── .github/workflows/  CI: build és teszt minden Pull Requestnél
└── docs/               Fejlesztői dokumentáció
```

## Megjegyzések

- **Képek:** a pizza fotók egy svájci pizzéria weboldaláról származnak, kizárólag ehhez a nem nyilvános, oktatási célú demóhoz. Éles vagy nyilvános használat előtt saját vagy szabad felhasználású képekre kell cserélni őket.
- **Betűtípusok:** Alfa Slab One és Source Sans 3, SIL Open Font License, a Fontsource csomagokból.
- **Windows Smart App Control:** a projektben `UseAppHost=false` van beállítva, így az alkalmazás a Microsoft által aláírt `dotnet.exe`-n keresztül indul. Ha a Windows alkalmazásvezérlése mégis letiltja a lefordított fájlt, az az operációs rendszer beállítása, nem a projekt hibája.
