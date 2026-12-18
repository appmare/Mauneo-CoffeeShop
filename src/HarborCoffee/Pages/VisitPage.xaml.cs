using HarborCoffee.ViewModels;

namespace HarborCoffee.Pages;

public partial class VisitPage : SitePage
{
    public VisitPage(VisitViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
