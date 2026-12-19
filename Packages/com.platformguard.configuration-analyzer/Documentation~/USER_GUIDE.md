# User Guide

1. Open this repository's root folder in Unity 6.3.10f1 or a compatible Unity 2022.3 LTS editor.
2. Wait for Package Manager and script compilation to finish.
3. Open **Tools > PlatformGuard > Configuration Analyzer**.
4. Select **Scan Project**. The Health tab summarizes the rule-based status and platform findings.
5. Open **Findings** to inspect severity, platform, confidence, evidence and recommendations.
6. Save a JSON snapshot or export HTML/JSON reports.
7. Load a saved snapshot to compare it with the current scan. Repeated scans also use the local rolling history.
8. Open **Compare** to see introduced/resolved findings and setting changes.
9. Open **Diagnostics** or export diagnostic JSON when troubleshooting.

## Snapshot history
PlatformGuard keeps up to 30 local snapshots under the project's Unity `Library/PlatformGuard/History` directory. These are local cache/history files and should not be committed to source control. The history is bounded and does not alter project settings.

## Custom validation rules
An editor assembly can implement `PlatformGuard.IValidationRule` and register an instance with `PlatformGuard.PlatformGuardRules.Register(rule)`. Rule IDs must be unique and stable. Rules should be deterministic, read-only, and report evidence and confidence. A rule can be removed with `PlatformGuardRules.Unregister(id)`.

## Build integration
Before a build, PlatformGuard analyzes the active build target, writes findings and evidence to the Unity Console, and compares findings with the latest local snapshot for that target. The build remains non-blocking; findings are advisory. If analysis fails, PlatformGuard logs a warning and allows Unity's build process to continue.

## Known modeling limitations
Windows and macOS share Unity's Standalone BuildTargetGroup, so their shared settings cannot be presented as independent values. Project-wide settings are labeled as such. Unsupported or inaccessible settings are not inferred. Health scores are heuristic summaries of enabled rules, not a prediction or guarantee of build success.

## Verification
Run the PlatformGuard EditMode tests in Unity Test Runner. This update has not yet been compiled or executed in Unity. Verify in Unity 6.3.10f1 and Unity 2022.3 LTS before publishing.
\n\n## Health scores and inspection coverage\nHealth scores are calculated only for platforms whose build module is installed and whose configuration is inspectable. Platforms without an installed module are labeled **Not Inspected**, receive no numeric score, and are excluded from the overall average. Informational findings are displayed but do not reduce the score. The overall score is the average of inspected platform scores; inspection coverage is shown separately as inspected platforms divided by total platforms. If no platform is inspected, the overall status is **Unknown** and no health score is presented as a valid measurement.\n