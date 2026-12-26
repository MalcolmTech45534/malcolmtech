 using Microsoft.EntityFrameworkCore;
using MalcolmCityCleaners.Components;
using MalcolmCityCleaners.Data;
using MalcolmCityCleaners.Models;
using MalcolmCityCleaners.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<PricingService>();
builder.Services.AddScoped<AuthService>();

var dbPath = Environment.GetEnvironmentVariable("DB_PATH") ?? "shinecity.db";
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
builder.Services.AddSingleton<MalcolmCityCleaners.Services.BookingService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext();
    db.Database.EnsureCreated();
    if (!db.Staffs.Any())
    {
        db.Staffs.Add(new Staff { Username = "admin", Password = "1234", Role = "Admin" });
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
    // Seed default logins
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Staffs.Any(s => s.Username == "admin"))
    {
        db.Staffs.Add(new Staff { Username = "admin", Password = "admin123", Role = "Admin" });
        db.Staffs.Add(new Staff { Username = "employee", Password = "employee123", Role = "Employee" });
        db.SaveChanges();
    }

    if (!db.Staffs.Any(s => s.Username == "cashier"))
        db.Staffs.Add(new Staff { Username = "cashier", Password = "1234", Role = "Cashier" });

    if (!db.Staffs.Any(s => s.Username == "cleaner"))
        db.Staffs.Add(new Staff { Username = "cleaner", Password = "1234", Role = "Cleaner" });

    db.SaveChanges();
}
app.Run();
