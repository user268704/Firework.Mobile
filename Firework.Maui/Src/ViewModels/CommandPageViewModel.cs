using System.Collections.ObjectModel;
using System.Text.Json;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Firework.Maui.Pages.InstructionEditor;
using Firework.Mobile.Abstraction.Instructions;
using Firework.Mobile.Abstraction.Network;
using Firework.Mobile.Models.Dto;
using Firework.Mobile.Models.Models.Instructions;

namespace Firework.Maui.ViewModels;

public partial class CommandPageViewModel : ObservableObject
{
    private readonly IInstructionService _instructionService;
    private readonly IConnectionService _connectionService;
    private bool _isLoadingServices;

    public ObservableCollection<ServiceInfo> Services { get; }
    public ObservableCollection<ActionInfo> Actions { get; }
    public ObservableCollection<ActionParameterInfo> Parameters { get; }

    public ServiceInfo? SelectedService { get; set; }
    public ActionInfo? SelectedAction { get; set; }

    public CommandPageViewModel(IInstructionService instructionService, IConnectionService connectionService)
    {
        _instructionService = instructionService;
        _connectionService = connectionService;

        Services = new ObservableCollection<ServiceInfo>();
        Actions = new ObservableCollection<ActionInfo>();
        Parameters = new ObservableCollection<ActionParameterInfo>();
    }

    /// <summary>
    /// Загружает список сервисов с хоста, если он ещё не загружен.
    /// </summary>
    public async Task LoadServicesAsync()
    {
        if (Services.Count > 0 || _isLoadingServices)
            return;

        _isLoadingServices = true;

        try
        {
            var instruction = _instructionService.CreateInstruction("app>getservices()");
            var result = (await _connectionService.SendCommandAsync(instruction)).FirstOrDefault();

            if (result == null || IsError(result.Status) || string.IsNullOrEmpty(result.Value))
            {
                await Toast.Make("Не удалось получить список сервисов").Show();
                return;
            }

            var services = JsonSerializer.Deserialize<List<ServiceInfo>>(result.Value) ?? new List<ServiceInfo>();

            Services.Clear();
            services.ForEach(Services.Add);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            await Toast.Make("Не удалось получить список сервисов").Show();
        }
        finally
        {
            _isLoadingServices = false;
        }
    }

    public void SetActions(IEnumerable<ActionInfo>? actions)
    {
        Actions.Clear();
        Parameters.Clear();

        foreach (var action in actions ?? Enumerable.Empty<ActionInfo>())
            Actions.Add(action);
    }

    public void ClearParameters()
    {
        Parameters.Clear();
    }

    [RelayCommand]
    private async Task SelectParameter()
    {
        if (SelectedAction == null)
            return;

        // Передаём копию, чтобы редактирование не меняло описание действия, пришедшее с хоста
        var actionCopy = new ActionInfo
        {
            Name = SelectedAction.Name,
            Parameters = (SelectedAction.Parameters ?? new List<ActionParameterInfo>())
                .Select(p => new ActionParameterInfo(p.Name, p.Value) { Description = p.Description })
                .ToList()
        };

        await ParametersEditPageViewModel.GoToAndReturn(this, response =>
        {
            Parameters.Clear();

            foreach (ActionParameterInfo parameterInfo in response)
                Parameters.Add(parameterInfo);
        }, nameof(ParametersEditPage), new Dictionary<string, object>
        {
            { "SelectedAction", actionCopy }
        });
    }

    private static bool IsError(StatusCode status) => (int)status >= 400;

    [RelayCommand]
    private async Task Done()
    {
        if (SelectedService == null || SelectedAction == null)
        {
            await Toast.Make("Выберите сервис и действие").Show();
            return;
        }

        try
        {
            var instruction = _instructionService.CreateInstruction(SelectedService.Name,
                SelectedAction.Name, Parameters.ToList());

            var result = (await _connectionService.SendCommandAsync(instruction)).FirstOrDefault();

            var message = result == null
                ? "Хост не вернул результат"
                : IsError(result.Status)
                    ? $"Ошибка: {result.Value}"
                    : string.IsNullOrEmpty(result.Value) ? "Выполнено" : result.Value;

            await Toast.Make(message).Show();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            await Toast.Make("Не удалось отправить команду").Show();
        }
    }
}
