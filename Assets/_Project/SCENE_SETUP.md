# Greybox Vertical Slice Setup

## Purpose

The Editor utility assembles the first integrated gameplay scene from the committed runtime components. It is a temporary integration/test environment, not final visual production. All generated capsule, sphere, cube, and flat-colour material assets are explicitly labelled greybox proxies.

## Requirements

- Open this repository in Unity **6000.3.10f1**.
- Allow the Input System, URP, and uGUI packages to finish importing.
- Wait for script compilation to finish with no errors.
- Do not run the menu command while Unity is compiling.

## Generate the scene

1. In Unity, open **Arena Survivor > Build Greybox Vertical Slice**.
2. Confirm the scene-save prompt.
3. Wait for the generator to finish.
4. Open `Assets/_Project/Scenes/ArenaVerticalSlice.unity` if it is not already open.
5. Press **Play**.

The generator creates:
- `Assets/_Project/Scenes/ArenaVerticalSlice.unity`
- `Assets/_Project/Prefabs/Enemies/GreyboxEnemy.prefab`
- `Assets/_Project/Prefabs/Progression/GreyboxExperiencePickup.prefab`
- Greybox materials under `Assets/_Project/Art/Materials/`
- An `Enemy` physics layer at layer index 8, provided that slot is unused.
- A build-settings entry for the generated scene.

## Expected first-pass behaviour

- The player capsule moves using WASD/arrow keys in the Editor or the on-screen left joystick.
- The camera follows the player.
- Enemies spawn in escalating waves and pursue the player.
- The weapon automatically damages enemies in range.
- Enemies attack the player at close range.
- Defeated enemies drop XP pickups.
- Collecting XP advances the run level; the HUD displays health, level, XP, wave, and remaining enemies.
- Player death stops movement and wave spawning and displays a run-ended message.

## Validation checklist

- [ ] Unity Console has no compile errors after importing the new scripts.
- [ ] The menu command completes without exceptions.
- [ ] The scene opens and has a Main Camera, Player, Arena Wave Director, Gameplay HUD, and EventSystem.
- [ ] WASD/arrow movement works in Play Mode.
- [ ] Touch joystick responds in a device build or Unity touch simulation.
- [ ] Enemy wave starts and enemies approach the player.
- [ ] Auto-target weapon reduces enemy health and enemies can die.
- [ ] Enemy death creates an XP pickup.
- [ ] Walking into an XP pickup increases XP and can trigger a level-up.
- [ ] Enemy attacks reduce player health; player death ends the run.

## Known limitations

- The generated art is greybox only. Do not treat it as final art or silently ship it.
- The current level-up system records level changes but does not yet present upgrade choices.
- The current weapon is damage-only; projectile, muzzle flash, hit feedback, and weapon variants are not yet implemented.
- The wave loop uses direct radial spawning and does not yet implement spawn-point obstruction checks or boss waves.
- The Editor generator has been committed but cannot be executed or validated through GitHub alone. Run it in the local Unity Editor and report any Console errors verbatim.

## Asset replacement rule

Once the gameplay integration passes, import only approved **free Unity Asset Store** character, enemy, and arena assets. Keep imported packages under `Assets/ThirdParty/FreeAssetStoreAssets/` where their package structure allows, and update `docs/ASSET_REGISTER.md`. Replace proxy child renderers/prefab visuals while preserving the root gameplay components, colliders, layer assignments, and serialized references.