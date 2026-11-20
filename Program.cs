using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PizzaRendelo.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    {
        // Nincs beállítva e-mail küldés, ezért megerősítés nélkül is be lehet lépni.
        // Éles üzemben ezt vissza kellene kapcsolni, egy valódi e-mail szolgáltatással együtt.
        options.SignIn.RequireConfirmedAccount = false;
    })
    // Szerepkörök (Admin) bekapcsolása: e nélkül a [Authorize(Roles = ...)] nem működne.
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

await SeedData.InitializeAsync(app.Services);

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Sorrend számít: előbb kiderül, ki vagy (authentikáció), csak utána, mit tehetsz (authorizáció).
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
