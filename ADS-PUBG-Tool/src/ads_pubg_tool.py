import os
import sys
import json
import shutil
import platform
import subprocess
from pathlib import Path
from datetime import datetime
import tkinter as tk
from tkinter import ttk, messagebox, filedialog

APP_NAME = "ADS PUBG Tool"
TARGET_VERSION = "7.0.19.05"

def candidate_roots():
    env = os.environ
    roots = [
        Path(env.get("ProgramFiles", r"C:\Program Files")) / "TxGameAssistant",
        Path(env.get("ProgramFiles(x86)", r"C:\Program Files (x86)")) / "TxGameAssistant",
        Path(env.get("ProgramData", r"C:\ProgramData")) / "Tencent",
        Path(env.get("APPDATA", "")) / "Tencent",
        Path(env.get("LOCALAPPDATA", "")) / "Tencent",
        Path(env.get("USERPROFILE", "")) / "AppData/Local/Tencent",
    ]
    return list(dict.fromkeys(p for p in roots if str(p) and p.exists()))

def run_powershell(command):
    try:
        p = subprocess.run(["powershell", "-NoProfile", "-ExecutionPolicy", "Bypass", "-Command", command],
                           capture_output=True, text=True, timeout=12)
        return p.stdout.strip() or p.stderr.strip()
    except Exception as exc:
        return f"Unavailable: {exc}"

def display_info():
    cmd = "Get-CimInstance Win32_VideoController | Select-Object -First 1 Name,CurrentHorizontalResolution,CurrentVerticalResolution,CurrentRefreshRate | ConvertTo-Json -Compress"
    raw = run_powershell(cmd)
    try:
        return json.loads(raw) if raw else {"status": "No display data"}
    except Exception:
        return {"raw": raw}

def process_info():
    try:
        import psutil
        found = []
        terms = ("gameloop", "aow", "txgame", "androidemulator")
        for proc in psutil.process_iter(["pid", "name", "exe"]):
            try:
                name = (proc.info.get("name") or "").lower()
                if any(term in name for term in terms):
                    found.append({key: proc.info.get(key) for key in ("pid", "name", "exe")})
            except (psutil.NoSuchProcess, psutil.AccessDenied):
                pass
        return found
    except Exception:
        return [{"status": "Install requirements.txt to enable process detection"}]

def config_candidates(roots):
    found = []
    allowed = {".ini", ".xml", ".json", ".cfg", ".conf"}
    skip = {"cache", "shadercache", "logs", "crash"}
    for root in roots:
        for current, dirs, names in os.walk(root):
            dirs[:] = [d for d in dirs if d.lower() not in skip]
            for name in names:
                path = Path(current) / name
                if path.suffix.lower() in allowed:
                    try:
                        if path.stat().st_size <= 8 * 1024 * 1024:
                            found.append(path)
                    except OSError:
                        pass
            if len(found) >= 500:
                return found
    return found

