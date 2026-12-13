using System.Net.NetworkInformation;
using CommunityToolkit.Mvvm.Messaging;
using Firework.Maui.Messages;
using Firework.Maui.Pages;
using Firework.Maui.Settings;
using Firework.Mobile.Abstraction.Network;

namespace Firework.Maui.ViewModels;

public class LoadingPageViewModel
{
    private readonly IConnectionService _connectionService;
    private readonly IServiceProvider _serviceProvider;

    public LoadingPageViewModel(IConnectionService connectionService, IServiceProvider serviceProvider)
    {
        _connectionService = connectionService;
        _serviceProvider = serviceProvider;
    }

    public async Task StartConnectionAsync()
    {
        try
        {
            await ConnectLoopAsync();
        }
        catch (Exception e)
        {
            // Что бы ни случилось — не оставляем пользователя на бесконечной загрузке
            Console.WriteLine(e);
            ToConnectionPage();
        }
    }

    private async Task ConnectLoopAsync()
    {
        while (true)
        {
            if (!NetworkInterface.GetIsNetworkAvailable())
            {
                bool retry = await AskUserAsync("Отсутствует подключение к сети", "Отмена");

                if (retry)
                    continue;

                ToConnectionPage();
                return;
            }

            var host = Preferences.Get(PreferencesDefault.HOST, string.Empty);

            if (await _connectionService.TryStartConnectionAsync(host))
            {
                ToMainPage();
                return;
            }

            if (!await AskUserAsync("Не удалось подключиться к хосту", "Сменить хост"))
            {
                ToConnectionPage();
                return;
            }
        }
    }

    /// <returns>true — пользователь выбрал «Повторить»</returns>
    private static async Task<bool> AskUserAsync(string message, string cancel)
    {
        var request = new ShowDisplayAlertMessage
        {
            Title = "Ошибка",
            Message = message,
            Ok = "Повторить",
            Cancel = cancel
        };

        // Send возвращает сам запрос (он awaitable); ответ ждём ниже, после проверки, что подписчик был
        _ = WeakReferenceMessenger.Default.Send(request);

        // Страница не подписана (например, уже закрыта) — считаем, что повторять не нужно
        if (!request.HasReceivedResponse)
            return false;

        return await request.Response;
    }

    private static void ToMainPage()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Application.Current!.MainPage = new AppShell();
        });
    }

    private void ToConnectionPage()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Application.Current!.MainPage = _serviceProvider.GetRequiredService<ConnectionPage>();
        });
    }
}
