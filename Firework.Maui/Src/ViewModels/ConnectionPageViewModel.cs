using System.Collections.ObjectModel;
using System.Net;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Firework.Maui.Settings;
using Firework.Mobile.Abstraction.Network;
using Firework.Mobile.Abstraction.Services;
using Firework.Mobile.Models.Models;
using Firework.Mobile.Models.Models.ConnectionsHistory;

namespace Firework.Maui.ViewModels;

public partial class ConnectionPageViewModel : ObservableObject
{
    private readonly IConnectionService _connectionService;
    private bool _isConnecting;

    public IP Ip { get; set; }
    public ObservableCollection<HistoryItem> HistoryItems { get; }

    public event EventHandler? OnConnectionStarted;
    public event EventHandler? OnConnectionFinished;

    public ConnectionPageViewModel(IConnectionHistoryService historyService, IConnectionService connectionService)
    {
        _connectionService = connectionService;

        Ip = new IP();
        HistoryItems = historyService.HistoryItems;
    }

    [RelayCommand]
    private void RemoveHistoryItem(Guid id)
    {
        var item = HistoryItems.FirstOrDefault(h => h.Id == id);

        if (item != null)
            HistoryItems.Remove(item);
    }

    public async Task SelectHistoryItemAsync(HistoryItem item)
    {
        if (IPEndPoint.TryParse(item.EndPoint, out var point))
        {
            await ConnectAsync(point);
            return;
        }

        ShowSnackbar("Не удалось подключиться к выбранному хосту, " +
                     "попробуйте выбрать другой или ввести вручную");
    }

    [RelayCommand]
    private async Task Done()
    {
        int port = Preferences.Get(PreferencesDefault.DEFAULT_PORT, 0);

        if (IPEndPoint.TryParse(Ip.ToString(), out var point))
        {
            point.Port = port;

            await ConnectAsync(point);
            return;
        }

        ShowSnackbar("Введите корректный IPv4 адрес");
    }

    private async Task ConnectAsync(IPEndPoint endPoint)
    {
        // Защита от повторного нажатия (кнопка «Готово» и выбор из истории)
        if (_isConnecting)
            return;

        _isConnecting = true;
        OnConnectionStarted?.Invoke(this, EventArgs.Empty);

        var host = endPoint.ToString();
        bool connected;

        try
        {
            connected = await _connectionService.TryStartConnectionAsync(host);
        }
        finally
        {
            _isConnecting = false;
            OnConnectionFinished?.Invoke(this, EventArgs.Empty);
        }

        if (!connected)
        {
            ShowSnackbar("Не удалось подключиться, введите или выберите другой хост");
            return;
        }

        // Хост сохраняем только после успешного подключения
        Preferences.Set(PreferencesDefault.HOST, host);
        Application.Current!.MainPage = new AppShell();
    }

    private static void ShowSnackbar(string message)
    {
        var resources = Application.Current!.Resources;
        bool isLight = Application.Current.UserAppTheme == AppTheme.Light;

        Snackbar.Make(message,
            visualOptions: new SnackbarOptions
            {
                BackgroundColor = (Color)resources[isLight ? "LightSecondColor" : "DarkSecondColor"],
                TextColor = (Color)resources[isLight ? "LightMainTextColor" : "DarkMainTextColor"]
            }).Show();
    }
}
