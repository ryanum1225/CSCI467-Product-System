using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Sqlite;
using PartSystem.Data;
using PartSystem.Services;
using System.Net.Http;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<PartsDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("partContext")));

builder.Services.AddScoped<RefactorBrackets>();
builder.Services.AddScoped<AccessLeg>();
builder.Services.AddScoped<DbSeeder>();
builder.Services.AddScoped<AuthPurchase>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://blitz.cs.niu.edu/CreditCard/") });

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Call the DbSeeder to seed our database with test data.
/*
 * The DbSeeder does not use valid PartNumbers, meaning that the inventory seed data sometimes references parts that do
 * not exist. Do not use at all costs.
 */
//using (var scope = app.Services.CreateScope())
//{
//    var serv = scope.ServiceProvider;

//    var context = serv.GetRequiredService<PartsDbContext>();
//    var legacy = serv.GetRequiredService<AccessLeg>();
//    await DbSeeder.InitializeInventory(context, legacy);
//}

app.UseSession();

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
