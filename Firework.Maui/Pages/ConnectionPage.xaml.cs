using CommunityToolkit.Maui.Views;
using Firework.Maui.Pages.Popup;
using Firework.Maui.ViewModels;
using Firework.Mobile.Abstraction.Network;
using Firework.Mobile.Models.Models.ConnectionsHistory;

namespace Firework.Maui.Pages;

[XamlCompilation(XamlCompilationOptions.Compile)]
public partial class ConnectionPage : ContentPage
{
    private readonly List<Entry> _entries;
    private LoadingPopup? _loadingPopup;

    private LoadingPopup LoadingPopup
    {
        get
        {
            if (_loadingPopup == null)
            {
                _loadingPopup = new();
            }

            return _loadingPopup;
        }
    }

    public ConnectionPageViewModel ViewModel { get; set; }

    public ConnectionPage(
        ConnectionPageViewModel viewModel)
    {
        InitializeComponent();

        NavigationPage.SetHasNavigationBar(this, false);

        ViewModel = viewModel;
        BindingContext = ViewModel;

        _entries =
        [
            FirstOctet,
            SecondOctet,
            ThirdOctet,
            FourthOctet
        ];
    }

    // ViewModel — синглтон, а страница создаётся заново (например, после LoadingPage),
    // поэтому подписываемся только пока страница на экране
    protected override void OnAppearing()
    {
        base.OnAppearing();

        ViewModel.OnConnectionStarted -= OnConnectionStarted;
        ViewModel.OnConnectionFinished -= OnConnectionFinished;
        ViewModel.OnConnectionStarted += OnConnectionStarted;
        ViewModel.OnConnectionFinished += OnConnectionFinished;
    }

    protected override void OnDisappearing()
    {
        ViewModel.OnConnectionStarted -= OnConnectionStarted;
        ViewModel.OnConnectionFinished -= OnConnectionFinished;

        base.OnDisappearing();
    }

    private void OnConnectionFinished(
        object? sender,
        EventArgs e)
    {
        _loadingPopup?.Hide();
        _loadingPopup = null;
    }

    private void OnConnectionStarted(
        object? sender,
        EventArgs e)
    {
        this.ShowPopup(LoadingPopup);
    }

    private void Octets_OnTextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        if (int.TryParse(e.NewTextValue, out var numberInOctet) && numberInOctet > 255)
        {
            HapticFeedback.Default.Perform(HapticFeedbackType.LongPress);
            return;
        }

        if (string.IsNullOrEmpty(e.NewTextValue))
        {
            var entry = _entries.FindIndex(x => x.Id == ((Entry)sender).Id);
            if (entry - 1 >= 0 && entry - 1 < _entries.Count) _entries[entry - 1].Focus();

            return;
        }

        if (e.NewTextValue.Length is 3)
        {
            var entry = _entries.FindIndex(x => x.Id == ((Entry)sender).Id);
            if (entry + 1 >= 0 && entry + 1 < _entries.Count)
                _entries[entry + 1].Focus();
        }
    }

    public void CompletedHandler(
        object? sender,
        EventArgs e)
    {
    }

    public async void SelectHistoryItem(
        object? sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection?.FirstOrDefault() is not HistoryItem selectedHistoryItem)
        {
            return;
        }

        HistoryCollectionView.SelectedItem = null;

        try
        {
            await ViewModel.SelectHistoryItemAsync(selectedHistoryItem);
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
        }
    }


    private void QRConnection_OnClicked(
        object? sender,
        EventArgs e)
    {
    }
}