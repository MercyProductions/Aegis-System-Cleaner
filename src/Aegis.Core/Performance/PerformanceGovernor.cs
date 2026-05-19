namespace Aegis.Core.Performance;

public sealed class PerformanceGovernor
{
    private DateTimeOffset _lastHeavyRun = DateTimeOffset.MinValue;

    public TimeSpan MinimumHeavyAnalysisInterval { get; init; } = TimeSpan.FromMinutes(10);
    public bool GamingOrWorkloadSuspensionEnabled { get; set; } = true;

    public bool CanRunHeavyAnalysis(DateTimeOffset now, bool gamingOrPresentationActive, out string reason)
    {
        if (GamingOrWorkloadSuspensionEnabled && gamingOrPresentationActive)
        {
            reason = "Heavy analysis suspended during gaming/presentation workloads.";
            return false;
        }

        var elapsed = now - _lastHeavyRun;
        if (elapsed < MinimumHeavyAnalysisInterval)
        {
            reason = $"Heavy analysis throttled for {(MinimumHeavyAnalysisInterval - elapsed).TotalMinutes:0} more minutes.";
            return false;
        }

        _lastHeavyRun = now;
        reason = "Heavy analysis allowed.";
        return true;
    }
}
