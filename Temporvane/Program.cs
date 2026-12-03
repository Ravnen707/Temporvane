using Microsoft.Data.Sqlite;
using Temporvane.Data;
using Temporvane.Repositories;
using Temporvane.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("The DefaultConnection connection string is missing."));

connectionString.DataSource = Path.GetFullPath(
    connectionString.DataSource, builder.Environment.ContentRootPath);
builder.Configuration["ConnectionStrings:DefaultConnection"] = connectionString.ToString();

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<DatabaseInitializer>();
builder.Services.AddScoped<CountdownRepository>();
builder.Services.AddScoped<CountdownService>();

var app = builder.Build();

app.Services.GetRequiredService<DatabaseInitializer>().InitializeDatabase();

app.UseStaticFiles();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

