# Changelog

## 0.2.1
- Corrected health scoring: informational findings no longer reduce scores.
- Excluded platforms without installed build modules from health scoring.
- Added an explicit Not Inspected platform status and inspection coverage percentage.
- Overall health now averages inspected platforms only; no inspected platforms yields Unknown.
- Updated the UI and HTML report to show coverage and omit scores for uninspected platforms.
- Added regression tests for unavailable platforms, zero inspection coverage and informational findings.

## 0.2.0
- Added an extensible validation rule API with registration and removal of custom rules.
- Added evidence and confidence metadata to findings.
- Added project and per-platform health summaries.
- Added regression detection for introduced, resolved and persistent findings.
- Added bounded local snapshot history in the Unity Library folder.
- Added pre-build target-specific analysis and baseline comparison; builds remain advisory and non-blocking.
- Added diagnostics view and JSON diagnostics export.
- Improved HTML report with health, platform summaries, evidence and confidence.
- Expanded automated tests for validation, health scoring and regressions.

## 0.1.0
- Initial cross-platform configuration scanner, snapshots, comparison, reports and advisory pre-build checks.
