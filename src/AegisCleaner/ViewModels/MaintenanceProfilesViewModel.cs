using System.Collections.ObjectModel;
using AegisCleaner.Models;
using AegisCleaner.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AegisCleaner.ViewModels;

public sealed partial class MaintenanceProfilesViewModel : ViewModelBase
{
    [ObservableProperty]
    private MaintenanceProfile? selectedProfile;

    public MaintenanceProfilesViewModel(MaintenanceProfileService maintenanceProfileService)
    {
        foreach (var profile in maintenanceProfileService.GetProfiles())
        {
            Profiles.Add(profile);
        }

        SelectedProfile = Profiles.FirstOrDefault();
    }

    public override string Title => "Maintenance Profiles";
    public override string Subtitle => "Safe, deep, gaming, developer, storage recovery, and privacy cleanup policies with clear action groups.";

    public ObservableCollection<MaintenanceProfile> Profiles { get; } = [];
}
