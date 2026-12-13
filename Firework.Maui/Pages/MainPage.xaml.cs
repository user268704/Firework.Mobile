using System.Text.Json;
using CommunityToolkit.Maui.Alerts;
using Firework.Maui.JsonConverters;
using Firework.Maui.Settings;
using Firework.Mobile.Abstraction.Instructions;
using Firework.Mobile.Abstraction.Network;
using Firework.Mobile.Models.Dto;
using Firework.Mobile.Models.Models.Instructions;
using Firework.Mobile.Models.Models.Results;

namespace Firework.Maui.Pages;

public partial class MainPage : ContentPage
{
    private static readonly JsonSerializerOptions LoadJsonOptions = new()
    {
        Converters = { new JsonDoubleConverter() }
    };

    private readonly IConnectionService _connectionService;
    private readonly IInstructionService _instructionService;
    private bool _isInfoSet;
    private Timer? _timer;

    public MainPage(IConnectionService connectionService, IInstructionService instructionService)
    {
        _connectionService = connectionService;
        _instructionService = instructionService;

        InitializeComponent();
        NavigationPage.SetHasNavigationBar(this, false);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        SetHistory();

        try
        {
            var instruction = _instructionService.CreateInstruction("os", "username");
            var userName = (await _connectionService.SendCommandAsync(instruction)).FirstOrDefault();

            if (userName == null || userName.Status == StatusCode.Error)
            {
                UserNameLabel.Text = "Ошибка";
                await Toast.Make($"{userName?.Status} {userName?.Value}").Show();
                return;
            }

            UserNameLabel.Text = UserNameClipping(userName.Value);

            _timer?.Dispose();
            _timer = new Timer(_ => _ = InfoUpdateCallback(), null, TimeSpan.Zero, TimeSpan.FromSeconds(5));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);

            UserNameLabel.Text = "Нет соединения";
            await Toast.Make("Не удалось получить данные с хоста").Show();
        }
    }

    protected override void OnDisappearing()
    {
        _timer?.Dispose();
        _timer = null;

        base.OnDisappearing();
    }

    private async Task InfoUpdateCallback()
    {
        try
        {
            var instruction = _instructionService.CreateInstruction("os", "getinfo");

            var result = await _connectionService.SendCommandAsync(instruction);
            var value = result.FirstOrDefault()?.Value;

            if (!string.IsNullOrEmpty(value))
                Update(value);
        }
        catch (Exception e)
        {
            // Ошибка одного опроса не должна ронять приложение — попробуем на следующем тике
            Console.WriteLine(e);
        }
    }

    private void HotButtonHandler(object sender, EventArgs e)
    {
    }

    private void FastCommandHandler(object sender, EventArgs eventArgs)
    {
    }

    private void SetHistory()
    {
        HistoryUsingInstructions.Children.Clear();

        if (!Preferences.ContainsKey(PreferencesDefault.SAVED_INSTRUCTIONS))
            return;

        List<InstructionInfo>? instructions;

        try
        {
            instructions = JsonSerializer.Deserialize<List<InstructionInfo>>(
                Preferences.Get(PreferencesDefault.SAVED_INSTRUCTIONS, string.Empty));
        }
        catch (JsonException)
        {
            instructions = null;
        }

        if (instructions == null)
        {
            HistoryUsingInstructions.Children.Add(new Label
            {
                Text = "Список истории пуст"
            });

            return;
        }

        foreach (var instruction in instructions.Take(5))
        {
            var newElem = new Button
            {
                Text = instruction.Title
            };
            newElem.Clicked += FastCommandHandler;
            HistoryUsingInstructions.Children.Add(newElem);
        }
    }

    private void Update(string message)
    {
        var info = JsonSerializer.Deserialize<GetLoadResult>(message, LoadJsonOptions);

        if (info == null)
            return;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            try
            {
                await UpdateProgressBars(info.Cpu, info.Gpu, info.Ram);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        });

        if (!_isInfoSet)
        {
            AnimatedSetVisibleContainers();
            _isInfoSet = true;
        }
    }

    private static string UserNameClipping(string name)
    {
        if (name.Length > 20)
            return name.Substring(0, 18) + "...";

        return name;
    }

    private async Task UpdateProgressBars(double cpu, double gpu, double ram)
    {
        await CpuProgress.ProgressTo(cpu / 100, 1000, Easing.CubicInOut);
        PercentageCpu.Text = Math.Round(cpu, 0) + "%";

        await GpuProgress.ProgressTo(gpu / 100, 1000, Easing.CubicInOut);
        PercentageGpu.Text = Math.Round(gpu, 0) + "%";

        await RamProgress.ProgressTo(ram / 100, 1000, Easing.CubicInOut);
        PercentageRam.Text = Math.Round(ram, 0) + "%";
    }

    private void AnimatedSetVisibleContainers()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            MainContainer.IsVisible = true;
            MainContainer.FadeTo(1, 500, Easing.Linear);
        });
    }
}
