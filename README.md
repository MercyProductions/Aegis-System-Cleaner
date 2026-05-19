# Aegis System Cleaner

Premium Windows desktop maintenance platform built with C#, .NET 8, WPF, MVVM, SQLite, CommunityToolkit.Mvvm, WMI/Windows APIs, and ScottPlot.

## What It Includes

- Dashboard with health score, recoverable space, startup impact, installed apps, last cleanup, stability status, storage visualization, recent actions, and recommendations.
- Smart Cleanup with exact categories, validated paths, dry-run previews, exact file lists, size estimates, risk levels, explanations, manifests, warning dialogs, and rollback-vault execution.
- Cleanup Intelligence with category growth history, recurrence explanations, repeated buildup detection, and recommended cleanup cadence.
- Correlation Engine that links startup slowdown, cache growth, app installs, disk spikes, services, leftovers, browser bloat, and game launcher cache growth into root-cause recommendations.
- Device Hygiene Score with storage, startup, software, background load, cleanup status, app bloat, privacy hygiene, and overall maintenance scoring.
- Unified Device State Engine that models installed software, startup state, services, storage usage, cache growth, clutter, leftovers, maintenance history, and cleanup trends.
- Predictive Maintenance forecasts rapidly growing caches, startup drift, storage exhaustion risk, repeated clutter, duplicate growth, and browser/storage bloat.
- Deep Uninstaller with installed application detection, MSI/EXE metadata, uninstall plan logging, and leftover analysis across folders, registry remnants, services, scheduled tasks, startup entries, shell extensions, and shortcuts.
- App Lifecycle Tracking shows what changed on the system across install events, update/version hints, startup additions, services, scheduled tasks, registry additions, and shell extensions.
- App Hygiene Profiles score each app across storage, startup, background activity, cleanup impact, and leftover risk.
- App Bloat Analysis with install date, last-used estimates, disk usage, startup/services/tasks/background activity, leftover risk, software health scoring, and deep app profiles.
- App Relationship Mapping that answers what belongs to an application across processes, services, startup entries, tasks, registry keys, install folders, and cleanup recommendations.
- Deep Dependency Mapping connects apps, runtimes, services, startup entries, scheduled tasks, drivers, and install folders for removal impact analysis.
- Install Monitoring and enhanced Installation Tracking snapshots for installed apps, registry additions, startup changes, services, scheduled tasks, and shell extensions.
- Real-Time Hygiene Monitor watches startup entries, scheduled task signals, runaway cache growth, temp file pressure, installer remnants, and duplicate accumulation.
- Deep Residual Intelligence for orphaned folders, dead registry paths, broken startup links, invalid uninstall entries, abandoned services, unused runtime hints, and stale update leftovers.
- Storage Intelligence with largest folders, largest files, duplicate detection, old installer detection, game launcher cache detection, cache growth recommendations, advanced storage insights, and storage timeline snapshots.
- Smart Watcher for new app signals, startup changes, scheduled-task changes, major cache growth, and proactive hygiene alerts.
- Cleanup Simulation with before-to-after recovered space, startup impact, and background load estimates before any cleanup.
- Cleanup Safety Verification validates file ownership, app relationships, critical paths, rollback data, and impact before deletion.
- Long-Term Trends for startup slowdown, storage growth, cache growth, recurring cleanup categories, software accumulation, and app usage signals.
- Maintenance Timeline visualizes installs, removals, updates, cleanups, storage spikes, startup changes, and clutter progression.
- Adaptive Cleanup Intelligence learns frequently cleaned categories, recurring clutter, safest categories, and ignored categories to adapt recommendations.
- Environment Profiles tune monitoring sensitivity and cleanup priorities for Gaming Rig, Developer Workstation, Streaming PC, Office PC, Low Storage Laptop, and Content Creation Setup.
- Automation Center workflows for weekly safe cleanup, gaming cleanup before launch, storage recovery, browser cleanup schedules, and developer environment cleanup.
- Advanced Automation Studio defines IF/THEN maintenance workflows with dry-run-first policies.
- Plugin Architecture describes launcher, developer, browser, creative software, storage analyzer, and runtime cleanup packs.
- Cross-Aegis Integration exposes shared health history, maintenance insights, system intelligence, and cleanup analytics for Smart PC Optimizer, Automatic Troubleshooter, Monitoring, and future diagnostics tools.
- Maintenance Profiles plus Developer & Gaming cleanup profiles for Visual Studio, NuGet, npm/yarn, pip, Docker, build artifacts, shader caches, launcher caches, crash logs, and replay/temp files.
- Professional Visualizations for app impact graphs, cleanup timeline categories, startup dependency views, storage treemaps, and growth graphs.
- Local Markdown export reports for cleanup, uninstall, storage analysis, storage growth, app bloat, startup impact, and watcher signals.
- Test Mode with fake temp files, fake app leftovers, fake startup metadata, and fake registry metadata under an isolated TestLab folder.
- Leftover Scanner, Startup Manager, Services Analyzer, Registry Hygiene, Browser Cleanup, Duplicate Finder, Large File Analyzer, Gaming Optimization, Repair Tools, History & Rollback, Automation, and Settings modules.
- SQLite action logging under `%LOCALAPPDATA%\Aegis System Cleaner\aegis-cleaner.db`.
- Rollback vault, manifests, reports, registry backups, and install snapshots under `%LOCALAPPDATA%\Aegis System Cleaner`.

