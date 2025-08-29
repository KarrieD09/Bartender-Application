using Bar.Data;
using Bar.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<Context>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Context>();
    db.Database.EnsureCreated();

    if (!db.Drinks.Any())
    {
        db.Drinks.AddRange(
            new Drinks { DrinkName = "Margarita", Details = "Tequila, Lime, Triple Sec", DrinkPrice = 12 },
            new Drinks { DrinkName = "Mojito", Details = "Rum, Mint, Sugar, Lime, Soda", DrinkPrice = 10 },
            new Drinks { DrinkName = "Martini", Details = "Gin, Vermouth", DrinkPrice = 15 }
        );
        db.SaveChanges();
    }
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=CreatingOrders}/{action=Index}/{id?}");

app.Run();
