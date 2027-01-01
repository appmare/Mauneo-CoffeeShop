# Harbor Coffee: a .NET MAUI app and a real website from the same code

A small coffee roastery's app, built with .NET MAUI and served as a website by
[Mauneo](https://mauneo.com). It shows what a real site needs, in plain MAUI code:

- **A website navbar** from an ordinary `TabbedPage` (Island style, a menu button on phones).
- **Page addresses**: `/menu`, `/visit`, and `/menu/3/huila-las-flores` for each coffee. Links, reloads and Back work.
- **Search engines**: a description per page, titles like "Menu · Harbor Coffee", real `<h1>`/`<h2>` headings,
  crawlable links, a sitemap and robots file, and a real 404 for a coffee that isn't on the menu (`/menu/999`).
- **Server-only code**: the website reads the menu from a SQLite database and stores messages in it.
  The phone apps don't ship the database code; they use the menu built into the app.
- **Deploying**: a Dockerfile that publishes one native Linux binary with NativeAOT.

| Desktop | Phone |
| --- | --- |
| ![Home](docs/home.png) | ![Menu on a phone](docs/phone-menu.png) |
| ![A coffee](docs/coffee.png) | ![Visit and message form](docs/phone-visit.png) |

## Run it

You need the .NET 11 SDK and the .NET MAUI workload (`dotnet workload install maui`).

```bash
dotnet run --project src/HarborCoffee.Web
```

Open <http://localhost:5280>. The database (`harbor.db`) is created and filled on the first run.
Mauneo is free on localhost and private hosts, with no key.

The apps build from `src/HarborCoffee` as usual, for example `dotnet build src/HarborCoffee -f net11.0-android`.

### In the browser, with no server (preview)

`src/HarborCoffee.Browser` publishes the same app as plain web files: its C# becomes JavaScript and runs in the visitor's
browser. It is one project file; the app itself has no change for it. You also need [Node.js](https://nodejs.org) 22 or
later, on the computer that builds.

```bash
cd src/HarborCoffee.Browser
dotnet run                  # http://localhost:5290
dotnet publish -c Release   # the site: bin/Release/net11.0/publish/wwwroot
```

It uses [AppMare.Mauneo.Maui.Browser](https://www.nuget.org/packages/AppMare.Mauneo.Maui.Browser) 1.4.2-preview.5. Which of the two
to choose: [Mauneo's documentation](https://mauneo.com/docs.html#browser).

## How it fits together

```
src/
  HarborCoffee/            the MAUI app: pages, view models, the built-in menu. Also targets net11.0.
    Pages/ShopTabs.xaml    TabbedPage, a navbar on the web: web:TabbedPage.TabBarPlacement="Navbar"
    MauiProgram.cs         pages and their addresses: AddWebSection<MenuPage>("menu"), AddWebPage<CoffeePage, CoffeeViewModel>("menu/{id}/{slug?}")
    Services/              ICoffeeMenu, IMessageInbox, and the versions the apps use
  HarborCoffee.Web/        the website
    Program.cs             MapMauneo, plus the server's own services
    Data/CoffeeDatabase.cs SQLite: the menu and the messages
Dockerfile                 NativeAOT build of the website
```

The website gives the app its server-only services through the `CreateMauiApp` hook. Registered after the app's own,
they replace them, so every visitor reads and writes the same database:

```csharp
app.MapMauneo(() => MauiProgram.CreateMauiApp(b =>
{
    b.UseMauneo();
    b.Services.AddSingleton<ICoffeeMenu>(new DatabaseCoffeeMenu(database));
    b.Services.AddSingleton<IMessageInbox>(new DatabaseMessageInbox(database));
}), options =>
{
    options.Title = "Harbor Coffee";
    options.TitleFormat = "{0} · Harbor Coffee";
    options.LicenseKey = builder.Configuration["Mauneo:LicenseKey"];
    foreach (var coffee in database.GetCoffees())
        options.SitemapPaths.Add(coffee.Link);
});
```

Each coffee's page takes its id from the address and gives it back, so the address always matches the coffee shown
(`ViewModels/CoffeeViewModel.cs`, `IQueryAttributable` and `IWebRouteValues`). Links and the sitemap use the same
address, `/menu/3/huila-las-flores`, built with `WebRoutes.Slug` (`Models/Coffee.cs`). When the id names no coffee,
the view model sets `IsMissing`, and the page's `mw:Seo.NotFound="{Binding IsMissing}"` makes the server answer 404.

## Put it online

```bash
docker build -t harbor-coffee .
docker run -p 8080:8080 -v harbor-data:/data -e MAUNEO_LICENSE_KEY="MW1.…" harbor-coffee
```

The Dockerfile builds only the website's part of the app (`-p:TargetFrameworks=net11.0`), so the build image
doesn't need the Android or iOS workloads. Allow WebSockets on your host, and use sticky sessions if you run more
than one instance. The [deploy guide](https://mauneo.com/deploy.html) has setups for Google Cloud Run,
Azure App Service and a Linux server. A site in production needs a license for each developer, from $599 a year.

## More samples

- [Mauneo-Starter](https://github.com/appmare/Mauneo-Starter): `dotnet new maui` plus a web project, one commit per step.
- [Mauneo-Starter-SingleProject](https://github.com/appmare/Mauneo-Starter-SingleProject): the same in one project.
- Or start from a template: `dotnet new install AppMare.Mauneo.Templates`, then `dotnet new mauneo -n MyApp`.

## More samples

All the samples, questions and bug reports are in [Mauneo: web support for .NET MAUI](https://github.com/appmare/Mauneo-Maui-Web).

## License

This sample is MIT. Mauneo itself is a commercial package by [AppMare](https://appmare.com), free for local development.
The coffees, café and address are made up for the sample.
