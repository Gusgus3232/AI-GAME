# Production Status

_Last updated: 2026-12-17_

## Repository baseline
- Repository: Gusgus3232/AI-GAME
- Branch inspected: main
- Unity version: 6000.3.10f1 (from prior repository audit; re-verify if project version changes).
- Starter stack includes URP, Input System, uGUI, AI Navigation, and Unity Test Framework.
- Current repository tree contains the Unity starter project, SampleScene, URP settings, input actions, and tutorial-template files.
- No game-specific gameplay implementation, production UI, player/enemy/weapon art, or audio was present in the inspected tree.

## Verified in this session
- GitHub connector repository discovery succeeded for Gusgus3232/AI-GAME.
- Read access succeeded: recursive Git tree for main was returned.
- The repository contains a Unity project structure with Assets, Packages, and ProjectSettings.
- GitHub write access is verified; gameplay code and Unity metadata have been committed and read back.
- User reports that the initial gameplay foundation compiles in their Unity Editor. This is a user-reported check; no independent Editor/CI run is available through the GitHub connector.
- Play Mode, Android build, and physical-device performance remain unverified.

## Current phase
Greybox vertical-slice integration tooling committed; user must run the Unity Editor setup command to generate the scene and validate it.

## Implementation committed
- Added `ArenaSurvivor.IDamageable` damage contract.
- Added reusable `Health` component with guarded damage/healing and one-shot death event.
- Added camera-relative `PlayerMotor`; exposes `SetMoveInput(Vector2)` and is wired to the generated on-screen joystick; keyboard/gamepad input remains available for Editor testing.
- Added `ThirdPersonCameraRig` with smoothed follow and explicit target assignment.
- Added `EnemyChaser` melee pursuit archetype.
- Added `AutoTargetWeapon` using a fixed-size `OverlapSphereNonAlloc` buffer and owner-self exclusion.
- Refactored `EnemyChaser` to combine horizontal movement and gravity into one `CharacterController.Move` call per frame.
- Added `PlayerProgression` for run-scoped XP, escalating level thresholds, overflow-safe XP accumulation, and level/XP events.
- Added `ExperiencePickup` for one-shot trigger-based XP collection; it configures its collider as a trigger at runtime.
- Added `ArenaWaveSpawner` for escalating enemy waves and XP drops on enemy death.
- Added `MobileJoystick` touch input and `ArenaHUD` for health, XP, level, wave, and enemy-count display.
- Added `ArenaSceneSetup` Editor utility. Menu command: `Arena Survivor > Build Greybox Vertical Slice`. It creates the scene, player/enemy/pickup prefabs, camera, touch joystick, HUD, wave director, materials, Enemy layer, and build-settings entry.
- Added stable Unity .meta files for new scripts and folders.

## Integration status / known gaps
- The scene integration tool is committed but has not yet been run inside Unity. The generated scene and prefabs do not exist in the repository until the user runs the menu command and commits the generated assets.
- Generated capsule/sphere/cube meshes and flat materials are explicitly temporary greybox proxies for integration testing, not approved final game art. Replace them with user-approved free Unity Asset Store assets.
- Final player/enemy models, arena art, animation controllers, upgrade selection, run state, persistence, production menus, audio/VFX, ads, and remove-ads purchase flow remain unimplemented.
- Enemy collision/attack balance, target layers, CharacterController dimensions, and camera tuning require scene setup and Play Mode validation.
- Auto weapon currently applies damage directly without projectile/impact presentation; intentional for the first combat logic slice.
- The user-reported compile result applies to the earlier gameplay foundation only. All newly committed integration scripts still require a fresh Unity compile and Play Mode validation.

## Roadmap
1. Establish and maintain this source-of-truth documentation.
2. Audit project settings, scenes, input actions, package versions, and build configuration.
3. Define the gameplay architecture and folder structure without disrupting existing Unity assets.
4. Identify required free Unity Asset Store assets; verify free status and licensing and present them to the user for case-by-case import.
5. Generate and validate the greybox vertical slice through `Arena Survivor > Build Greybox Vertical Slice`; fix any compile/setup/Play Mode defects.
6. Replace greybox proxies with approved free Asset Store character, enemy, and arena assets.
7. Add enemy archetypes, weapon variants, upgrade selection, and run progression.
8. Add menus, pause/results flows, persistence, audio, and VFX.
9. Profile and optimize for low-/mid-range Android.
10. Run quality gates, produce Android build if the environment permits, and document release blockers.

## Proposed folder organization
Adapt to the existing project rather than blindly moving files:
```
Assets/_Project/
  Art/{Characters,Enemies,Environment,Weapons,Materials,VFX}
  Audio/{Music,SFX}
  Animations/
  Prefabs/{Player,Enemies,Weapons,Environment}
  Scenes/
  Scripts/{Core,Player,Combat,Enemies,Waves,Progression,Weapons,UI,Audio,SaveSystem}
  UI/
  ScriptableObjects/
  Settings/
Assets/ThirdParty/FreeAssetStoreAssets/
```
Preserve .meta files and keep third-party content separate from project-authored code.

## Asset tracking
See docs/ASSET_REGISTER.md. No assets have been approved or registered yet.

## Validation record
| Check | Status | Notes |
|---|---|---|
| Repository discovery | PASS | AI-GAME found through installed GitHub repositories |
| Repository tree read | PASS | main recursive tree fetched |
| Initial gameplay scripts committed | PASS (repository write/read) | Health, damage contract, player motor, camera rig, chaser enemy, auto-target weapon |
| XP progression scripts committed | PASS (repository write/read) | PlayerProgression and ExperiencePickup; fresh compile/Play Mode check pending |
| Greybox scene integration tooling committed | PASS (repository write/read) | Editor generator and runtime wave/HUD/joystick scripts; must run in Unity Editor |
| Unity project open | USER CONFIRMED | User reports initial project opens and initial gameplay foundation compiles |
| Greybox scene generation | NOT RUN | User must run the Editor menu command |
| Initial gameplay foundation compilation | USER-REPORTED PASS | User reports the initial scripts compile; latest changes still need a fresh compile. |
| Play Mode gameplay | NOT RUN | |
| Save/load verification | NOT RUN | |
| Android build | NOT RUN | |
| Physical-device performance | NOT RUN | |
| APK/AAB delivery | NOT AVAILABLE YET | |

## Blockers / constraints
- GitHub repository access does not provide a running Unity Editor or Android build environment; the scene generator must be executed locally.
- User imports approved free Asset Store assets case-by-case.
- GitHub writes now succeed; gameplay scripts and metadata are committed. User reports the initial foundation compiles; each subsequent code slice still needs a fresh Editor compile and scene/Play Mode validation.
