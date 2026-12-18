using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HarborCoffee.Models;
using HarborCoffee.Services;
using MauiWeb.Navigation;

namespace HarborCoffee.ViewModels;

public partial class MenuViewModel(ICoffeeMenu menu) : ObservableObject
{
    public ObservableCollection<Coffee> Coffees { get; } = [];

    public async Task LoadAsync()
    {
        if (Coffees.Count > 0) return;
        foreach (var coffee in await menu.GetAllAsync())
            Coffees.Add(coffee);
    }

    // Pushes the coffee's page inside the Menu tab. On the website the address becomes /menu/{id}/{name}.
    [RelayCommand]
    Task Open(Coffee coffee) => WebNavigation.GoToAsync($"menu/{coffee.Id}");
}
