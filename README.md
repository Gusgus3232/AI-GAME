# PlatformGuard

PlatformGuard is a Unity Editor extension for read-only analysis of cross-platform Player configuration.

## Project setup
- Unity Editor: **6.3.10f1** (Unity 2022.3 LTS compatibility is a package target).
- Embedded package: `Packages/com.platformguard.configuration-analyzer`.
- Open the project and use **Tools → PlatformGuard → Configuration Analyzer**.

## Scope
The repository is dedicated to the PlatformGuard editor extension. It contains no game scenes, gameplay scripts, prefabs, art, audio, or game-specific assets. The Unity project settings are retained as the host project configuration; identifiers and game branding have been reset.

## Safety
PlatformGuard is read-only. It does not change Player Settings, switch the active build target, install platform modules, or block builds. Findings are advisory. Windows and macOS share Unity's Standalone settings, and project-wide settings are labeled as such.

## Validation status
The source and EditMode tests are present, but compilation and test execution in Unity 6.3.10f1 have not yet been confirmed. Run the PlatformGuard EditMode tests in Unity Test Runner before treating this branch as release-ready.
