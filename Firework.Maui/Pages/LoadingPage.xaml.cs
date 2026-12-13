using CommunityToolkit.Mvvm.Messaging;
using Firework.Maui.Messages;
using Firework.Maui.ViewModels;

namespace Firework.Maui.Pages;

[XamlCompilation(XamlCompilationOptions.Compile)]
public partial class LoadingPage : ContentPage
{
    private readonly LoadingPageViewModel _viewModel;
    private bool _started;

    public LoadingPage(LoadingPageViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        WeakReferenceMessenger.Default.Unregister<ShowDisplayAlertMessage>(this);
        WeakReferenceMessenger.Default.Register<ShowDisplayAlertMessage>(this, (_, m) =>
        {
            m.Reply(MainThread.InvokeOnMainThreadAsync(() =>
                DisplayAlert(m.Title, m.Message, m.Ok, m.Cancel)));
        });

        if (_started)
            return;

        _started = true;
        Task.Run(_viewModel.StartConnectionAsync);
    }

    protected override void OnDisappearing()
    {
        WeakReferenceMessenger.Default.Unregister<ShowDisplayAlertMessage>(this);
        base.OnDisappearing();
    }
}
