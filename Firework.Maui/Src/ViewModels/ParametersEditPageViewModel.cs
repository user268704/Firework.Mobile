using System.Collections.ObjectModel;
using System.Text.Json;
using CommunityToolkit.Mvvm.Input;
using Firework.Maui.Pages.InstructionEditor;
using Firework.Maui.Settings;
using Firework.Mobile.Models.Models.Instructions;

namespace Firework.Maui.ViewModels;

public sealed partial class ParametersEditPageViewModel
    : ViewModelWithReturnBase<List<ActionParameterInfo>>
{
    private ObservableCollection<ActionParameterInfo> _parameters;
    private ActionInfo _actionInfo;


    public ObservableCollection<ActionParameterInfo> Parameters
    {
        get => _parameters;
        set
        {
            if (Equals(value, _parameters))
                return;
            _parameters = value;

            OnPropertyChanged();
        }
    }
    public override void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var actionInfo = query.TryGetValue("SelectedAction", out var value) ? value as ActionInfo : null;

        Parameters = new ObservableCollection<ActionParameterInfo>(
            actionInfo?.Parameters ?? new List<ActionParameterInfo>());

        base.ApplyQueryAttributes(query);
    }

    [RelayCommand]
    private async Task Done()
    {
        await GoBackAsync(Parameters.ToList());
    }
}