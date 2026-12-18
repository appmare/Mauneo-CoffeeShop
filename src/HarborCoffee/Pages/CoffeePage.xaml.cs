using HarborCoffee.ViewModels;

namespace HarborCoffee.Pages;

public partial class CoffeePage : SitePage
{
    public CoffeePage(CoffeeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
