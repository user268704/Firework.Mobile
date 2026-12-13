using Firework.Maui.Pages;
using Firework.Maui.Pages.InstructionEditor;

namespace Firework.Maui;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(SimulatorPage), typeof(SimulatorPage));
        Routing.RegisterRoute(nameof(ReadyMacros), typeof(ReadyMacros));
        Routing.RegisterRoute(nameof(ParametersEditPage), typeof(ParametersEditPage));
    }
}
