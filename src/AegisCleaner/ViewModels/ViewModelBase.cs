using CommunityToolkit.Mvvm.ComponentModel;

namespace AegisCleaner.ViewModels;

public abstract partial class ViewModelBase : ObservableObject
{
    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string status = "Ready";

    public abstract string Title { get; }
    public virtual string Subtitle => "Safe, transparent, reversible system maintenance.";
}

public interface IAsyncLoadable
{
    Task LoadAsync();
}
