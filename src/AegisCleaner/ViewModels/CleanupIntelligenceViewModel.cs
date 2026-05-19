using System.Collections.ObjectModel;
using AegisCleaner.Models;
using AegisCleaner.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AegisCleaner.ViewModels;

public sealed partial class CleanupIntelligenceViewModel(CleanupIntelligenceService cleanupIntelligenceService) : ViewModelBase, IAsyncLoadable
{
    private bool _loaded;

    [ObservableProperty]
    private string summary = "Cleanup Intelligence records category snapshots and explains recurring junk patterns.";

    public override string Title => "Cleanup Intelligence";
    public override string Subtitle => "Tracks category growth, repeated junk buildup, recurrence reasons, and recommended cleanup cadence.";

    public ObservableCollection<CleanupGrowthInsight> Insights { get; } = [];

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
        Status = "Analyzing cleanup growth...";
        try
        {
            var insights = await cleanupIntelligenceService.AnalyzeAsync();
            Insights.Clear();
            foreach (var insight in insights)
            {
                Insights.Add(insight);
            }

            var growing = insights.Count(insight => insight.DeltaBytes > 0);
            Summary = $"{insights.Count} cleanup categories tracked. {growing} categories grew since the previous snapshot.";
            Status = "Cleanup intelligence ready";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
