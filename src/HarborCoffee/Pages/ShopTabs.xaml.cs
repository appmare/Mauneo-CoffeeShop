namespace HarborCoffee.Pages;

public partial class ShopTabs : TabbedPage
{
    public ShopTabs(HomePage home, MenuPage menu, VisitPage visit)
    {
        InitializeComponent();
        Children.Add(home);
        // The Menu tab is a navigation stack, so a coffee's page opens inside it with Back to the menu.
        Children.Add(new NavigationPage(menu)
        {
            Title = menu.Title,
            BarBackgroundColor = (Color)Application.Current!.Resources["Cream"],
            BarTextColor = (Color)Application.Current.Resources["Espresso"],
        });
        Children.Add(visit);
    }

    public void ShowMenu() => CurrentPage = Children[1];
}
