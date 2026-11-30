# BONELAB Alien Lab — Omnitrix

Patch 6 MelonLoader mod targeting .NET 6, MelonLoader 0.6.6, and BoneLib 3.2.2.

## Current implementation milestone

The current source includes persistent storage for ten avatar slots in MelonLoader's UserData directory. BoneMenu is intentionally limited to ten setup actions: save the currently equipped avatar into a selected slot.

The physical wrist-mounted Omnitrix, Classic and Omniverse skins, rotating dial interaction, hand-slap impact detection, and transformation visual/audio effects are not implemented yet. The slot-saving prototype must pass GitHub Actions compilation and then be tested in BONELAB before it can be called working.

## Build and install

GitHub Actions builds on pushes to `main` and on pull requests. Open **Actions → Build Omnitrix → latest run → Artifacts** to download `Omnitrix.dll`.

Place the DLL in BONELAB's `Mods` folder (not `Plugins`). The build targets Patch 6 using `Bonelab.GameLibs.Steam 6.0.0`.
