using CommunityToolkit.Mvvm.ComponentModel;

namespace AegisCleaner.Models;

public sealed partial class NavigationItem : ObservableObject
{
    public required string Title { get; init; }
    public required string Glyph { get; init; }
    public required object ViewModel { get; init; }
    public string Group { get; init; } = "Core";
}