## Safety Policy

Aegis avoids fear-based counts and does not blindly remove unknown files. Smart Cleanup never targets user Documents, Downloads, Desktop, Pictures, Music, Videos, or game-save style user content automatically. Browser cleanup is cache-only and excludes passwords, sessions, bookmarks, cookies, and profile databases by default. Duplicate detection is analysis-only. Registry and leftover hygiene are review-first. Cleanup moves files into the rollback vault when possible instead of direct deletion, records per-file rollback rows in SQLite, and writes local JSON manifests.

## Phase 2 Safety Features

- `Dry Run` writes a cleanup manifest without moving files.
- `Cleanup Selected` shows a warning dialog and then writes a manifest and rollback records.
- `Undo Last Action` restores the latest reversible cleanup batch when original paths are available.
- Cleanup reports include categories, explanations, previews, sizes, and validation results.
- Uninstall reports include app metadata, native uninstall command, and leftover findings.
- Storage reports include largest folders, largest files, duplicate groups, old installers, and launcher caches.
- Test Mode validates cleanup and rollback against generated fake data only.

## Phase 3 Intelligence Features

- Category snapshots are stored in SQLite so Aegis can show what grows over time and explain why it returns.
- Software health scores combine size, startup impact, services, tasks, background process hints, crash evidence, update age, and leftover footprint.
- Deep app profiles show install path, uninstall command, registry hints, services, scheduled tasks, startup links, related folders, evidence, and cleanup recommendations.
- Storage timeline snapshots track disk usage, cache growth, largest-folder movement, and cleanup history.
- Smart Watcher converts install snapshots, autoruns, scheduled tasks, and cleanup growth into explainable signals with evidence and rollback labels.
- Maintenance profiles separate safe/default/advanced action groups so normal users and advanced users see different risk boundaries.

## Phase 4 Platform Features

- Correlation Engine stops treating findings as isolated rows and connects installs, cache growth, startup impact, services, leftovers, browser bloat, game caches, and storage spikes into cleanup chains.
- Device Hygiene Score breaks maintenance into seven transparent scores and rolls them into one overall score without fake scare counts.
- Enhanced Installation Tracking captures app, registry, startup, service, scheduled task, and shell extension snapshots for cleaner uninstall and rollback evidence.
- Residual Intelligence expands beyond app leftovers into invalid uninstall entries, abandoned service hints, unused runtime hints, and stale update leftovers.
- App Relationship Map shows processes, services, startup links, tasks, registry hints, folders, and cleanup recommendations that appear to belong to a selected app.
- Advanced Storage Intelligence adds archive recommendations, old-file detection, duplicate clusters, inactive app signals, SSD pressure awareness, developer caches, and game cache analysis.
- Cleanup Simulation estimates recovered space, startup improvement, and background load reduction before cleanup.
- Long-Term Trends and Professional Visualizations turn SQLite history into maintenance intelligence over time.
- Automation Center defines safe/default/advanced workflows with dry-run-first policies and explicit exclusions.

## Phase 5 Lifecycle Intelligence Features

- Unified Device State Engine builds a current device model from software inventory, startup state, services, storage, cleanup, leftovers, history, and trend data.
- Predictive Maintenance turns repeated snapshots into preventative recommendations, cleanup forecasts, and storage exhaustion warnings.
- App Lifecycle Tracking and Maintenance Timeline answer “what changed on this system?” across installs, updates, cleanup actions, storage spikes, startup changes, and clutter progression.
- App Hygiene Profiles and Deep Dependency Mapping make per-app maintenance safer by scoring storage/startup/background/cleanup/leftover impact and mapping runtimes, services, tasks, drivers, folders, and startup links.
- Real-Time Hygiene Monitor surfaces newly risky startup entries, cache spikes, temp pressure, abandoned installers, and duplicate accumulation as review-first signals.
- Adaptive Cleanup Intelligence learns from local cleanup history so ignored categories, recurring clutter, and safer categories influence future recommendations.
- Environment Profiles adjust priorities for gaming, developer, streaming, office, low-storage laptop, and content creation setups.
- Cleanup Safety Verification checks file ownership, app relationships, critical paths, rollback plan, and estimated impact before deletion.
- Advanced Automation Studio models IF/THEN workflows like low-free-space recovery and post-uninstall residual review with dry-run-first rules.
- Plugin Architecture and Cross-Aegis Integration define how future Aegis tools and cleanup packs share health history, maintenance insights, system intelligence, and cleanup analytics.

