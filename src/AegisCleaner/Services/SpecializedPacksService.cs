using Aegis.Packs;
using AegisCleaner.Models;

namespace AegisCleaner.Services;

public sealed class CorePhilosophyService
{
    public IReadOnlyList<CorePhilosophyGuardrail> GetGuardrails()
    {
        return
        [
            Guardrail("Safe by default", "Aggressive deletion and registry snake oil", "Cleanup rules start in dry-run and require preview, evidence, and rollback metadata.", "Every executable action exposes exact paths, risk, explanation, and undo availability."),
            Guardrail("Transparent recommendations", "Fake AI spam and scare-count issue inflation", "Recommendations must cite evidence and avoid inflated issue totals.", "Show evidence is mandatory for cleanup, bloat, uninstall, and storage recommendations."),
            Guardrail("Low overhead core", "Always-running background junk", "Core services are on-demand; watchers are schedule/profile driven and throttled.", "Performance governor blocks heavy work during gaming, presentation, or active workloads."),
            Guardrail("Modular growth", "Endless core feature stacking", "New domain value ships as optional packs with manifests and isolated rule scopes.", "Aegis.Packs owns pack contracts, marketplace entries, and installable templates."),
            Guardrail("Rollback-first operations", "Irreversible mutation", "Risky changes require manifests, registry backup plans, and action history.", "Undo availability is displayed before execution and revalidated before restore."),
            Guardrail("Professional posture", "Optimize-everything nonsense", "Aegis recommends specific, explainable maintenance actions only.", "No blanket boost claims; impact estimates are simulations with confidence labels.")
        ];
    }

    private static CorePhilosophyGuardrail Guardrail(string principle, string protectsAgainst, string enforcement, string verification)
    {
        return new CorePhilosophyGuardrail
        {
            Principle = principle,
            ProtectsAgainst = protectsAgainst,
            Enforcement = enforcement,
            Verification = verification
        };
    }
}

