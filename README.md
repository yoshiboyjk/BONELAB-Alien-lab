# BONELAB Alien Lab — Omnitrix

Patch 6 MelonLoader mod targeting .NET 6, MelonLoader 0.6.6, and BoneLib 3.2.2.

## Current implementation milestone

The current source includes:
- Persistent storage for ten avatar slots in MelonLoader's UserData directory.
- BoneMenu setup actions to save the currently equipped avatar into each slot.
- Previous/next slot selection and a command to transform into the selected saved avatar using BONELAB's avatar crate/AssetWarehouse path.

BoneMenu is currently the setup and first-test interface. The physical wrist-mounted Omnitrix, rotating dial interaction, hand-slap impact detection, and transformation visual/audio polish are not implemented yet. This build must pass GitHub Actions compilation and then be tested in BONELAB before it can be called working.

## Build and install

GitHub Actions builds on pushes to `main` and on pull requests. Open **Actions → Build Omnitrix → latest run → Artifacts** to download `Omnitrix.dll`.

Place the DLL in BONELAB's `Mods` folder (not `Plugins`). The build targets Patch 6 using `Bonelab.GameLibs.Steam 6.0.0`.


Build fix: qualified the BONELAB avatar type in the BoneLib avatar-switch hook to avoid the UnityEngine.Avatar name collision.