## Phase 6 Operations Platform Features

- The solution now has dedicated platform assemblies: `Aegis.Core`, `Aegis.Cleanup`, `Aegis.Storage`, `Aegis.Software`, `Aegis.Automation`, `Aegis.Diagnostics`, `Aegis.Rollback`, with the WPF app acting as the `Aegis.UI` host.
- `Aegis.Core` provides the shared event bus, bounded device state store, SQLite migration runner, operation journal, performance governor, and module descriptors.
- Module assemblies expose contracts and descriptors so cleanup, storage, software lifecycle, automation, diagnostics, and rollback can evolve behind stable boundaries.
- Shared Event System publishes module events such as uninstall completion, startup additions, cache thresholds, and storage spikes, and persists them to `platform_event_log`.
- Unified Data Layer adds versioned migrations and platform tables for events, automation execution logs, and maintenance analytics while preserving existing cleanup/storage/install/rollback histories.
- Reliability Engineering surfaces crash recovery, interrupted cleanup recovery, rollback validation, corruption prevention, safe deletion verification, and transaction-like cleanup checks.
- Performance Constraints define minimal CPU/RAM posture, bounded polling, throttled heavy analysis, and workload suspension policies for gaming or presentations.
- Full Automation Studio and Plugin Architecture now sit beside platform architecture views so workflows, plugin packs, and future SDK seams are visible in-product.
- Technician Features enumerate diagnostic bundles, cleanup reports, install/uninstall timelines, maintenance exports, service dependency graphs, and software relationship maps.

## Phase 7 Specialized Module Features

- `Aegis.Packs` adds an optional-pack contract boundary so new value comes from installable packs, workflows, analyzers, and integrations instead of endless cleaner-core growth.
- Core Philosophy freezes the product posture: safe defaults, transparent recommendations, low overhead, modular growth, rollback-first operations, and no fake optimization claims.
- Maintenance Packs model Developer, Gaming, Browser Intelligence, Adobe/Creative, Docker, Virtual Machine, and OBS/Streaming packs with rules, diagnostics, storage analyzers, recommendations, automation workflows, safety policy, and resource policy.
- Rules Marketplace provides internal cleanup templates, automation profiles, maintenance workflows, storage analyzers, and software intelligence packs with review requirements and installable status.
- Local Explanation Layer defines optional local-first AI assistance for cleanup risks, storage issues, uninstall leftovers, and maintenance plans, with deterministic fallback behavior and evidence requirements.
- Stability Focus and Test Coverage Matrix track crash prevention, rollback reliability, safe file handling, low CPU/RAM posture, detection accuracy, and coverage targets for Windows 10/11, HDD/SSD, gaming PCs, laptops, low-end hardware, and developer machines.
- Performance Efficiency defines budgets for scan speed, file indexing, duplicate detection, storage analysis, and startup analysis.
- Trust Center centralizes detailed logs, evidence-based recommendations, cleanup previews, dry-run modes, and verified rollback guarantees.
- Visualization Expansion plans storage growth heatmaps, app relationship graphs, cleanup impact analytics, maintenance timelines, and pack contribution views.
- Portable Technician Toolkit defines portable diagnostics mode, cleanup-on-USB, offline maintenance, safe recovery support, and evidence bundle exports.

## Build

```powershell
dotnet build .\AegisSystemCleaner.slnx -c Debug
```

## Run

```powershell
dotnet run --project .\src\AegisCleaner\AegisCleaner.csproj
```

## Architecture

```text
src/
  Aegis.Core/       event bus, migrations, state, reliability, performance primitives
  Aegis.Cleanup/    cleanup contracts and engine boundary
  Aegis.Storage/    storage contracts and analysis boundary
  Aegis.Software/   software lifecycle contracts
  Aegis.Automation/ workflow and automation contracts
  Aegis.Diagnostics/diagnostics contracts
  Aegis.Rollback/   rollback contracts
  Aegis.Packs/      optional maintenance pack and marketplace contracts
  AegisCleaner/
    Views/          WPF module screens
    ViewModels/     CommunityToolkit.Mvvm view models
    Models/         cleanup, uninstall, storage, services, startup, history models
    Services/       safety, storage, module catalog
    Components/     reusable WPF controls
    Themes/         premium dark Aegis resource dictionary
    Data/           SQLite action and rollback logging
    Utilities/      byte formatting, command runner, path safety, converters
    Diagnostics/    dashboard diagnostics and repair tools
    Cleanup/        smart cleanup scan and rollback execution
    Uninstall/      installed app inventory and leftover scanner
    Monitoring/     startup and services analyzers
```