public sealed class MaintenancePacksService
{
    public IReadOnlyList<MaintenancePackDescriptor> GetPacks()
    {
        return
        [
            Pack(
                "developer-cleanup",
                "Developer Cleanup Pack",
                "Developer",
                "Cleans and explains build caches, package manager caches, local dependency clutter, and compile artifacts.",
                installed: true,
                [
                    Rule("Visual Studio component cache", "%LOCALAPPDATA%\\Microsoft\\VisualStudio", "Known VS cache folders, age, and active process check"),
                    Rule("NuGet HTTP/global cache", "%USERPROFILE%\\.nuget", "NuGet cache metadata and package restore safety"),
                    Rule("npm/yarn/pnpm cache", "%APPDATA%\\npm-cache and package-manager cache roots", "Package manager cache command support and lockfile presence"),
                    Rule("Python pip cache", "%LOCALAPPDATA%\\pip\\Cache", "Pip cache layout and package wheel metadata"),
                    Rule("Build folders", "bin, obj, node_modules/.cache, .vs", "Project-root evidence and ignored user documents")
                ],
                ["Detect active IDE/build processes", "Identify oversized package caches", "Find repeated build artifact growth"],
                ["Developer cache growth", "Build output heatmap", "Package cache footprint"],
                ["Clean inactive build caches weekly", "Prefer package-manager purge commands where available"],
                ["Weekly developer safe cleanup", "Before build cleanup preview", "Low-storage developer recovery"]),
            Pack(
                "gaming-cleanup",
                "Gaming Cleanup Pack",
                "Gaming",
                "Targets shader caches, launcher caches, crash logs, replay temp files, and stale mod backups without touching saves.",
                installed: true,
                [
                    Rule("DirectX/NVIDIA/AMD shader caches", "%LOCALAPPDATA% shader cache roots", "Vendor cache folder ownership and game-not-running checks"),
                    Rule("Steam/Epic launcher caches", "Launcher web/cache folders", "Launcher-specific cache markers"),
                    Rule("Crash logs and replay temp", "Game log and replay temp folders", "File age, extension, and configured profile scope"),
                    Rule("Old mod backups", "Mod manager backup folders", "Manual review required; never auto-delete"),
                    Rule("Overlay conflict hints", "Known overlay startup entries", "Startup entry publisher and process relationship")
                ],
                ["Detect game/launcher running state", "Check save-folder exclusion coverage", "Find overlay conflicts"],
                ["Game cache analysis", "Shader cache growth", "Launcher bloat trend"],
                ["Clean shader caches only when games are closed", "Review old mod backups manually"],
                ["Gaming cleanup before launch", "Streaming-safe cleanup", "Low-end PC gaming profile"]),
            Pack(
                "browser-intelligence",
                "Browser Intelligence Pack",
                "Browser",
                "Adds browser cache growth tracking, privacy cleanup templates, and evidence-based browser storage recommendations.",
                installed: true,
                [
                    Rule("Chrome and Edge cache", "Chromium cache roots", "Profile discovery, session/password exclusion, browser-closed check"),
                    Rule("Firefox cache", "Firefox profile cache folders", "profiles.ini discovery and session exclusion"),
                    Rule("Brave cache", "Brave profile cache folders", "Chromium profile markers and browser-closed check"),
                    Rule("History and cookies", "Browser SQLite stores", "Choice-only cleanup; never selected by default"),
                    Rule("Temporary web files", "Browser temp and code cache roots", "Cache-only marker folders")
                ],
                ["Browser process detection", "Cookie/session protection review", "Browser storage growth"],
                ["Browser storage timeline", "Profile-level cache growth", "Privacy cleanup preview"],
                ["Cache-only defaults", "Ask before cookies/history", "Never remove saved passwords"],
                ["Browser cleanup schedule", "Privacy cleanup reminder", "Cache growth threshold workflow"]),
            Pack(
                "creative-cleanup",
                "Adobe/Creative Cleanup Pack",
                "Creative",
                "Finds creative suite media caches, previews, scratch clutter, and stale exports with conservative review.",
                installed: false,
                [
                    Rule("Adobe media cache", "Common Adobe media cache roots", "Adobe cache folder markers and active process check"),
                    Rule("Preview/render temp", "Preview and render temp folders", "File age, extension, and project relationship warning"),
                    Rule("Scratch disk clutter", "Configured scratch locations", "Manual confirmation and free-space context"),
                    Rule("Old export drafts", "User-selected export folders", "Manual-only; never scans documents by default"),
                    Rule("Plugin leftovers", "Creative app plugin/cache folders", "Publisher and app relationship evidence")
                ],
                ["Detect active creative tools", "Identify scratch disk pressure", "Find abandoned preview caches"],
                ["Creative cache heatmap", "Scratch usage trend", "Render cache footprint"],
                ["Preview-only by default", "Archive old exports before cleanup"],
                ["Creative safe cleanup", "Scratch disk recovery", "Post-project cleanup review"]),
            Pack(
                "docker-cleanup",
                "Docker Cleanup Pack",
                "Containers",
                "Understands Docker artifacts, build cache, dangling images, stopped containers, and review-only volumes.",
                installed: false,
                [
                    Rule("Dangling images", "Docker image metadata", "Docker CLI inventory and image reference state"),
                    Rule("Stopped containers", "Docker container metadata", "Container status and age"),
                    Rule("Build cache", "Docker build cache", "Docker builder cache inventory"),
                    Rule("Unused networks", "Docker networks", "No active container references"),
                    Rule("Volumes", "Docker volumes", "Manual-only; data loss risk flagged")
                ],
                ["Docker daemon availability", "Volume ownership review", "Build cache trend"],
                ["Docker storage analyzer", "Image/layer footprint", "Volume risk map"],
                ["Clean build cache after preview", "Never auto-remove volumes"],
                ["Developer Docker maintenance", "Low-storage container recovery", "Post-project Docker cleanup"]),
            Pack(
                "virtual-machine-cleanup",
                "Virtual Machine Cleanup Pack",
                "Virtualization",
                "Maps VM disks, stale snapshots, ISO inventory, VM logs, and differencing disk risk.",
                installed: false,
                [
                    Rule("Orphaned snapshots", "Hyper-V, VMware, VirtualBox snapshot folders", "VM inventory relationship and age"),
                    Rule("Old ISO inventory", "User-selected VM media libraries", "Manual-only archive recommendation"),
                    Rule("VM logs", "Known VM log folders", "Log extension and age"),
                    Rule("Differencing disks", "AVHDX/VMDK relationship", "Never delete; diagnostics only"),
                    Rule("Abandoned VM folders", "Virtual machine libraries", "Manual review and config-file evidence")
                ],
                ["Detect running VMs", "Snapshot chain validation", "Disk relationship checks"],
                ["VM storage map", "Snapshot growth timeline", "ISO library inventory"],
                ["Archive old ISOs", "Review snapshots through hypervisor tools"],
                ["Offline VM audit", "Technician VM storage report", "Snapshot review reminder"]),
            Pack(
                "streaming-cleanup",
                "OBS/Streaming Cleanup Pack",
                "Streaming",
                "Keeps streaming rigs tidy by reviewing OBS logs, replay buffers, plugin leftovers, and recording temp paths.",
                installed: false,
                [
                    Rule("OBS logs", "%APPDATA%\\obs-studio\\logs", "OBS log folder marker and file age"),
                    Rule("Replay buffer temp", "Configured OBS temp paths", "Config relationship and active OBS process check"),
                    Rule("Crash dumps", "OBS and encoder crash dump folders", "Extension and crash folder markers"),
                    Rule("Plugin leftovers", "OBS plugin folders", "Manual review with plugin manifest evidence"),
                    Rule("Recording temp files", "User-configured recording temp paths", "Manual-only path scope")
                ],
                ["Detect active stream/recording state", "Review OBS output paths", "Find plugin leftovers"],
                ["Streaming cache footprint", "Replay buffer trend", "Recording temp inventory"],
                ["Clean logs after streams", "Never clean recording paths automatically"],
                ["Streaming cleanup after session", "OBS technician report", "Pre-stream low-space check"])
        ];
    }

