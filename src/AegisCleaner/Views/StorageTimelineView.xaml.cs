using System.Collections.Specialized;
using System.Windows.Controls;
using AegisCleaner.ViewModels;

namespace AegisCleaner.Views;

public partial class StorageTimelineView : UserControl
{
    public StorageTimelineView()
    {
        InitializeComponent();
        Loaded += (_, _) => RenderPlot();
        DataContextChanged += (_, _) =>
        {
            if (DataContext is StorageTimelineViewModel viewModel)
            {
                viewModel.Points.CollectionChanged += PointsChanged;
            }

            RenderPlot();
        };
    }

    private void PointsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RenderPlot();
    }

    private void RenderPlot()
    {
        if (DataContext is not StorageTimelineViewModel viewModel || viewModel.Points.Count == 0)
        {
            return;
        }

        var xs = Enumerable.Range(1, viewModel.Points.Count).Select(i => (double)i).ToArray();
        var disk = viewModel.Points.Select(point => Math.Round(point.DiskUsedBytes / 1024d / 1024d / 1024d, 2)).ToArray();
        var cache = viewModel.Points.Select(point => Math.Round(point.CacheBytes / 1024d / 1024d / 1024d, 2)).ToArray();
        TimelinePlot.Plot.Clear();
        TimelinePlot.Plot.Add.Scatter(xs, disk);
        TimelinePlot.Plot.Add.Scatter(xs, cache);
        TimelinePlot.Plot.Title("Disk Used and Cache Growth (GB)");
        TimelinePlot.Plot.HideGrid();
        TimelinePlot.Plot.Axes.AutoScale();
        TimelinePlot.Refresh();
    }
}