class App:
    def __init__(self, root):
        self.root = root
        self.root.title(f"{APP_NAME} | GameLoop {TARGET_VERSION}")
        self.root.geometry("900x650")
        self.root.minsize(760, 540)
        self.roots = candidate_roots()
        self.configs = []
        self.build()
        self.scan()

    def build(self):
        style = ttk.Style()
        try:
            style.theme_use("clam")
        except Exception:
            pass
        outer = ttk.Frame(self.root, padding=16)
        outer.pack(fill="both", expand=True)
        ttk.Label(outer, text=APP_NAME, font=("Segoe UI", 20, "bold")).pack(anchor="w")
        ttk.Label(outer, text=f"Diagnostic build • Target GameLoop {TARGET_VERSION} • Read-only scan",
                  foreground="#777").pack(anchor="w", pady=(0, 12))
        bar = ttk.Frame(outer)
        bar.pack(fill="x", pady=(0, 10))
        ttk.Button(bar, text="Rescan", command=self.scan).pack(side="left")
        ttk.Button(bar, text="Backup discovered configs", command=self.backup).pack(side="left", padx=8)
        ttk.Button(bar, text="Export report", command=self.export).pack(side="left")
        self.status = ttk.Label(bar, text="Ready")
        self.status.pack(side="right")
        self.text = tk.Text(outer, wrap="word", font=("Consolas", 10), height=28)
        self.text.pack(fill="both", expand=True)
        self.text.configure(state="disabled")
        ttk.Label(outer, text="Safety: no game files are modified; no anti-cheat or protected files are touched.",
                  foreground="#777").pack(anchor="w", pady=(10, 0))

    def write(self, value):
        self.text.configure(state="normal")
        self.text.delete("1.0", "end")
        self.text.insert("1.0", value)
        self.text.configure(state="disabled")

    def scan(self):
        self.status.config(text="Scanning…")
        self.root.update_idletasks()
        self.roots = candidate_roots()
        self.configs = config_candidates(self.roots)
        display = display_info()
        processes = process_info()
        self.report = {
            "app": APP_NAME, "target_gameloop_version": TARGET_VERSION,
            "created_local": datetime.now().astimezone().isoformat(),
            "windows": platform.platform(), "python": sys.version,
            "candidate_roots": [str(path) for path in self.roots],
            "display": display, "gameloop_processes": processes,
            "config_candidates": [str(path) for path in self.configs],
        }
        lines = [
            f"{APP_NAME} — Diagnostic report",
            f"Target version: {TARGET_VERSION}",
            f"Time: {self.report['created_local']}",
            f"Windows: {self.report['windows']}",
            "",
            "DISPLAY (Windows-reported; not proof of in-game render resolution):",
            json.dumps(display, ensure_ascii=False, indent=2),
            "",
            "GAMELOOP-RELATED PROCESSES:",
            json.dumps(processes, ensure_ascii=False, indent=2),
            "",
            "DETECTED INSTALL/DATA ROOTS:",
            *(f"  - {path}" for path in self.roots),
            "",
            f"CONFIG CANDIDATES ({len(self.configs)}):",
            *(f"  - {path}" for path in self.configs[:200]),
            "",
            "NEXT STEP: inspect this report and backup before implementing version-specific setting changes."
        ]
        self.write("\n".join(lines))
        self.status.config(text=f"Found {len(self.configs)} candidate config files")

    def backup(self):
        if not self.configs:
            messagebox.showinfo(APP_NAME, "No configuration files were found in the common GameLoop folders.")
            return
        stamp = datetime.now().strftime("%Y%m%d_%H%M%S")
        dest = Path.home() / "Documents" / f"ADS_PUBG_Tool_Backup_{stamp}"
        copied, errors = 0, []
        for src in self.configs:
            try:
                rel = src.relative_to(src.anchor)
                target = dest / rel
                target.parent.mkdir(parents=True, exist_ok=True)
                shutil.copy2(src, target)
                copied += 1
            except Exception as exc:
                errors.append(f"{src}: {exc}")
        (dest / "backup_manifest.json").write_text(json.dumps({
            "created": datetime.now().astimezone().isoformat(),
            "target_version": TARGET_VERSION, "copied": copied, "errors": errors
        }, indent=2), encoding="utf-8")
        messagebox.showinfo(APP_NAME, f"Backup complete: {copied} files\n{dest}\nErrors: {len(errors)}")

    def export(self):
        path = filedialog.asksaveasfilename(
            title="Save diagnostic report", defaultextension=".json",
            initialfile="ADS_PUBG_Tool_Diagnostic.json",
            filetypes=[("JSON report", "*.json"), ("Text", "*.txt")]
        )
        if not path:
            return
        Path(path).write_text(json.dumps(self.report, ensure_ascii=False, indent=2), encoding="utf-8")
        messagebox.showinfo(APP_NAME, "Diagnostic report saved.")

if __name__ == "__main__":
    root = tk.Tk()
    App(root)
    root.mainloop()
