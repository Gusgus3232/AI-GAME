# User Guide

1. Open this repository's root folder in Unity 6.3.10f1 or a compatible Unity 2022.3 LTS editor.
2. Wait for Unity Package Manager and script compilation to finish.
3. Open **Tools > PlatformGuard > Configuration Analyzer**.
4. Select **Scan Project** and review platform availability and findings.
5. Select **Save Snapshot** to save a JSON configuration snapshot.
6. Load a previous snapshot and run a fresh scan to compare configurations.
7. Use **Export HTML** or **Export JSON** to generate a report.

Before builds, PlatformGuard logs relevant advisory findings to the Unity Console. It never cancels builds or modifies Player Settings. Missing modules are reported as unavailable. Windows and macOS share Standalone settings in Unity, and project-wide settings are labeled accordingly.

Run the PlatformGuard EditMode tests in Unity Test Runner. The package has not yet been compiled or executed in the target Unity editor as part of this repository update.
