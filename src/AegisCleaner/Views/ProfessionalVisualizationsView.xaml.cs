using System.Collections.Specialized;
using System.Windows.Controls;
using AegisCleaner.ViewModels;

namespace AegisCleaner.Views;

public partial class ProfessionalVisualizationsView : UserControl
{
    public ProfessionalVisualizationsView()
    {
        InitializeComponent();
        Loaded += (_, _) => RenderPlots();
        DataContextChanged += (_, _) =>
        {
            if (DataContext is ProfessionalVisualizationsViewModel viewModel)
            {
                viewModel.AppImpactMetrics.CollectionChanged += MetricsChanged;
                viewModel.StartupDependencyMetrics.CollectionChanged += MetricsChanged;
            }

            RenderPlots();
        };
    }

    private void MetricsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RenderPlots();
    }

    private void RenderPlots()
    {
        if (DataContext is not ProfessionalVisualizationsViewModel viewModel)
        {
            return;
        }

        RenderMetricPlot(AppImpactPlot, viewModel.AppImpactMetrics.Select(metric => metric.Value).ToArray(), "App Impact");
        RenderMetricPlot(StartupPlot, viewModel.StartupDependencyMetrics.Select(metric => metric.Value).ToArray(), "Startup Sources");
    }

    private static void RenderMetricPlot(ScottPlot.WPF.WpfPlot plot, double[] values, string title)
    {
        plot.Plot.Clear();
        if (values.Length > 0)
        {
            var xs = Enumerable.Range(1, values.Length).Select(i => (double)i).ToArray();
            plot.Plot.Add.Scatter(xs, values);
        }

        plot.Plot.Title(title);
        plot.Plot.HideGrid();
        plot.Plot.Axes.AutoScale();
        plot.Refresh();
    }
}