    public IReadOnlyList<MaintenancePackSummary> GetPackSummaries()
    {
        return GetPacks().Select(pack => new MaintenancePackSummary
        {
            Id = pack.Id,
            Name = pack.Name,
            Category = pack.Category,
            Summary = pack.Summary,
            Installed = pack.Installed,
            CleanupRules = pack.Rules.Count,
            Diagnostics = pack.Diagnostics.Count,
            StorageAnalyzers = pack.StorageAnalyzers.Count,
            Recommendations = pack.Recommendations.Count,
            AutomationWorkflows = pack.AutomationWorkflows.Count,
            SafetyPolicy = pack.SafetyPolicy,
            ResourcePolicy = pack.ResourcePolicy,
            Risk = pack.Installed ? RiskLevel.Low : RiskLevel.Medium
        }).ToList();
    }

    public IReadOnlyList<MaintenancePackRuleRow> GetRuleRows()
    {
        return GetPacks().SelectMany(pack => pack.Rules.Select(rule => new MaintenancePackRuleRow
        {
            Pack = pack.Name,
            Rule = rule.Name,
            Scope = rule.Scope,
            Evidence = rule.Evidence,
            DefaultAction = rule.DefaultAction,
            RollbackPolicy = rule.RollbackPolicy,
            Risk = rule.DefaultAction.Equals("Manual review", StringComparison.OrdinalIgnoreCase) ? RiskLevel.Medium : RiskLevel.Low
        })).ToList();
    }

    private static MaintenancePackDescriptor Pack(
        string id,
        string name,
        string category,
        string summary,
        bool installed,
        IReadOnlyList<MaintenancePackRule> rules,
        IReadOnlyList<string> diagnostics,
        IReadOnlyList<string> storageAnalyzers,
        IReadOnlyList<string> recommendations,
        IReadOnlyList<string> workflows)
    {
        return new MaintenancePackDescriptor
        {
            Id = id,
            Name = name,
            Category = category,
            Summary = summary,
            Installed = installed,
            Rules = rules,
            Diagnostics = diagnostics,
            StorageAnalyzers = storageAnalyzers,
            Recommendations = recommendations,
            AutomationWorkflows = workflows
        };
    }

    private static MaintenancePackRule Rule(string name, string scope, string evidence)
    {
        return new MaintenancePackRule
        {
            Name = name,
            Scope = scope,
            Evidence = evidence,
            DefaultAction = name.Contains("volume", StringComparison.OrdinalIgnoreCase) ||
                            name.Contains("backup", StringComparison.OrdinalIgnoreCase) ||
                            name.Contains("export", StringComparison.OrdinalIgnoreCase) ||
                            name.Contains("differencing", StringComparison.OrdinalIgnoreCase)
                ? "Manual review"
                : "Preview"
        };
    }
}

