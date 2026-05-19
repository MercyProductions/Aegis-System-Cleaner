using System.Collections.Specialized;
using System.Windows.Controls;
using AegisCleaner.ViewModels;

namespace AegisCleaner.Views;

public partial class StorageIntelligenceView : UserControl
{
    public StorageIntelligenceView()
    {
        InitializeComponent();
        Loaded += (_, _) => RenderPlot();
        DataContextChanged += (_, _) =>
        {
            if (DataContext is StorageIntelligenceViewModel viewModel)
            {
                viewModel.DriveSlices.CollectionChanged += DriveSlicesChanged;
            }

            RenderPlot();
        };
    }

    private void DriveSlicesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RenderPlot();
    }

    private void RenderPlot()
    {
        if (DataContext is not StorageIntelligenceViewModel viewModel || viewModel.DriveSlices.Count == 0)
        {
            return;
        }

        var xs = Enumerable.Range(1, viewModel.DriveSlices.Count).Select(i => (double)i).ToArray();
        var ys = viewModel.DriveSlices.Select(slice => Math.Round(slice.Bytes / 1024d / 1024d / 1024d, 2)).ToArray();
        DiskPlot.Plot.Clear();
        DiskPlot.Plot.Add.Scatter(xs, ys);
        DiskPlot.Plot.Title("Ready Drives Used Space (GB)");
        DiskPlot.Plot.HideGrid();
        DiskPlot.Plot.Axes.AutoScale();
        DiskPlot.Refresh();
    }
}
