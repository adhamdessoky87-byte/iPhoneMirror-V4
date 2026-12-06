# V4 integration status

## Verified from upstream v1.8.5-pre7

- The upstream repository is public and licensed GPL-3.0.
- Its keyboard-mapping guide describes physical-key capture, tap/long-press/hold/double-tap/swipe actions, coordinate picking on the device preview, and persisted mappings.
- The documented input route is the existing Windows keyboard hook → mapping executor → current device-control session/router → USB touch bridge.
- The guide explicitly limits mapping to USB and wireless touch-control modes; Bluetooth HID does not execute those touch mappings.
- The release notes describe the v1.8.5-pre7 Windows x64 Setup installer.

## Files added in this initial V4 integration commit

- The earlier V2 Arabic PUBG layout editor is preserved as a UI reference.
- It supports a PUBG default layout, multiple editable layouts, draggable controls, and local JSON import/export.
- Its own UI clearly marks live mirroring and real iPad input as unavailable.

## Not implemented or validated yet

- Native integration of the layout editor with the upstream reverse-control session.
- Live iPad screen integration in this V4 UI.
- Full V4 installer build.
- Real-device tests for W movement, the 1 key action, mouse aiming, multi-touch, USB/Wi-Fi, 2K capture, or 60 FPS.

Do not distribute this repository snapshot as a finished application.