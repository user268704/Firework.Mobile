using Firework.Maui.ViewModels;
using Firework.Mobile.Models.Models.Instructions;

namespace Firework.Maui.Pages.InstructionEditor;

[XamlCompilation(XamlCompilationOptions.Compile)]
public partial class CreateCommandPage : ContentPage
{
    public CommandPageViewModel ViewModel { get; set; }

    public CreateCommandPage(CommandPageViewModel viewModel)
    {
        NavigationPage.SetHasNavigationBar(this, false);

        ViewModel = viewModel;
        BindingContext = ViewModel;

        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await ViewModel.LoadServicesAsync();
    }

    private async void ServicePickChange(object? sender, EventArgs e)
    {
        try
        {
            if (ServicePick.SelectedItem is not ServiceInfo selected)
                return;

            ViewModel.SetActions(selected.ActionInfo);

            ActionPick.SelectedItem = null;
            ActionPick.SelectedIndex = -1;
            HideParametersButton();

            Arrow1.IsVisible = true;
            await Arrow1.FadeTo(1, 500, Easing.CubicInOut);

            ActionPick.IsVisible = true;
            ActionPickFrame.IsVisible = true;
            await ActionPick.FadeTo(1, 500, Easing.CubicInOut);
            await ActionPickFrame.FadeTo(1, 500, Easing.CubicInOut);

            await Progress.ProgressTo(0.33, 250, Easing.CubicInOut);
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
        }
    }

    private async void ActionPickChanged(object? sender, EventArgs e)
    {
        try
        {
            ViewModel.ClearParameters();

            // При смене сервиса список действий очищается и SelectedAction становится null
            if ((ActionPick.SelectedItem as ActionInfo)?.Parameters is not { Count: > 0 })
            {
                HideParametersButton();
                return;
            }

            Arrow2.IsVisible = true;
            await Arrow2.FadeTo(1, 500, Easing.CubicInOut);

            SelectParametersButton.IsVisible = true;
            await SelectParametersButton.FadeTo(1, 500, Easing.CubicInOut);

            await Progress.ProgressTo(0.66, 250, Easing.CubicInOut);
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
        }
    }

    private void HideParametersButton()
    {
        Arrow2.IsVisible = false;
        Arrow2.Opacity = 0;
        SelectParametersButton.IsVisible = false;
        SelectParametersButton.Opacity = 0;
    }
}
