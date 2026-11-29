# BONELAB Alien Lab — Omnitrix

Patch 6 MelonLoader code-mod project. Target: .NET 6 / MelonLoader 0.6.6+.

## Current status

This first bootstrap establishes a real MelonLoader assembly and persistent ten-slot data storage. It is **not yet the complete Omnitrix**: avatar-menu assignment, BoneLib integration, avatar switching, wrist UI, input handling, and transformation effects still require implementation and in-game testing.

## Build

GitHub Actions builds on pushes to `main` and on pull requests. Open **Actions → Build Omnitrix → latest run → Artifacts** to download `Omnitrix.dll`.

Install the DLL in the BONELAB game's `Mods` folder (not `Plugins`). The Patch 6 game libraries are provided by the `Bonelab.GameLibs.Steam 6.0.0` NuGet package.

## Slot data

The bootstrap reserves ten slots and stores avatar barcodes in:
`%LOCALAPPDATA%/BONELAB/UserData/Omnitrix/slots.json`

No avatar barcode is populated until the avatar menu integration is implemented.
