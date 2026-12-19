# PlatformGuard

Read-only Unity Editor package for inspecting Player configuration across Windows, macOS, Android, iOS and WebGL.

## Requirements
Unity 2022.3 LTS or later. Primary development project: Unity 6.3.10f1. Install Unity Build Support modules for platforms you want to inspect.

## Installation
This repository embeds the package at `Packages/com.platformguard.configuration-analyzer`. Open the repository root as a Unity project; no separate package installation is required.

## Open
Tools > PlatformGuard > Configuration Analyzer.

## Core workflow
1. Scan Project.
2. Review health and evidence-backed findings.
3. Load a prior snapshot or use local scan history to identify regressions.
4. Save a snapshot or export HTML/JSON reports.

## Capabilities
- Detects build module availability and captures settings exposed by stable public Unity APIs.
- Extensible validation rule API: custom editor assemblies can register an `IValidationRule` using `PlatformGuardRules.Register`.
- Findings include severity, confidence, evidence and a recommendation.
- Coverage-aware project and per-platform health scores: unavailable build modules are marked Not Inspected and excluded from the average; informational findings do not reduce scores. Overall health averages inspected platforms only and reports inspection coverage separately.
- Local rolling snapshot history (last 30 scans) is stored under `Library/PlatformGuard/History` and is not committed as project content.
- Regression detection identifies new, resolved and persistent findings.
- Pre-build analysis checks the active target, logs evidence and compares with a target-matched baseline. It never blocks builds by default.
- Exports standalone HTML/JSON reports and diagnostic JSON.

## Accuracy and safety
Windows and macOS share Unity's Standalone BuildTargetGroup; their settings are not represented as independent configurations. Color space, company name and product name are project-wide. Unsupported/unexposed settings are not guessed. Findings are advisory; health scores are rule-based indicators, not build guarantees. If no platforms can be inspected, overall health is Unknown rather than Healthy. The package does not change Player Settings, switch build targets, install modules, or contact external services.

## Tests
Run the PlatformGuard EditMode tests in Unity Test Runner. This branch update has not been compiled or executed in the target Unity installation; verify in Unity 6.3.10f1 and Unity 2022.3 LTS before production release.
