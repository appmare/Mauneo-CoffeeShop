namespace HarborCoffee.Models;

/// <summary>A coffee on the menu.</summary>
public sealed record Coffee(int Id, string Name, string Origin, string Roast, string Notes, string Description, decimal Price)
{
    public string PriceText => Price.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("en-US"));

    /// <summary>The coffee's web address, also used as a crawlable link on the menu.</summary>
    public string Link => $"/menu/{Id}";
}
