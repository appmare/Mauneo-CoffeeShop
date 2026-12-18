namespace HarborCoffee.Pages;

/// <summary>
/// A page whose column stays at most 960 wide and centered: on a desktop browser window the side padding
/// grows, on a phone it stays 24. The same code runs in the apps, where it keeps tablets readable.
/// </summary>
public class SitePage : ContentPage
{
    const double ColumnWidth = 960, Gutter = 24;

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        if (Content is ScrollView { Content: Layout column })
        {
            var side = Math.Max(Gutter, (width - ColumnWidth) / 2);
            if (column.Padding.Left != side)
                column.Padding = new Thickness(side, column.Padding.Top, side, column.Padding.Bottom);
        }
    }
}
