using System.Collections.ObjectModel;
using System.Text.Json;
using Firework.Maui.Settings;
using Firework.Mobile.Models.Models.Instructions;

namespace Firework.Maui.Pages;

[XamlCompilation(XamlCompilationOptions.Compile)]
public partial class ReadyMacros : ContentPage
{
    public ReadyMacros()
    {
        InitializeComponent();
        NavigationPage.SetHasNavigationBar(this, false);

        Instructions = new ObservableCollection<InstructionInfo>();
        foreach (var macro in GetMacros()) Instructions.Add(macro);

        if (!Instructions.Any())
        {
            ListInstructions.IsVisible = false;
            ErrorLabel.Text = "Пусто";
        }
    }

    private ObservableCollection<InstructionInfo> Instructions { get; }

    private static List<InstructionInfo> GetMacros()
    {
        var instrs = Preferences.Get(PreferencesDefault.SAVED_INSTRUCTIONS, string.Empty);

        if (string.IsNullOrEmpty(instrs))
            return new List<InstructionInfo>();

        try
        {
            return JsonSerializer.Deserialize<List<InstructionInfo>>(instrs) ?? new List<InstructionInfo>();
        }
        catch (JsonException)
        {
            return new List<InstructionInfo>();
        }
    }

    private void OnItemSelected(object sender, SelectionChangedEventArgs e)
    {
        var selectedValue = e.CurrentSelection;
    }
}