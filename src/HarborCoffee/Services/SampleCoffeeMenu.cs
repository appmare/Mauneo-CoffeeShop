using HarborCoffee.Models;

namespace HarborCoffee.Services;

/// <summary>The menu built into the app. The website replaces it with a database.</summary>
public sealed class SampleCoffeeMenu : ICoffeeMenu
{
    public static readonly IReadOnlyList<Coffee> Coffees =
    [
        new(1, "Harbor House", "Colombia and Brazil", "Medium", "Milk chocolate, toasted almond",
            "Our everyday blend. Round and sweet as espresso, steady as filter coffee.", 16.00m),
        new(2, "Yirgacheffe Konga", "Ethiopia", "Light", "Jasmine, lemon, honey",
            "Washed coffee from smallholders around Konga. Floral and bright, best as pour-over.", 19.50m),
        new(3, "Huila Las Flores", "Colombia", "Medium", "Red apple, caramel",
            "A single farm in Huila, picked ripe and dried slowly. Clean and juicy.", 18.00m),
        new(4, "Cerrado Natural", "Brazil", "Medium-dark", "Cocoa, hazelnut",
            "Sun-dried on the patio. Heavy body, low acidity, great with milk.", 15.00m),
        new(5, "Night Shift Decaf", "Peru", "Medium", "Brown sugar, plum",
            "Decaffeinated with water only. All the taste, none of the late-night buzz.", 17.00m),
    ];

    public Task<IReadOnlyList<Coffee>> GetAllAsync() => Task.FromResult(Coffees);

    public Task<Coffee?> GetAsync(int id) => Task.FromResult(Coffees.FirstOrDefault(c => c.Id == id));
}
