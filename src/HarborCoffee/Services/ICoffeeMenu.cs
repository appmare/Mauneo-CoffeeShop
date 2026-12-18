using HarborCoffee.Models;

namespace HarborCoffee.Services;

/// <summary>Where the menu comes from. The apps use <see cref="SampleCoffeeMenu"/>; the website
/// registers one that reads a database on the server (HarborCoffee.Web/Data).</summary>
public interface ICoffeeMenu
{
    Task<IReadOnlyList<Coffee>> GetAllAsync();
    Task<Coffee?> GetAsync(int id);
}
