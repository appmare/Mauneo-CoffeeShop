using HarborCoffee.Pages;
using HarborCoffee.Services;
using HarborCoffee.ViewModels;
using MauiWeb.Navigation;
using Microsoft.Extensions.Logging;

namespace HarborCoffee;

public static class MauiProgram
{
    // The phone and desktop apps call CreateMauiApp(). The website (HarborCoffee.Web) passes its own setup
    // through the hook: UseMauiWeb(), and services that only exist on the server, such as the database.
    public static MauiApp CreateMauiApp(Action<MauiAppBuilder>? platform = null)
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Data. The website registers its own versions after these, and the last registration wins.
        builder.Services.AddSingleton<ICoffeeMenu, SampleCoffeeMenu>();
        builder.Services.AddSingleton<IMessageInbox, LocalMessageInbox>();

        // Pages and their web addresses. Tabs are sections: a link to "/menu" selects the Menu tab.
        // On phones and desktops these are ordinary dependency-injection registrations.
        builder.Services.AddTransient<ShopTabs>();
        builder.Services.AddWebSection<HomePage>("");
        builder.Services.AddWebSection<MenuPage>("menu");
        builder.Services.AddWebSection<VisitPage>("visit");
        builder.Services.AddWebPage<CoffeePage, CoffeeViewModel>("menu/{id}/{slug?}");
        builder.Services.AddTransient<MenuViewModel>();
        builder.Services.AddTransient<VisitViewModel>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        platform?.Invoke(builder);
        return builder.Build();
    }
}
