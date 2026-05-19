using System.Collections.ObjectModel;
using AegisCleaner.Diagnostics;
using AegisCleaner.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class RepairToolsViewModel(RepairToolService repairToolService) : ViewModelBase, IAsyncLoadable
{
    [ObservableProperty]
    private RepairToolDefinition? selectedTool;

    [ObservableProperty]
    private string commandOutput = "Select a repair tool to see command output here.";

    public override string Title => "Repair Tools";
    public override string Subtitle => "SFC, DISM, DNS, Winsock, Explorer, Windows Update repair, temp rebuild, and icon cache rebuild.";

    public ObservableCollection<RepairToolDefinition> Tools { get; } = [];

    public Task LoadAsync()
    {
        if (Tools.Count == 0)
        {
            foreach (var tool in repairToolService.GetRepairTools())
            {
                Tools.Add(tool);
            }

            SelectedTool = Tools.FirstOrDefault();
        }

        return Task.CompletedTask;
    }

    [RelayCommand]
    private async Task RunSelectedAsync()
    {
        if (SelectedTool is null)
        {
            return;
        }

        IsBusy = true;
        Status = $"Running {SelectedTool.Name}...";
        CommandOutput = $"Running: {SelectedTool.Command}{Environment.NewLine}";
        try
        {
            CommandOutput = await repairToolService.RunAsync(SelectedTool);
            Status = $"{SelectedTool.Name} finished";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
