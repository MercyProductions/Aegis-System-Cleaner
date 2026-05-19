using System.Windows;
using System.Windows.Controls;

namespace AegisCleaner.Components;

public partial class HealthScoreRing : UserControl
{
    public static readonly DependencyProperty ScoreProperty = DependencyProperty.Register(
        nameof(Score),
        typeof(int),
        typeof(HealthScoreRing),
        new PropertyMetadata(0));

    public HealthScoreRing()
    {
        InitializeComponent();
    }

    public int Score
    {
        get => (int)GetValue(ScoreProperty);
        set => SetValue(ScoreProperty, value);
    }
}
