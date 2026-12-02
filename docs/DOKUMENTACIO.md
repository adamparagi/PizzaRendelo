# PizzaRendelő: fejlesztői dokumentáció

*Üzleti alkalmazások fejlesztése, SZTE FOSZK, 2026 ősz. Paragi Ádám.*

A telepítés és indítás lépései a [README](../README.md)-ben vannak. Ez a dokumentum azt írja le, **mit** csinál a rendszer, **miért** épül így fel, és **hogyan** ellenőriztük.

## Tartalom

1. [Cél és üzleti igény](#1-cél-és-üzleti-igény)
2. [Szereplők és jogosultságok](#2-szereplők-és-jogosultságok)
3. [Felhasználói történetek](#3-felhasználói-történetek)
4. [Az üzleti folyamat: a rendelés állapotai](#4-az-üzleti-folyamat-a-rendelés-állapotai)
5. [Architektúra](#5-architektúra)
6. [Adatmodell](#6-adatmodell)
7. [Biztonság](#7-biztonság)
8. [Tesztelés](#8-tesztelés)
9. [Fejlesztési folyamat és verziókezelés](#9-fejlesztési-folyamat-és-verziókezelés)
10. [Tervezési döntések](#10-tervezési-döntések)
11. [Ismert korlátok és továbbfejlesztés](#11-ismert-korlátok-és-továbbfejlesztés)

## 1. Cél és üzleti igény

Egy kisebb pizzéria telefonos rendelésfelvétele lassú és hibára hajlamos: elírt cím, elfelejtett tétel, a vevő nem tudja, hol tart a rendelése, és a konyha nem látja egy helyen a sort. A PizzaRendelő ezt váltja ki:

- a **vevő** maga állítja össze és adja le a rendelést, és látja, melyik állapotban van;
- az **üzlet** egy listában látja a folyamatban lévő rendeléseket érkezési sorrendben, és egy gombnyomással lépteti őket;
- az **üzletvezető** naprakész statisztikát lát (napi bevétel, legnépszerűbb pizzák).

Hatókörön kívül (tudatos döntés): online fizetés, kiszállítási zónák és térkép, feltétek egyenkénti összeállítása. Ezek nem szükségesek az üzleti folyamat bemutatásához, viszont jelentős biztonsági és jogi terhet hoznának (pl. kártyaadatok kezelése).

## 2. Szereplők és jogosultságok

| Szereplő | Hogyan jön létre | Mit érhet el |
|---|---|---|
| Látogató | nincs belépve | Főoldal, Étlap, Regisztráció, Belépés |
| Vevő | regisztrációval; minden regisztrált felhasználó vevő | + Rendelés leadása, Rendeléseim, saját rendelés részletei és lemondása |
| Admin | az alkalmazás indításkor hozza létre (`Data/SeedData.cs`), `Admin` szerepkörrel | + Rendelések kezelése, Pizzák kezelése, Statisztika |

A jogosultságot a szerver ellenőrzi minden kérésnél, a controllerek `[Authorize]` attribútumával. A menüpontok elrejtése csak kényelmi funkció, nem védelem.

## 3. Felhasználói történetek

Formátum: *Szereplőként szeretnék ..., hogy ...* Alatta az elfogadási kritériumok, amelyek teljesülése a kézi tesztekben (8. fejezet) ellenőrizve van.

**US-01 Étlap böngészése.** Látogatóként szeretném látni a rendelhető pizzákat képpel és árral, hogy eldöntsem, mit kérek.
- Csak a rendelhető pizzák jelennek meg, ár szerint növekvő sorrendben.
- Az árak magyar formátumban látszanak (pl. 2 490 Ft), telefonon egy oszlopban.

**US-02 Rendelés leadása.** Vevőként szeretnék pár kattintással rendelni, hogy ne kelljen telefonálnom.
- Belépés nélkül a rendelés oldal a belépésre irányít.
- Legalább egy pizza, név, cím és érvényes telefonszám nélkül a rendelés nem adható le, a hibák magyarul jelennek meg.
- A végösszeg a darabszám változtatásakor azonnal frissül.
- Az előző rendelés szállítási adatai előre ki vannak töltve.

**US-03 Rendelés követése.** Vevőként szeretném látni, hol tart a rendelésem, hogy tudjam, mikor érkezik.
- A Rendeléseim oldalon a saját rendelések látszanak, a legújabb felül.
- A részletek oldalon az állapot lépései kiemelve látszanak.
- Más vevő rendelése címmel sem érhető el (404).

**US-04 Lemondás.** Vevőként szeretném lemondani a rendelést, ha meggondoltam magam, amíg az üzlet még nem kezdett bele.
- Leadva állapotban van Lemondás gomb, utána nincs.
- Elfogadott rendelés lemondását a szerver akkor is elutasítja, ha a kérést kézzel küldik.

**US-05 Rendelések fogadása.** Az üzlet nevében szeretném látni és léptetni a beérkező rendeléseket, hogy a konyha sorrendben dolgozhasson.
- A folyamatban lévő rendelések a legrégebbivel kezdve látszanak.
- Minden rendelésnél egy gomb a következő állapotra, Leadva állapotban Elutasítás is.
- Állapot nem ugorható át, kiszállított vagy lemondott rendelés nem léptethető.

**US-06 Étlap kezelése.** Adminként szeretnék pizzát felvenni, módosítani és levenni az étlapról, hogy az étlap naprakész legyen.
- Pizza nem törölhető, csak levehető az étlapról; a régi rendelések érintetlenek maradnak.
- Árváltozás után a korábbi rendelések az eredeti árat mutatják.

**US-07 Statisztika.** Üzletvezetőként szeretném látni a napi forgalmat és a legnépszerűbb pizzákat, hogy tudjak tervezni.
- A lemondott rendelések nem számítanak bele a bevételbe.

## 4. Az üzleti folyamat: a rendelés állapotai

```mermaid
stateDiagram-v2
    state "Leadva" as Placed
    state "Elfogadva" as Accepted
    state "Készül" as InPreparation
    state "Kiszállítás alatt" as OutForDelivery
    state "Kiszállítva" as Delivered
    state "Lemondva" as Cancelled
    [*] --> Placed: vevő leadja
    Placed --> Accepted: admin Tovább
    Placed --> Cancelled: vevő lemondja vagy admin elutasítja
    Accepted --> InPreparation: admin Tovább
    InPreparation --> OutForDelivery: admin Tovább
    OutForDelivery --> Delivered: admin Tovább
    Delivered --> [*]
    Cancelled --> [*]
```

| Átmenet | Ki indítja | Feltétel | Hol van a kódban | Egységteszt |
|---|---|---|---|---|
| → Leadva | Vevő | legalább 1 rendelhető pizza, érvényes adatok | `OrdersController.Create` | `UjRendeles_LeadvaAllapotbanIndul` |
| Leadva → Elfogadva → Készül → Kiszállítás alatt → Kiszállítva | Admin | mindig csak a következő állapot | `Order.Advance()`, `Order.NextStatus` | `Leptetes_MindigEgyLepessselVisziElore` |
| Kiszállítva → bármi | | tiltott | `Order.NextStatus == null` | `KiszallitottRendeles_NemLeptethetoTovabb` |
| Leadva → Lemondva | Vevő vagy Admin | csak Leadva állapotból | `Order.Cancel()`, `Order.CanCancel` | `LeadottRendeles_Lemondhato` |
| Elfogadva vagy később → Lemondva | | tiltott | `Order.CanCancel == false` | `ElfogadottRendeles_NemMondhatoLe` |
| Lemondva → bármi | | tiltott | | `LemondottRendeles_NemLeptetheto_EsNemMondhatoLeUjra` |

A szabályok egyetlen helyen vannak, a `Models/Order.cs` osztályban. Az állapot kívülről nem írható (`private set`), csak az `Advance()` és a `Cancel()` metódus változtathatja meg. A controllerek nem döntenek, csak megkérdezik a rendelést (`CanCancel`, `NextStatus`). Így a vevő és az admin oldala ugyanazt a szabályt használja, és a szabály adatbázis nélkül tesztelhető.

## 5. Architektúra

Az alkalmazás az **MVC** (Model, View, Controller) mintát követi:

- **Model** (`Models/`): az adatok és az üzleti szabályok (pl. `Order.Advance()`).
- **View** (`Views/`): Razor nézetek, csak megjelenítés, logika nélkül.
- **Controller** (`Controllers/`): fogadja a kérést, ellenőrzi a jogosultságot és a bemenetet, az adatbázisból dolgozik, majd átadja a modellt a nézetnek.

Egy kérés útja (példa: a vevő leadja a rendelést):

```mermaid
flowchart LR
    B[Böngésző<br/>POST /Orders/Create] --> R[Routing<br/>Program.cs]
    R --> A[Authentikáció és<br/>authorizáció]
    A --> C[OrdersController.Create<br/>validáció, ár az adatbázisból]
    C --> D[(ApplicationDbContext<br/>SQLite)]
    C --> V[Átirányítás:<br/>Orders/Details]
    V --> B
```

| Controller | Jogosultság | Feladat |
|---|---|---|
| `HomeController` | bárki | Főoldal (a 3 legtöbbet rendelt pizza), Adatvédelem |
| `MenuController` | bárki | Étlap |
| `OrdersController` | bejelentkezett vevő, csak saját rendelések | Rendelés leadása, Rendeléseim, részletek, lemondás |
| `AdminPizzasController` | Admin | Pizza felvétele, szerkesztése, étlapra fel és le |
| `AdminOrdersController` | Admin | Rendelések listája, léptetés, elutasítás, statisztika |

A bejelentkezés oldalait (regisztráció, belépés, fiók) az ASP.NET Core Identity beépített felülete adja.

## 6. Adatmodell

```mermaid
erDiagram
    AspNetUsers ||--o{ Orders : "lead"
    Orders ||--|{ OrderItems : "tartalmaz"
    Pizzas ||--o{ OrderItems : "hivatkozik"
    AspNetUsers }o--o{ AspNetRoles : "szerepkör"

    Pizzas {
        int Id PK
        string Name
        string Description
        int Price "egész forint"
        bool IsAvailable "étlapon van-e"
        string ImageFileName "nem kötelező"
    }
    Orders {
        int Id PK
        string UserId FK
        datetime CreatedAt "UTC"
        string CustomerName
        string Address
        string Phone
        string Note "nem kötelező"
        string Status "szövegként: Placed, Accepted..."
    }
    OrderItems {
        int Id PK
        int OrderId FK
        int PizzaId FK
        string PizzaName "pillanatkép"
        int UnitPrice "pillanatkép"
        int Quantity "1-20"
    }
```

Az adatbázis kizárólag migrációkból épül fel (`Data/Migrations/`), az adatbázis fájl nincs a repóban:

| Migráció | Tartalom |
|---|---|
| `CreateIdentitySchema` | Felhasználók és szerepkörök táblái (Identity) |
| `AddPizza` | Pizzák táblája és a kezdő étlap |
| `AddOrders` | Rendelések és tételek, kapcsolatok, index |
| `PizzaKepek` | Kép mező, a kezdő étlap frissítése |

Kapcsolati szabályok:
- **Rendelés → tételek:** Cascade. A tételek a rendelés nélkül értelmetlenek.
- **Tétel → pizza:** Restrict. Amíg rendelés hivatkozik egy pizzára, az nem törölhető.
- **Rendelés → felhasználó:** Restrict.

## 7. Biztonság

| Fenyegetés | Védekezés | Hol |
|---|---|---|
| Illetéktelen hozzáférés az admin oldalakhoz | `[Authorize(Roles = Roles.Admin)]` a teljes controlleren, szerver oldali ellenőrzés minden kérésnél | `AdminPizzasController`, `AdminOrdersController` |
| Más vevő rendelésének megnézése azonosító átírásával (IDOR) | Minden lekérdezés a tulajdonosra is szűr; idegen rendelésre 404 | `OrdersController.Details`, `Cancel` |
| Olcsóbb rendelés a beküldött ár átírásával | Az űrlap nem fogad árat; név és ár mindig az adatbázisból; a böngészőben számolt végösszeg csak tájékoztató | `OrderFormViewModel`, `OrdersController.Create` |
| Overposting (nem kívánt mezők beküldése) | Külön view model a rendeléshez, `[Bind]` az admin űrlapokon, `[BindNever]` a megjelenítési mezőkön | `Models/`, `AdminPizzasController` |
| CSRF (idegen oldal a felhasználó nevében küld űrlapot) | Minden állapotváltoztató művelet POST, `[ValidateAntiForgeryToken]` | minden controller |
| XSS (rosszindulatú szkript a bevitt szövegben) | A Razor minden kiírt értéket kódol | minden nézet |
| SQL injection | Csak Entity Framework lekérdezések, paraméterezve; kézzel összerakott SQL nincs | minden adatbázis művelet |
| Path traversal a kép fájlnévvel | Csak a `wwwroot/images/pizzas` mappában ténylegesen létező fájlnév fogadható el | `AdminPizzasController.ValidateImage` |
| Titok a forráskódban | Az admin jelszó a user-secrets tárolóban, nem a repóban és nem az `appsettings.json`-ban | `Data/SeedData.cs` |
| Jelszavak kiszivárgása | Az Identity sózott hash-t tárol, nem jelszót | ASP.NET Core Identity |
| Bemeneti hibák | Adatannotációk (kötelező mezők, hossz, ártartomány, telefonszám formátum), magyar hibaüzenetek, szerver és böngésző oldali ellenőrzés | `Models/` |

## 8. Tesztelés

### Automatikus egységtesztek

Projekt: `PizzaRendelo.Tests` (xUnit), **22 teszt**, futtatás: `dotnet test PizzaRendelo.Tests`. A tesztek a rendelés üzleti szabályait ellenőrzik adatbázis és böngésző nélkül, Arrange, Act, Assert szerkezetben.

| Teszt | Mit ellenőriz |
|---|---|
| `UjRendeles_LeadvaAllapotbanIndul` | Új rendelés Leadva állapotú |
| `Leptetes_MindigEgyLepessselVisziElore` (4 eset) | Minden léptetés pontosan a következő állapotba visz |
| `KiszallitottRendeles_NemLeptethetoTovabb` | Kiszállított rendelés nem léptethető, kivételt dob |
| `LeadottRendeles_Lemondhato` | Leadott rendelés lemondható |
| `ElfogadottRendeles_NemMondhatoLe` (4 eset) | Elfogadás után egyik állapotból sem mondható le |
| `LemondottRendeles_NemLeptetheto_EsNemMondhatoLeUjra` | Lemondott rendelés végállapot |
| `Vegosszeg_ATetelekbolSzamolodik` | 2 × 2 490 + 1 × 2 990 = 7 970 Ft |
| `UresRendeles_VegosszegeNulla`, `Tetel_Sorosszege...` | Összegzés határesetei |
| `Allapotok_MagyarNevetKapnak` (6 eset) | Minden állapotnak van magyar neve |
| `Pizza_KepNelkulAltalanosRajzotMutat` | Kép nélküli pizza alapértelmezett képet kap |

### Folyamatos integráció (CI)

A `.github/workflows/ci.yml` minden Pull Requestnél és a main ágra történő feltöltésnél egy tiszta Linux gépen lefordítja a projektet és lefuttatja a teszteket. Hibás build vagy elbukott teszt esetén a Pull Request mellett piros jelzés jelenik meg.

### Kézi tesztesetek

| Azonosító | Lépések | Elvárt eredmény | Eredmény |
|---|---|---|---|
| TC-01 | Kijelentkezve: Étlap → Rendelés leadása | Belépés oldalra irányít | Megfelelt |
| TC-02 | Vevőként üres rendelési űrlap elküldése | Magyar hibaüzenetek, nincs mentés | Megfelelt |
| TC-03 | 2 Margherita + 1 Hawaii | Végösszeg 7 970 Ft, rendelés Leadva | Megfelelt |
| TC-04 | Telefonszám: `abc` | Formátum hibaüzenet | Megfelelt |
| TC-05 | Leadott rendelés lemondása | Lemondva, a gomb eltűnik | Megfelelt |
| TC-06 | Másik vevővel `/Orders/Details/{id}` | 404 | Megfelelt |
| TC-07 | Vevőként `/AdminPizzas`, `/AdminOrders` | Hozzáférés megtagadva | Megfelelt |
| TC-08 | Admin: Tovább lépésenként Kiszállítváig | Minden lépés látszik a vevőnél, végén kikerül a folyamatban lévők közül | Megfelelt |
| TC-09 | Admin: Leadott rendelés elutasítása | Vevőnél Lemondva | Megfelelt |
| TC-10 | Admin: pizza levétele az étlapról | Étlapon nincs, admin listában szürkén megvan | Megfelelt |
| TC-11 | Admin: árváltozás után régi rendelés megnyitása | A régi ár látszik | Megfelelt |
| TC-12 | Telefonon végigkattintás (saját készülék és böngésző telefon nézete) | Minden oldal használható, nincs vízszintes görgetés | Megfelelt |

## 9. Fejlesztési folyamat és verziókezelés

A fejlesztés a **GitHub Flow** szerint zajlott: a `main` ág mindig működő állapotban van, minden funkció külön ágon készült, és Pull Requesttel került vissza a mainbe. A commitok egy-egy logikai változást tartalmaznak, magyar, leíró üzenettel.

| Pull Request | Ág | Tartalom |
|---|---|---|
| #1 | `feature/etlap` | Pizza modell, migráció, kezdő étlap, Étlap oldal |
| #2 | `feature/szerepkorok` | Admin szerepkör és fiók, pizzakezelés, magyar felület |
| #3 | `feature/rendeles` | Rendelés és tétel modell, állapotszabályok, rendelés leadása, lemondás |
| #4 | `feature/admin-rendelesek` | Admin rendeléskezelés és statisztika |
| #5 | `feature/tesztek-es-kepek` | Egységtesztek, CI, pizza képek |
| #6, #7 | `feature/design` | Arculat, főoldal, betűtípusok, favicon |

## 10. Tervezési döntések

| Döntés | Indoklás |
|---|---|
| SQLite adatbázis | Egyetlen fájl, nem kell külön szerver; fejlesztéshez és bemutatóhoz elég. Az EF miatt később cserélhető. |
| Ár egész forintban (`int`) | A forintnak nincs fillére, és az SQLite a tizedes típussal nem tud rendezni és összegezni. |
| Pizza törlése helyett `IsAvailable` | A régi rendelések tételei mindig megtalálják a pizzájukat. |
| Név és ár pillanatképe a tételben | A már leadott rendelés nem változik meg, ha később árat emelünk, mint egy kiállított számla. |
| Végösszeg nincs tárolva | Mindig a tételekből számolódik, így nem lehet eltérés. |
| Állapot szövegként az adatbázisban | Olvasható, és nem romlik el, ha a felsorolás sorrendje változik. |
| Időpont UTC-ben | A téli és nyári időszámítás váltása nem keveri össze a sorrendet; kiíráskor helyi idő. |
| Üzleti szabályok a modellben | Egy helyen vannak, nem kerülhetők meg, és adatbázis nélkül tesztelhetők. |
| Külön view model a rendelési űrlaphoz | Overposting és ármanipuláció ellen. |
| ASP.NET Core Identity saját bejelentkezés helyett | A jelszókezelés a leggyakoribb biztonsági hibaforrás; a bevált keretrendszeri megoldás biztonságosabb. |
| Betűtípusok a projektben | Internet nélkül is működik, és a látogatók adatai nem kerülnek külső szolgáltatóhoz. |

## 11. Ismert korlátok és továbbfejlesztés

- **Egyidejű módosítás:** ha két admin egyszerre lépteti ugyanazt a rendelést, a később mentett nyer. Megoldás: konkurenciatoken (`RowVersion`) a rendelésen.
- **Nincs online fizetés és e-mail értesítés:** a fizetés átvételkor történik; az e-mailes fiók megerősítés ki van kapcsolva, mert nincs beállítva e-mail küldés.
- **Nincs valós idejű frissítés:** a vevőnek frissítenie kell az oldalt az új állapothoz. Továbbfejlesztés: SignalR.
- **Képek:** a demó képei nem szabad felhasználásúak, éles használat előtt cserélni kell őket.
- **Éles üzemhez** szükséges még: valódi adatbázis szerver, HTTPS tanúsítvány, a titkok környezeti változóban vagy titoktárolóban, naplózás és mentés.
