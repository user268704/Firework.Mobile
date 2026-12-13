using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Firework.Maui.Pages.Popup;

public partial class LoadingPopup : CommunityToolkit.Maui.Views.Popup
{
    public LoadingPopup()
    {
        InitializeComponent();

        LoadIndicator.IsRunning = true;
    }

    public void Hide()
    {
        LoadIndicator.IsRunning = false;
        CloseAsync();
    }
}