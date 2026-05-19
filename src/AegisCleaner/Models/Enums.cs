namespace AegisCleaner.Models;

public enum RiskLevel
{
    Low,
    Medium,
    High,
    Critical
}

public enum ModuleStatus
{
    Ready,
    PreviewOnly,
    RequiresElevation,
    Running,
    Completed
}

public enum CleanupSafety
{
    SafeDefault,
    ReviewRecommended,
    ManualOnly
}
