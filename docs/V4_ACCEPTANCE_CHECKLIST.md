# V4 acceptance checklist

This is the release gate. A check is complete only when its evidence is recorded against the exact commit and installer tested.

## Source and build
- [ ] Pin upstream source tag and preserve GPL-3.0-only notices.
- [ ] Merge V4 UI into the native WPF application; no separate HTML-only shell.
- [ ] Preserve self-contained Windows x64 packaging; end users must not install Python.
- [ ] Build Setup.exe in a clean Windows x64 GitHub Actions runner.
- [ ] Record build logs, test results, artifact SHA-256, and source commit.

## Input
- [ ] Existing direct keyboard path still sends the known-good W/A/S/D and number-key behavior.
- [ ] Touch mapping editor can capture physical keys and calibrate positions on the live preview.
- [ ] PUBG preset does not replace direct keyboard actions with guessed tap coordinates.
- [ ] Custom layouts can be created, renamed, saved, reloaded, exported, and imported.
- [ ] Hold/release and simultaneous contacts release independently.
- [ ] Switching or disconnecting a device cancels pending input without sending it to another device.
- [ ] USB touch mapping works on the target iPad.
- [ ] Wireless touch mapping works on the target iPad.
- [ ] Bluetooth is clearly identified as a separate transport; do not claim touch mappings work over Bluetooth.

## Video
- [ ] HDMI capture card is detected and its live preview is displayed.
- [ ] Requested resolution is actually negotiated and reported by the capture device.
- [ ] Sustained rendered frame rate is measured over a documented interval.
- [ ] Recording produces a playable file with synchronized audio where supported.
- [ ] Latency is measured end-to-end; do not substitute the configured FPS for measured performance.

## Real-device sign-off
Record iPad model, iPadOS version, connection type, game/control layout version, test commit, and test date. A build passing unit tests is not a substitute for this sign-off.

| Test | Expected result | Evidence |
|---|---|---|
| W/A/S/D | Same behavior as known-good original build | Pending real-device test |
| Key 1 | Same behavior as known-good original build | Pending real-device test |
| Mouse aim / click | Correct route and independent release | Pending real-device test |
| PUBG preset | Correct positions on the user's actual game layout | Pending calibration |
| USB / Wi-Fi | Stable control session and clean disconnect | Pending real-device test |
| 2K capture | Actual negotiated 2560×1440 or supported mode | Pending capture-card test |
| 60 FPS | Sustained measured 60 frames/second | Pending capture-card test |

No item is marked passed in this initial checklist.