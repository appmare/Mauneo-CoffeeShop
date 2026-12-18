using HarborCoffee.Models;
using HarborCoffee.ViewModels;

namespace HarborCoffee.Pages;

public partial class MenuPage : SitePage
{
    readonly MenuViewModel _viewModel;

    public MenuPage(MenuViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }

    void OnCoffeeTapped(object? sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is Coffee coffee)
            _viewModel.OpenCommand.Execute(coffee);
    }
}
