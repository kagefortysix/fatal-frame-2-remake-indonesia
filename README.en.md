<p align="left">
  <a href="README.md"><img src="https://img.shields.io/badge/Bahasa%20Indonesia-Read-2b2b33?style=for-the-badge" alt="Bahasa Indonesia"></a>
  <a href="README.en.md"><img src="https://img.shields.io/badge/English-Active-9e2228?style=for-the-badge" alt="English"></a>
</p>

# FATAL FRAME II: Crimson Butterfly REMAKE — Indonesian Translation Mod

A complete **Indonesian (Bahasa Indonesia)** translation mod for **FATAL FRAME II: Crimson Butterfly REMAKE** (PC / Steam — compatible with game version **v1.04** / `data_svn 18127`).

> **Note:** This translation was created with the assistance of **AI (LLM)** using a dedicated terminology glossary and automated validation for all in-game tags, button icons, placeholders, and dialogue page breaks. Some lines or dialogue nuances may not have been tested in every scene — feedback, corrections, and Pull Requests from the community are very welcome!

## Features & Coverage
- **5,954 text entries** (100% of active in-game text) translated into Indonesian:
  - **Story & Dialogue**: Event/cutscene subtitles (`EVENT`), chapters (`CHAPTER`), character profiles (`CHARACTER`), all documents/notes/tomes (`FILE`), movie titles (`MOVIE_TITLE`), puzzles (`PUZZLE`), and hints (`HINT`).
  - **UI & Gameplay**: Menus (`MENU`), items & charms (`ITEM`), system text & director's notes (`SYSTEM`), map locations (`MAP`), glossary/dictionary (`DICTIONARY`), HUD/button captions (`CAPTION`), notices (`NOTICE`), tutorials (`TUTORIAL`), play records (`PLAY_RECORD`), trophies/achievements (`TROPHY`), and PC system messages (`PC`).
- **Automated validation (0 errors)**: All color tags, button prompts, format placeholders (`{}`, `%ls`, `[[ID]]`), and dialogue breaks (`#`) are preserved intact.

## Installation

### Option 1: Standalone `.exe` Installer (Recommended)
1. Download `FF2R-BahasaIndonesia-Installer-vX.X.X.exe` from the [**Releases**](https://github.com/kagefortysix/fatal-frame-2-remake-indonesia/releases/latest) page.
2. Run the `.exe` — it automatically detects your game folder (default Steam path: `C:\Program Files (x86)\Steam\steamapps\common\FatalFrameII`, or select it manually via **Browse**).
3. Click **Pasang Mod**. The installer automatically backs up your original files (`.bak_orig`) before installing.
4. To restore the original English files at any time, open the installer again and click **Uninstall**.

### Option 2: Manual Copy-Paste (via ZIP)
1. Download `FF2R-BahasaIndonesia-Manual-vX.X.X.zip` from the **Releases** page.
2. **Back up** these two original files in your game installation directory first:
   - `archive\archive_06.lnk`
   - `archive\load_inf_06.bin`
3. Extract the `archive` folder from the ZIP into your main game directory (overwrite when prompted).
4. Launch the game and ensure the text language is set to **English** (the mod replaces the English language slot).

### Option 3: Build & Install from Source (Python + C# Installer)
1. Make sure Python 3.10+ is installed.
2. Run the following commands (replace the path with your game directory):
   ```powershell
   python ff2r_tool.py --game-dir "YOUR_GAME_FOLDER" extract
   python ff2r_tool.py --game-dir "YOUR_GAME_FOLDER" validate
   python ff2r_tool.py --game-dir "YOUR_GAME_FOLDER" build
   python ff2r_tool.py --game-dir "YOUR_GAME_FOLDER" install
   ```
3. To restore the original English files:
   ```powershell
   python ff2r_tool.py --game-dir "YOUR_GAME_FOLDER" uninstall
   ```
4. To compile the standalone Windows installer (`.exe`) using **Inno Setup 6**:
   ```powershell
   ISCC.exe installer\ff2r_id_setup.iss
   ```

## Contributing & Improving Translations
- All translated strings are stored in plain JSON at [`translations/v104_id.json`](translations/v104_id.json), following the terminology reference in [`glossary.md`](glossary.md).
- For quick overrides, you can also add entries to `translations/fixes.json` using the format `{"CATEGORY:INDEX": "Updated text"}`.
- After editing, run `python ff2r_tool.py validate` to verify that all control tags and placeholders remain intact before opening a Pull Request or rebuilding.

## VirusTotal Note (False Positive)
The `.exe` installer is built with **Inno Setup 6** and is **100% open-source** (source script available at [`installer/ff2r_id_setup.iss`](installer/ff2r_id_setup.iss)). Because the executable is unsigned (no paid Code Signing certificate) and bundles the compressed `archive_06.lnk` game archive, a few minor AI-based heuristic scanners on VirusTotal may report a false positive, while **Microsoft Defender** and all major antivirus engines report it as clean. If you prefer not to run any `.exe`, you can use the **Manual ZIP (`FF2R-BahasaIndonesia-Manual-vX.X.X.zip`)**, which contains no executables at all.

## Disclaimer
This project is a free, non-commercial fan translation mod and is not affiliated with KOEI TECMO GAMES. All game copyrights and original assets belong to their respective owners.
