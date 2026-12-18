using MauiWeb.Navigation;

namespace HarborCoffee.Models;

/// <summary>A coffee on the menu.</summary>
public sealed record Coffee(int Id, string Name, string Origin, string Roast, string Notes, string Description, decimal Price)
{
    public string PriceText => Price.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("en-US"));

    /// <summary>The coffee's web address, the same in links, the sitemap and the page's canonical address
    /// (WebRoutes.Slug makes the name part the way MauiWeb does).</summary>
    public string Link => $"/menu/{Id}/{WebRoutes.Slug(Name)}";
}
