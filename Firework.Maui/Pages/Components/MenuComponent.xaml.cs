using CommunityToolkit.Maui.Views;
using Firework.Maui.Extensions;
using Firework.Maui.Pages.Popup;

namespace Firework.Maui.Pages.Components;

public partial class MenuComponent : ContentView
{
    public MenuComponent()
    {
        InitializeComponent();
    }

    private void OpenPopupMenu(object sender, EventArgs e)
    {
        var parent = this.GetParentPage();
        var services = Handler?.MauiContext?.Services;

        if (parent == null || services == null)
            return;

        // Попап Transient: после закрытия его нельзя показать повторно, поэтому каждый раз новый
        parent.ShowPopup(services.GetRequiredService<MenuPopup>());
    }
}
