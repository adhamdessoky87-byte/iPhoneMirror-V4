# iPhoneMirror V4

This repository is the integration workspace for the requested V4 application.

## Current baseline

- `ui/KeyMappingStudio-V2-base.html` preserves the earlier Arabic layout editor, PUBG preset, editable controls, and local import/export behavior.
- The editor is a UI baseline only. It does **not** send input to iPadOS or mirror a live device.
- The intended native base is the upstream iPhoneMirror project: https://github.com/RayrenSX/iPhoneMirror (GPL-3.0).
- The upstream v1.8.5-pre7 documentation describes keyboard mapping through the existing reverse-control path and its USB/Wi-Fi touch bridge. It also states that Bluetooth mode does not run touch key mappings.

## Build status

No V4 installer is published by this commit. A Windows x64 build requires the upstream native/C++ and .NET 10 toolchain plus the packaged input bridge. A source checkout and UI files alone are not a complete installer.

## Planned integration boundary

1. Keep the upstream device sessions, mirroring pipeline, reverse-control sessions, and touch bridge as the native foundation.
2. Integrate the PUBG/custom layout editor as a front-end to the existing key-mapping execution path, not as a second input engine.
3. Preserve device/session generation checks and independent touch-contact release behavior.
4. Package a self-contained Windows x64 installer; Python should not be a user prerequisite.
5. Validate USB and Wi-Fi touch control on a real iPad before calling the build complete.

See [integration status](docs/INTEGRATION_STATUS.md).

## Native V4 integration work

- `integration/V4LayoutProfileAdapter.cs` is the first native integration layer. It converts named V4 layout profiles into the upstream `KeyboardMappingSettings` model and back, preserving physical-key identity (virtual key, scan code, extended flag), action type, normalized touch coordinates, and gesture timing.
- The adapter validates schema version, duplicate physical keys, coordinate ranges, action constraints, and profile size before conversion.
- The Windows workflow stages this adapter into the pinned upstream app source before building, so the native compiler checks it as part of the application build.
- This adapter is a foundation, not yet a connected screen in the WPF UI. The next integration step is wiring profile selection/import/export to the existing native mapping window and settings store. The HTML editor remains a reference UI and is not yet the live app shell.