public sealed class RulesMarketplaceService(MaintenancePacksService packsService)
{
    public IReadOnlyList<RulesMarketplaceItem> GetItems()
    {
        var packLookup = packsService.GetPacks().ToDictionary(pack => pack.Id, pack => pack.Name);
        var templates = new[]
        {
            Template("dev-safe-weekly", "Weekly Developer Safe Cleanup", "Automation profile", "developer-cleanup", "Runs dry-run developer cache analysis, then offers NuGet/npm/pip cache cleanup with rollback manifests.", enabled: true),
            Template("game-prelaunch", "Gaming Cleanup Before Launch", "Maintenance workflow", "gaming-cleanup", "Checks shader and launcher cache growth before a gaming session without touching saves or mods.", enabled: true),
            Template("browser-cache-threshold", "Browser Cache Threshold", "Storage analyzer", "browser-intelligence", "Raises a recommendation when browser cache growth exceeds the selected profile threshold.", enabled: true),
            Template("creative-scratch-recovery", "Creative Scratch Recovery", "Cleanup template", "creative-cleanup", "Reviews scratch and render caches and exports an archive-first plan for creative workstations.", enabled: false),
            Template("docker-volume-review", "Docker Volume Review", "Software intelligence pack", "docker-cleanup", "Maps containers, images, and volumes so data-bearing volumes remain manual-only.", enabled: false),
            Template("vm-snapshot-audit", "Virtual Machine Snapshot Audit", "Storage analyzer", "virtual-machine-cleanup", "Finds snapshot chains, stale ISOs, and VM logs while flagging differencing disks as diagnostics-only.", enabled: false),
            Template("obs-post-session", "OBS Post-Session Cleanup", "Automation profile", "streaming-cleanup", "After a streaming session, previews log, crash dump, and replay temp cleanup.", enabled: false)
        };

        return templates.Select(item => new RulesMarketplaceItem
        {
            Name = item.Name,
            Type = item.Type,
            Pack = packLookup.GetValueOrDefault(item.PackId, item.PackId),
            Description = item.Description,
            SafetyReview = item.SafetyReview,
            Enabled = item.Enabled,
            Risk = item.Enabled ? RiskLevel.Low : RiskLevel.Medium
        }).ToList();
    }

    private static MarketplaceRuleTemplate Template(string id, string name, string type, string packId, string description, bool enabled)
    {
        return new MarketplaceRuleTemplate
        {
            Id = id,
            Name = name,
            Type = type,
            PackId = packId,
            Description = description,
            Enabled = enabled
        };
    }
}

public sealed class LocalAiExplanationService
{
    public IReadOnlyList<LocalAiExplanationItem> GetPolicies()
    {
        return
        [
            Item("Cleanup risk", "Why is this cache safe to clean?", "Because the category is tied to known cache folders, active process checks pass, and rollback manifests will record every file before removal.", "Must cite category rule, exact paths, ownership evidence, and rollback status.", "Local-only context window; no cloud transmission by default."),
            Item("Storage issue summary", "Why did storage spike this week?", "The explanation combines storage timeline deltas, cache growth, installs, and cleanup history, then names the most likely driver with confidence.", "Must show source tables and deltas used for the summary.", "Summaries run against local SQLite telemetry only."),
            Item("Uninstall leftovers", "What is safe to remove after uninstall?", "Leftovers are grouped by relationship strength: direct app path evidence, publisher match, registry uninstall reference, service/task link, or weak heuristic.", "Must expose relationship evidence and mark weak matches as manual-only.", "No user files or document folders are included without explicit scope."),
            Item("Maintenance plan", "What should I do monthly?", "The plan uses ignored categories, recurring buildup, rollback availability, and environment profile to suggest a small safe routine.", "Must explain why each task exists and what it will not touch.", "Optional local model; deterministic fallback text when no model is configured.")
        ];
    }

    private static LocalAiExplanationItem Item(string area, string question, string explanation, string evidencePolicy, string dataPolicy)
    {
        return new LocalAiExplanationItem
        {
            Area = area,
            UserQuestion = question,
            Explanation = explanation,
            EvidencePolicy = evidencePolicy,
            DataPolicy = dataPolicy
        };
    }
}

