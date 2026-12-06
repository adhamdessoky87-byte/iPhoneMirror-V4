# V4 native integration map

Pinned upstream base: `RayrenSX/iPhoneMirror@v1.8.5-pre7`
Upstream license: GPL-3.0-only (retain notices and provide corresponding source for distributed derivatives).

## Existing native components to preserve

| Responsibility | Existing source |
|---|---|
| WPF application shell | `src/App/MainWindow.xaml`, `src/App/MainWindow.xaml.cs` |
| Keyboard mapping settings model and validation | `src/App/Services/KeyboardMapping.cs` |
| Physical key capture / mapping editor | `src/App/Windows/KeyboardMappingWindow.xaml(.cs)`, `KeyboardMappingEditorWindow.xaml(.cs)` |
| Keyboard mapping orchestration and hook lifecycle | `src/App/MainWindow.KeyboardMapping.cs` |
| Mapping gesture execution | `src/App/Services/KeyboardMappingExecutor.cs` |
| Device/session-safe touch route | `src/App/ViewModels/MainViewModel.KeyboardMapping.cs` |
| Direct keyboard and shortcut routing | `src/App/Services/KeyboardInputRouter.cs`, `src/App/MainWindow.KeyboardRouting.cs` |
| USB and wireless touch bridge | `src/App/Services/DirectUsbInputBridge*.cs`, `src/App/Services/UsbTouchBridgeHost.cs` |
| Windows x64 app build | `build.ps1` |
| Windows x64 Setup packaging | `scripts/build_installer.ps1` |

## Two different input paths

1. **Direct keyboard route** forwards physical keyboard input through the selected device's active reverse-control session. This is the path to preserve for native keyboard compatibility and existing working W/A/S/D or number-key behavior.
2. **Touch mapping route** converts a physical key into a tap, long press, double tap, swipe, or hold-until-release at a calibrated screen coordinate. It is useful for games whose controls are touch-only.

Do not convert a direct keyboard binding into a fixed screen tap. WASD movement commonly requires a directional/analog control surface; a static tap point is not an equivalent implementation. Coordinates must be selected against the live iPad preview, not guessed from a generic screen size.

## Transport limits verified in upstream documentation

- Keyboard touch mappings use the USB or wireless touch-control route.
- Bluetooth HID remains a separate keyboard/mouse transport and does not execute the touch-mapping executor.
- The native touch route captures the target device, control session, router generation, and bridge generation; stale actions must not be redirected to a newly selected device.
- Touch gestures share the five-contact budget with mouse/touch input. Each active gesture needs an independent contact ID and reliable release.
- The application project is self-contained for Windows x64 publishing, but building the bridge and full release has build-time toolchain dependencies. Python 3.13 is used by the build pipeline; it is not a user-side runtime requirement of a correctly packaged installer.

## V4 integration sequence

1. Keep the upstream native session, preview, direct-keyboard route, touch executor, and bridge intact.
2. Add the V4 PUBG/custom-layout UX as a front-end to the existing mapping settings and editor; do not create a parallel global keyboard hook or touch protocol.
3. Add explicit layout/profile persistence and migration while preserving existing user settings.
4. Use live preview calibration for touch-only actions. Preserve direct keyboard bindings as direct bindings.
5. Build with the upstream Windows x64 pipeline and run the mapping/router/transport regression suites.
6. Test the resulting installer on a real iPad over USB and Wi-Fi. Verify the user's actual W/A/S/D and number-key bindings before claiming compatibility.
7. Measure capture resolution, rendered frame rate, and latency independently. Do not infer 2K/60 FPS from a UI setting or monitor resolution.

## Current repository state

This repository currently contains the V2 HTML editor as a visual/reference baseline and the integration documentation. It does not yet contain the upstream native source tree or a completed native V4 merge. The HTML editor does not inject input into iPadOS.