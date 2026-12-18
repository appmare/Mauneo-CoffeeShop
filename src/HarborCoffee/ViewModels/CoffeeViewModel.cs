using CommunityToolkit.Mvvm.ComponentModel;
using HarborCoffee.Models;
using HarborCoffee.Services;
using MauiWeb.Navigation;

namespace HarborCoffee.ViewModels;

/// <summary>One coffee. Its id comes from the address (/menu/3) and goes back into it.</summary>
public partial class CoffeeViewModel(ICoffeeMenu menu) : ObservableObject, IQueryAttributable, IWebRouteValues
{
    // Kept as soon as the address arrives, so the address is right before the coffee has loaded.
    public int Id { get; private set; }

    [ObservableProperty]
    public partial Coffee? Coffee { get; set; }

    /// <summary>True when the address names a coffee that isn't on the menu: the page answers HTTP 404 (Seo.NotFound).</summary>
    [ObservableProperty]
    public partial bool IsMissing { get; set; }

    // Address to page: "menu/3" gives id = "3".
    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var value) && int.TryParse(value?.ToString(), out var id))
        {
            Id = id;
            Coffee = await menu.GetAsync(id);
        }
        IsMissing = Coffee is null;
    }

    // Page to address: shown as /menu/3/huila-las-flores (the name part comes from the page title).
    public IReadOnlyDictionary<string, object?> RouteValues =>
        new Dictionary<string, object?> { ["id"] = Id };
}
