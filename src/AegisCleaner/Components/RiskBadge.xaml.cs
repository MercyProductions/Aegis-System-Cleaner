using System.Windows;
using System.Windows.Controls;
using AegisCleaner.Models;

namespace AegisCleaner.Components;

public partial class RiskBadge : UserControl
{
    public static readonly DependencyProperty RiskProperty = DependencyProperty.Register(
        nameof(Risk),
        typeof(RiskLevel),
        typeof(RiskBadge),
        new PropertyMetadata(RiskLevel.Low));

    public RiskBadge()
    {
        InitializeComponent();
    }

    public RiskLevel Risk
    {
        get => (RiskLevel)GetValue(RiskProperty);
        set => SetValue(RiskProperty, value);
    }
}
