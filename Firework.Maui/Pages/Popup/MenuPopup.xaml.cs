using Firework.Maui.ViewModels;

namespace Firework.Maui.Pages.Popup;

public partial class MenuPopup : CommunityToolkit.Maui.Views.Popup
{
    private readonly MenuPopupViewModel _viewModel;

    public MenuPopup(MenuPopupViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;

        _viewModel.CloseRequested += OnCloseRequested;
        Closed += (_, _) => _viewModel.CloseRequested -= OnCloseRequested;
    }

    private Task OnCloseRequested()
    {
        return CloseAsync();
    }
}
