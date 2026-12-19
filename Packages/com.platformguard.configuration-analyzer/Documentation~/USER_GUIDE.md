# User Guide
1. Copy the PlatformGuard folder into your Unity project's Packages directory.
2. Open Tools > PlatformGuard > Configuration Analyzer.
3. Click Scan Project and review platform availability and findings.
4. Click Save Snapshot to save a JSON configuration snapshot.
5. Load a previous snapshot to compare it with a fresh scan.
6. Use Export HTML or Export JSON to generate a report.

Before builds, PlatformGuard logs relevant advisory findings to the Unity Console. It never cancels builds or modifies Player Settings. Missing modules are reported as unavailable. Windows and macOS share Standalone settings in Unity, and project-wide settings are labeled accordingly.
