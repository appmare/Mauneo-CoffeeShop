namespace HarborCoffee.Pages;

public partial class HomePage : SitePage
{
    public HomePage() => InitializeComponent();

    void OnMenuClicked(object? sender, EventArgs e) => (Parent as ShopTabs)?.ShowMenu();

    void OnVisitClicked(object? sender, EventArgs e)
    {
        if (Parent is ShopTabs tabs) tabs.CurrentPage = tabs.Children[2];
    }
}
