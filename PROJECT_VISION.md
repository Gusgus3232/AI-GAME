# Project Vision

## Product
An offline, single-player, third-person 3D arena-survival roguelite for Android. The presentation is low-poly 3D, landscape orientation, with a male player character. Prioritize stable performance on low- and mid-range Android devices.

## Platform and technical baseline
- Unity 6 project; repository currently reports Unity 6000.3.10f1.
- Universal Render Pipeline (URP).
- Input System package and uGUI are present in the starter project.
- Android is the release target; landscape orientation.
- Offline single-player. Do not introduce mandatory online services.

## Asset sourcing rules
- Only free assets from the Unity Asset Store may be recommended for project art/audio/VFX.
- Before recommending an asset, verify its current free status and licensing and record the check date, publisher, intended use, and import destination in docs/ASSET_REGISTER.md.
- Present each asset as it becomes necessary. The user imports assets case-by-case.
- Never purchase assets or source from other marketplaces.
- Do not silently replace missing final art with primitives or placeholders. Clearly record any temporary development-only substitute and its removal requirement.

## Core gameplay requirements
- Responsive third-person mobile movement controls.
- Multiple enemy archetypes with distinct behaviors.
- Automated combat and weapon systems.
- Enemy wave progression and escalating challenge.
- XP collection, player leveling, and randomized upgrade choices.
- Persistent progression and save/load.
- Multiple weapons and unlockable content.
- Main menu, gameplay HUD, pause menu, upgrade UI, and run-results screen.
- Audio and visual effects.
- Performance-conscious implementation suitable for mid-range Android.

## Working design proposals (not yet user-approved as final)
These are defaults for prototyping and may be adjusted after a playable slice:
- Runs approximately 10–20 minutes.
- Weapon families may include projectile, area-of-effect, and rapid-fire attacks.
- Enemy roles may include chaser, flanker, ranged, tank, and boss.
- Boss encounters may occur at milestone waves.
- Persistent currency may support meta-progression.
- Use ScriptableObjects for tunable weapons, enemies, waves, and upgrades where appropriate.

## Production and quality gates
- Keep the Unity project structure clean and preserve Unity .meta files.
- Prefer pooling for frequently spawned objects and avoid avoidable per-frame allocations.
- Validate clean project opening, gameplay flow, touch input, progression, upgrades, save/restore, death/restart, and Android build.
- Do not claim compilation, Play Mode, device performance, or APK/AAB validation unless actually run.
- Record defects, unverified assumptions, and release blockers in PRODUCTION_STATUS.md.

## Asset and project documentation
- PROJECT_VISION.md is the canonical product specification.
- PRODUCTION_STATUS.md is the living production log and task tracker.
- docs/ASSET_REGISTER.md is the source of truth for external assets and import/integration status.
