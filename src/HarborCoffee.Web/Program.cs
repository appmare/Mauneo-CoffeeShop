using HarborCoffee;
using HarborCoffee.Services;
using HarborCoffee.Web.Data;
using MauiWeb.Hosting;

var builder = WebApplication.CreateBuilder(args);

// One database for the whole site. Its path comes from configuration (appsettings.json or an environment variable).
var database = new CoffeeDatabase(builder.Configuration.GetConnectionString("Coffee") ?? "Data Source=harbor.db");
database.EnsureCreated();

var app = builder.Build();

// Every visitor gets their own instance of the MAUI app. The hook adds MauiWeb and the server-only services,
// which replace the app's built-in menu and inbox: all visitors read and write the same database.
app.MapMauiWeb(() => MauiProgram.CreateMauiApp(b =>
{
    b.UseMauiWeb();
    b.Services.AddSingleton<ICoffeeMenu>(new DatabaseCoffeeMenu(database));
    b.Services.AddSingleton<IMessageInbox>(new DatabaseMessageInbox(database));
}), options =>
{
    options.Title = "Harbor Coffee";
    // "Menu · Harbor Coffee" in browser tabs and search results; the app's own tabs keep "Menu".
    options.TitleFormat = "{0} · Harbor Coffee";
    options.Description = "Small-batch coffee roasted twice a week by the harbor.";
    options.ThemeColor = "#F7F1E8";
    options.ColorScheme = "light";

    // Free on localhost and private hosts. A public domain reads its key from configuration:
    // MauiWeb__LicenseKey or MAUIWEB_LICENSE_KEY as an environment variable, never in the repository.
    options.LicenseKey = builder.Configuration["MauiWeb:LicenseKey"];

    // The sitemap lists the tabs by itself; each coffee's page is added here.
    foreach (var coffee in database.GetCoffees())
        options.SitemapPaths.Add(coffee.Link);
});

app.Run();
