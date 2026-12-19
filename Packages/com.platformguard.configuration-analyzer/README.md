# PlatformGuard

Read-only Unity Editor package for inspecting Player configuration across Windows, macOS, Android, iOS and WebGL.

## Requirements
Unity 2022.3 LTS or later. Primary development project: Unity 6.3.10f1. Install Unity Build Support modules for platforms you want to inspect.

## Installation
This repository embeds the package at `Packages/com.platformguard.configuration-analyzer`. Open the repository root as a Unity project; no separate package installation is required.

## Open
Tools > PlatformGuard > Configuration Analyzer.

## Features
- Detects build module availability.
- Captures scripting backend, API compatibility, managed stripping, scripting defines, application identifier, color space, company and product names where public Unity APIs expose them.
- Runs conservative advisory validation.
- Saves/loads JSON snapshots and compares captured settings.
- Exports standalone HTML and JSON reports.
- Logs advisory findings before builds without blocking them.

## Accuracy and safety
Windows and macOS share Unity's Standalone BuildTargetGroup; their settings are not represented as independent configurations. Color space, company name and product name are project-wide. Unsupported/unexposed settings are not guessed. The package does not change Player Settings, switch build targets, install modules, or contact external services.

## Tests
Run the PlatformGuard EditMode tests in Unity Test Runner. Compilation and test execution in the target Unity installation are still required before production release.