public sealed class StabilityFocusService
{
    public IReadOnlyList<StabilityFocusItem> GetItems()
    {
        return
        [
            Item("Crash prevention", "No scan or pack rule can crash the shell UI.", "Guard async loads, isolate pack failures, persist recoverable action state.", "Pack analyzer throws during enumeration"),
            Item("Rollback reliability", "Undo must be available only when verified.", "Validate vault files, registry backups, and manifests before enabling undo.", "Stale rollback metadata"),
            Item("Safe file handling", "Never follow unsafe paths into user content by accident.", "Canonicalize paths, deny protected roots, require ownership evidence.", "Junction/symlink traversal and broad wildcards"),
            Item("Low RAM usage", "Large scans stream and summarize instead of retaining full trees.", "Use bounded histories, incremental indexing, and preview pagination.", "Large storage scans on low-end machines"),
            Item("Low CPU usage", "Heavy pack analysis is throttled and cancellable.", "Performance governor, scan budgets, cancellation tokens, workload suspension.", "Background scan during gaming or work"),
            Item("Accurate detection", "Weak evidence never becomes an automatic cleanup action.", "Confidence labels, manual-only weak matches, evidence-first recommendations.", "False-positive cleanup")
        ];
    }

    private static StabilityFocusItem Item(string area, string target, string control, string failureMode)
    {
        return new StabilityFocusItem
        {
            Area = area,
            ReliabilityTarget = target,
            EngineeringControl = control,
            FailureModeCovered = failureMode
        };
    }
}

public sealed class TestCoverageMatrixService
{
    public IReadOnlyList<TestCoverageTarget> GetTargets()
    {
        return
        [
            Target("Windows 10", "Legacy profile paths, older browser layouts, classic Control Panel uninstallers", "Compatibility smoke suite plus cleanup dry-run snapshots", "Path fixtures, uninstall inventory samples, rollback manifest validation"),
            Target("Windows 11", "Modern app inventory, Store apps, current browser cache roots", "Current OS integration suite and WMI/API inventory checks", "Inventory diff, event log, and dry-run report"),
            Target("HDD systems", "Slow random IO and long enumerations", "Throttled scan and cancellation tests", "Elapsed time budget and UI responsiveness capture"),
            Target("SSD systems", "Large cache growth with wear-awareness recommendations", "Storage analysis correctness and no-defrag policy checks", "Before/after simulation and SSD policy assertions"),
            Target("Gaming PCs", "Shader caches, launchers, overlays, saves, mods", "Gaming pack fixtures and save-folder exclusion tests", "Evidence report proving saves/mods are not selected automatically"),
            Target("Laptops", "Battery saver, low storage, mobile profiles", "Performance governor and low-power automation tests", "Workload suspension and battery mode logs"),
            Target("Low-end hardware", "Tight RAM and CPU budgets", "Bounded memory and chunked duplicate detection tests", "Memory ceiling and cancellation evidence"),
            Target("Developer machines", "Package caches, Docker, builds, runtimes", "Developer pack and Docker pack fixtures", "Pack reports with package-manager-safe cleanup actions")
        ];
    }

    private static TestCoverageTarget Target(string target, string scenario, string coveragePlan, string evidence)
    {
        return new TestCoverageTarget
        {
            Target = target,
            Scenario = scenario,
            CoveragePlan = coveragePlan,
            EvidenceRequired = evidence
        };
    }
}

public sealed class PerformanceEfficiencyService
{
    public IReadOnlyList<PerformanceEfficiencyItem> GetItems()
    {
        return
        [
            Item("Scan speed", "Prefer indexed roots, skip denied/protected paths early, and paginate previews.", "Interactive scan pages under 250 ms after first batch.", "Scan timing per category and first-result latency"),
            Item("File indexing", "Store lightweight file metadata snapshots and invalidate by root timestamp.", "No full reindex unless roots changed or user requests deep scan.", "Index hit rate and stale-index checks"),
            Item("Duplicate detection", "Group by size first, hash incrementally, and hash large files in chunks.", "Never hash every file blindly before size grouping.", "Candidate count reduction and chunk hash timings"),
            Item("Storage analysis", "Run top-folder traversal with depth budgets and cancellation.", "UI stays responsive during large drive analysis.", "Cancellation and progress telemetry"),
            Item("Startup analysis", "Cache publisher/signature metadata and refresh changed entries only.", "Startup refresh avoids repeated expensive WMI calls.", "Changed-entry count and refresh duration")
        ];
    }

