using System.Collections.ObjectModel;
using AegisCleaner.Models;
using AegisCleaner.Monitoring;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class ServicesAnalyzerViewModel(ServicesAnalyzerService servicesAnalyzerService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    public override string Title => "Services Analyzer";
    public override string Subtitle => "Windows services inventory with start mode, state, missing executable detection, and recommendations.";

    public ObservableCollection<ServiceFinding> Services { get; } = [];

    public async Task LoadAsync()
    {
        if (_loaded)
        {
            return;
        }

        await RefreshAsync();
        _loaded = true;
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        IsBusy = true;
        Status = "Reading service inventory through WMI...";
        try
        {
            var services = await servicesAnalyzerService.AnalyzeAsync();
            Services.Clear();
            foreach (var service in services)
            {
                Services.Add(service);
            }

            Status = $"{services.Count} services analyzed";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
