using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Firework.Maui.Pages;
using Firework.Mobile.Models.Models.UI;

namespace Firework.Maui.ViewModels;

public partial class MenuPopupViewModel : ObservableObject
{
    public ObservableCollection<MenuPopupItem> MenuItems { get; }

    /// <summary>
    /// Пункт выбран: попап должен закрыться, после чего выполняется переход по <see cref="MenuPopupItem.Value"/>.
    /// </summary>
    public event Func<Task>? CloseRequested;

    public MenuPopupViewModel()
    {
        MenuItems = new ObservableCollection<MenuPopupItem>
        {
            new() { Title = "Симулятор", Value = nameof(SimulatorPage) },
            new() { Title = "Готовые макросы", Value = nameof(ReadyMacros) }
        };
    }

    [RelayCommand]
    private async Task OnItemSelected(MenuPopupItem? item)
    {
        if (item == null || string.IsNullOrEmpty(item.Value))
            return;

        if (CloseRequested != null)
            await CloseRequested.Invoke();

        await Shell.Current.GoToAsync(item.Value);
    }
}