    private static PerformanceEfficiencyItem Item(string area, string optimization, string budget, string measurement)
    {
        return new PerformanceEfficiencyItem
        {
            Area = area,
            Optimization = optimization,
            Budget = budget,
            Measurement = measurement
        };
    }
}

public sealed class TrustFeatureService
{
    public IReadOnlyList<TrustFeatureStatus> GetItems()
    {
        return
        [
            Item("Detailed logs", "Every maintenance action has a timestamp, scope, result, and rollback reference.", "SQLite action history and exported reports.", "Append-only logging before and after mutation."),
            Item("Evidence-based recommendations", "Aegis explains why it recommends an action.", "Show evidence rows cite exact files, registry keys, services, tasks, or timelines.", "No recommendation without evidence text."),
            Item("Cleanup previews", "Users see exact files before deletion.", "Preview category files, sizes, risk, and explanation.", "Deletion command consumes preview manifest, not a fresh broad scan."),
            Item("Dry-run modes", "Automations can simulate without changing the device.", "Dry-run report lists found, skipped, risk, and rollback plan.", "Workflow engine defaults new rules to dry-run."),
            Item("Rollback guarantees", "Undo labels reflect verified rollback data, not wishful thinking.", "Vault path, registry backup, startup/service change log.", "Undo disabled if backing data cannot be verified.")
        ];
    }

    private static TrustFeatureStatus Item(string feature, string promise, string evidence, string enforcement)
    {
        return new TrustFeatureStatus
        {
            Feature = feature,
            UserPromise = promise,
            Evidence = evidence,
            Enforcement = enforcement
        };
    }
}

public sealed class VisualizationExpansionService
{
    public IReadOnlyList<VisualizationExpansionItem> GetItems()
    {
        return
        [
            Item("Storage growth heatmap", "Reveal which roots are growing repeatedly.", "storage_timeline and category deltas", "Filter by drive, pack, app, and date range"),
            Item("App relationship graph", "Show what belongs to an application before cleanup or uninstall.", "App profiles, services, tasks, startup entries, folders", "Select nodes to reveal evidence and rollback options"),
            Item("Cleanup impact analytics", "Compare simulated and actual recovered space and startup impact.", "Cleanup reports, before/after cards, startup scores", "Trend by category and maintenance profile"),
            Item("Maintenance timeline", "Show installs, removals, cleanups, spikes, and automation runs together.", "Action history, lifecycle events, platform events", "Zoom by week/month and export technician report"),
            Item("Pack contribution view", "Explain which optional packs are producing value.", "Pack reports, marketplace rule events, cleanup history", "Sort by recovered space, risk avoided, and recommendations accepted")
        ];
    }

    private static VisualizationExpansionItem Item(string visualization, string purpose, string dataSource, string interaction)
    {
        return new VisualizationExpansionItem
        {
            Visualization = visualization,
            Purpose = purpose,
            DataSource = dataSource,
            Interaction = interaction
        };
    }
}

public sealed class PortableTechnicianToolkitService
{
    public IReadOnlyList<PortableToolkitCapability> GetCapabilities()
    {
        return
        [
            Capability("Portable diagnostics mode", "Read-mostly", "Runs inventory, scores, startup/service analysis, and report export from a portable folder.", "No cleanup action without local confirmation and writable log folder."),
            Capability("Cleanup-on-USB toolkit", "Portable maintenance", "Carries vetted packs, dry-run profiles, and report templates for technician workflows.", "Rules remain preview-first and do not auto-delete external customer data."),
            Capability("Offline maintenance mode", "Offline-first", "Analyzes mounted Windows volumes, logs, caches, and uninstall residue without account/cloud dependencies.", "Registry hive handling is backup-first and manual-only for risky keys."),
            Capability("Safe recovery environment", "Recovery support", "Exports manifests, validates rollback vaults, and prepares repair command guidance.", "Repair actions are explicit, logged, and reversible where possible."),
            Capability("Technician evidence bundle", "Export", "Bundles reports, timelines, pack findings, and rollback status for handoff.", "Redacts user-selected sensitive paths before sharing.")
        ];
    }

    private static PortableToolkitCapability Capability(string capability, string mode, string whatItDoes, string safetyBoundary)
    {
        return new PortableToolkitCapability
        {
            Capability = capability,
            Mode = mode,
            WhatItDoes = whatItDoes,
            SafetyBoundary = safetyBoundary
        };
    }
}
