# ADS PUBG Tool v0.1 — GameLoop 7.0.19.05

This first build is a read-only diagnostic and backup foundation for GameLoop.
It does not claim to unlock unsupported 2K/4K or 144/240 FPS options.

## Included
- Detects common GameLoop installation and data folders.
- Detects running GameLoop-related processes.
- Reports Windows display resolution and refresh rate.
- Scans known GameLoop data folders for likely configuration files.
- Creates timestamped backups of discovered configuration files.
- Exports a diagnostic report.

## Run
1. Install Python 3.10+ on Windows.
2. Install dependencies: `py -3 -m pip install -r requirements.txt`.
3. Run `run.bat`.

No administrator access is required for the initial scan.

## Important
2K/4K and FPS options are not presented as working toggles. GameLoop may expose an option without the PUBG rendering pipeline actually supporting it. Changes require local verification.
