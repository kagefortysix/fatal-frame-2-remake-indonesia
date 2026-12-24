#![cfg_attr(not(debug_assertions), windows_subsystem = "windows")]

use eframe::egui;
use sha2::{Digest, Sha256};
use std::fs;
use std::io::{self, Read};
use std::path::{Path, PathBuf};
use std::sync::{Arc, Mutex};
use std::thread;
use winreg::enums::*;
use winreg::RegKey;

const MOD_VERSION: &str = "v1.0.0";
const REPO_URL: &str = "https://github.com/kagefortysix/fatal-frame-2-remake-indonesia";
const DEFAULT_GAME_PATH: &str = r"C:\Program Files (x86)\Steam\steamapps\common\FatalFrameII";
const MOD_LNK_SHA256: &str = "1d1c86a009b50de89dd0f29eb04956d688c06eabd265497c0533adc555333397";
const EXPECTED_ENTRIES: u64 = 220;

static POSTER_BYTES: &[u8] = include_bytes!("../../installer/assets/poster.jpg");
static PAYLOAD_ZIP: &[u8] = include_bytes!("../../installer/assets/mod_payload.zip");

#[derive(Clone, Debug)]
struct WorkState {
    busy: bool,
    progress: f32,
    message: String,
    last_error: Option<String>,
    needs_refresh: bool,
}

struct InstallerApp {
    game_dir: String,
    poster_tex: Option<egui::TextureHandle>,
    valid_game: bool,
    version_mismatch: bool,
    detected_entries: u64,
    is_installed: bool,
    has_backup: bool,
    confirm_uninstall: bool,
    work: Arc<Mutex<WorkState>>,
}

impl InstallerApp {
    fn new(cc: &eframe::CreationContext<'_>) -> Self {
        // Configure dark obsidian/crimson visual theme
        let mut visuals = egui::Visuals::dark();
        visuals.panel_fill = egui::Color32::from_rgb(20, 20, 23);
        visuals.window_fill = egui::Color32::from_rgb(20, 20, 23);
        visuals.extreme_bg_color = egui::Color32::from_rgb(14, 14, 17);
        visuals.widgets.noninteractive.bg_fill = egui::Color32::from_rgb(20, 20, 23);
        visuals.widgets.noninteractive.fg_stroke =
            egui::Stroke::new(1.0, egui::Color32::from_rgb(218, 218, 224));
        visuals.widgets.inactive.bg_fill = egui::Color32::from_rgb(31, 31, 36);
        visuals.widgets.inactive.weak_bg_fill = egui::Color32::from_rgb(31, 31, 36);
        visuals.widgets.inactive.bg_stroke =
            egui::Stroke::new(1.0, egui::Color32::from_rgb(54, 54, 62));
        visuals.widgets.hovered.bg_fill = egui::Color32::from_rgb(42, 42, 49);
        visuals.widgets.hovered.bg_stroke =
            egui::Stroke::new(1.0, egui::Color32::from_rgb(76, 76, 86));
        visuals.widgets.active.bg_fill = egui::Color32::from_rgb(26, 26, 31);
        cc.egui_ctx.set_visuals(visuals);

        // Decode embedded poster JPEG
        let poster_tex = image::load_from_memory(POSTER_BYTES).ok().map(|img| {
            let rgba = img.to_rgba8();
            let size = [rgba.width() as usize, rgba.height() as usize];
            let color_img = egui::ColorImage::from_rgba_unmultiplied(size, rgba.as_raw());
            cc.egui_ctx
                .load_texture("poster", color_img, egui::TextureOptions::LINEAR)
        });

        let detected = detect_game_dir().unwrap_or_else(|| DEFAULT_GAME_PATH.to_string());
        let mut app = Self {
            game_dir: detected,
            poster_tex,
            valid_game: false,
            version_mismatch: false,
            detected_entries: 0,
            is_installed: false,
            has_backup: false,
            confirm_uninstall: false,
            work: Arc::new(Mutex::new(WorkState {
                busy: false,
                progress: 0.0,
                message: "Siap memasang mod.".to_string(),
                last_error: None,
                needs_refresh: false,
            })),
        };
        app.refresh_state();
        app
    }

    fn refresh_state(&mut self) {
        let dir = PathBuf::from(self.game_dir.trim());
        self.valid_game = is_valid_game_dir(&dir);
        self.version_mismatch = false;
        self.detected_entries = 0;
        self.is_installed = false;
        self.has_backup = false;
        self.confirm_uninstall = false;

        if !self.valid_game {
            if let Ok(mut w) = self.work.lock() {
                if !w.busy {
                    w.progress = 0.0;
                    w.message = "Menunggu folder game yang valid.".to_string();
                }
            }
            return;
        }

        let lnk = dir.join("archive").join("archive_06.lnk");
        let bak_lnk = dir.join("archive").join("archive_06.lnk.bak_orig");
        let bak_li = dir.join("archive").join("load_inf_06.bin.bak_orig");
        self.has_backup = bak_lnk.is_file() && bak_li.is_file();

        let cnt = read_lnk_entry_count(&lnk).unwrap_or(0);
        self.detected_entries = cnt;
        if cnt != EXPECTED_ENTRIES {
            self.version_mismatch = true;
            if let Ok(mut w) = self.work.lock() {
                if !w.busy {
                    w.progress = 0.0;
                    w.message = "Update game ke versi v1.04 terlebih dahulu.".to_string();
                }
            }
            return;
        }

        if let Ok(hash) = compute_sha256(&lnk) {
            self.is_installed = hash.eq_ignore_ascii_case(MOD_LNK_SHA256);
        }

        if let Ok(mut w) = self.work.lock() {
            if !w.busy && w.progress == 0.0 {
                w.message = if self.is_installed {
                    "Mod sudah terpasang di folder ini.".to_string()
                } else {
                    "Siap memasang mod Bahasa Indonesia.".to_string()
                };
            }
        }
    }

    fn start_install(&self, ctx: egui::Context) {
        let dir = PathBuf::from(self.game_dir.trim());
        let work = Arc::clone(&self.work);
        {
            let mut w = work.lock().unwrap();
            w.busy = true;
            w.progress = 0.1;
            w.message = "Memeriksa dan membuat backup file asli...".to_string();
            w.last_error = None;
        }
        ctx.request_repaint();

        thread::spawn(move || {
            let res = run_install(&dir, &work, &ctx);
            let mut w = work.lock().unwrap();
            w.busy = false;
            match res {
                Ok(()) => {
                    w.progress = 1.0;
                    w.message = "Selesai. Mod Bahasa Indonesia berhasil dipasang.".to_string();
                    w.needs_refresh = true;
                }
                Err(err) => {
                    w.progress = 0.0;
                    w.message = "Gagal memasang mod.".to_string();
                    w.last_error = Some(err);
                    w.needs_refresh = true;
                }
            }
            ctx.request_repaint();
        });
    }

    fn start_uninstall(&self, ctx: egui::Context) {
        let dir = PathBuf::from(self.game_dir.trim());
        let work = Arc::clone(&self.work);
        {
            let mut w = work.lock().unwrap();
            w.busy = true;
            w.progress = 0.2;
            w.message = "Mengembalikan file asli dari backup...".to_string();
            w.last_error = None;
        }
        ctx.request_repaint();

        thread::spawn(move || {
            let res = run_uninstall(&dir, &work, &ctx);
            let mut w = work.lock().unwrap();
            w.busy = false;
            match res {
                Ok(()) => {
                    w.progress = 1.0;
                    w.message = "Selesai. File asli game berhasil dikembalikan.".to_string();
                    w.needs_refresh = true;
                }
                Err(err) => {
                    w.progress = 0.0;
                    w.message = "Gagal mengembalikan file asli.".to_string();
                    w.last_error = Some(err);
                    w.needs_refresh = true;
                }
            }
            ctx.request_repaint();
        });
    }
}

impl eframe::App for InstallerApp {
    fn update(&mut self, ctx: &egui::Context, _frame: &mut eframe::Frame) {
        let work_snapshot = {
            let mut w = self.work.lock().unwrap();
            let need = w.needs_refresh;
            w.needs_refresh = false;
            (w.clone(), need)
        };
        if work_snapshot.1 {
            self.refresh_state();
        }
        let work = work_snapshot.0;

        // Left Poster Panel (exact 214 x 380)
        egui::SidePanel::left("poster_panel")
            .exact_width(214.0)
            .resizable(false)
            .frame(egui::Frame::NONE.fill(egui::Color32::from_rgb(16, 14, 17)))
            .show(ctx, |ui| {
                let rect = ui.max_rect();
                if let Some(tex) = &self.poster_tex {
                    let img_size = tex.size_vec2();
                    let panel_ratio = rect.width() / rect.height();
                    let img_ratio = img_size.x / img_size.y;
                    let uv = if img_ratio > panel_ratio {
                        let visible = panel_ratio / img_ratio;
                        let margin = (1.0 - visible) * 0.5;
                        egui::Rect::from_min_max(
                            egui::pos2(margin, 0.0),
                            egui::pos2(1.0 - margin, 1.0),
                        )
                    } else {
                        let visible = img_ratio / panel_ratio;
                        let margin = (1.0 - visible) * 0.5;
                        egui::Rect::from_min_max(
                            egui::pos2(0.0, margin),
                            egui::pos2(1.0, 1.0 - margin),
                        )
                    };
                    ui.painter()
                        .image(tex.id(), rect, uv, egui::Color32::WHITE);
                }
                // Crisp 1px right hairline
                ui.painter().line_segment(
                    [rect.right_top(), rect.right_bottom()],
                    egui::Stroke::new(1.0, egui::Color32::from_rgb(38, 38, 44)),
                );
            });

        // Right Main Panel
        egui::CentralPanel::default()
            .frame(
                egui::Frame::NONE
                    .fill(egui::Color32::from_rgb(20, 20, 23))
                    .inner_margin(egui::Margin::symmetric(22, 22)),
            )
            .show(ctx, |ui| {
                // Header
                ui.label(
                    egui::RichText::new("Untuk Game Versi v1.04")
                        .size(16.0)
                        .strong()
                        .color(egui::Color32::from_rgb(240, 240, 244)),
                );
                ui.add_space(2.0);
                ui.label(
                    egui::RichText::new("Backup otomatis")
                        .size(12.0)
                        .color(egui::Color32::from_rgb(142, 142, 152)),
                );

                ui.add_space(22.0);

                // Folder Picker
                ui.label(
                    egui::RichText::new("Lokasi Folder Game")
                        .size(12.0)
                        .color(egui::Color32::from_rgb(182, 182, 192)),
                );
                ui.add_space(5.0);

                ui.horizontal(|ui| {
                    let browse_w = 76.0;
                    let input_w = (ui.available_width() - browse_w - 8.0).max(120.0);
                    let resp = ui.add_enabled(
                        !work.busy,
                        egui::TextEdit::singleline(&mut self.game_dir)
                            .desired_width(input_w)
                            .margin(egui::Margin::symmetric(8, 6)),
                    );
                    if resp.changed() {
                        if let Ok(mut w) = self.work.lock() {
                            w.progress = 0.0;
                            w.last_error = None;
                        }
                        self.refresh_state();
                    }

                    let browse_btn = egui::Button::new(
                        egui::RichText::new("Browse")
                            .size(12.0)
                            .color(egui::Color32::from_rgb(228, 228, 234)),
                    )
                    .min_size(egui::vec2(browse_w, 28.0))
                    .corner_radius(3.0);

                    if ui.add_enabled(!work.busy, browse_btn).clicked() {
                        let mut dlg = rfd::FileDialog::new();
                        let cur = PathBuf::from(self.game_dir.trim());
                        if cur.is_dir() {
                            dlg = dlg.set_directory(cur);
                        }
                        if let Some(picked) = dlg.pick_folder() {
                            self.game_dir = picked.to_string_lossy().to_string();
                            if let Ok(mut w) = self.work.lock() {
                                w.progress = 0.0;
                                w.last_error = None;
                            }
                            self.refresh_state();
                        }
                    }
                });

                ui.add_space(7.0);

                // Status Line
                let (status_str, status_col) = if !self.valid_game {
                    (
                        "Folder tidak valid (FatalFrameII.exe tidak ditemukan).".to_string(),
                        egui::Color32::from_rgb(156, 156, 166),
                    )
                } else if self.version_mismatch {
                    (
                        format!(
                            "Versi tidak cocok ({} entri, butuh v1.04 / {} entri).",
                            self.detected_entries, EXPECTED_ENTRIES
                        ),
                        egui::Color32::from_rgb(224, 168, 92),
                    )
                } else if self.is_installed {
                    let s = if self.has_backup {
                        "Status: Mod Terpasang (Indonesia) · Backup asli tersimpan"
                    } else {
                        "Status: Mod Terpasang (Indonesia) · Backup tidak ditemukan"
                    };
                    (s.to_string(), egui::Color32::from_rgb(186, 186, 196))
                } else {
                    let s = if self.has_backup {
                        "Status: Original (Inggris) · Backup tersedia"
                    } else {
                        "Status: Original (Inggris) · Siap dipasang"
                    };
                    (s.to_string(), egui::Color32::from_rgb(186, 186, 196))
                };
                ui.label(egui::RichText::new(status_str).size(11.5).color(status_col));

                ui.add_space(26.0);

                // Slim Progress Section
                ui.horizontal(|ui| {
                    ui.label(
                        egui::RichText::new(&work.message)
                            .size(11.5)
                            .color(egui::Color32::from_rgb(154, 154, 164)),
                    );
                    ui.with_layout(egui::Layout::right_to_left(egui::Align::Center), |ui| {
                        if work.progress > 0.0 {
                            ui.label(
                                egui::RichText::new(format!("{}%", (work.progress * 100.0).round() as u32))
                                    .monospace()
                                    .size(11.5)
                                    .color(egui::Color32::from_rgb(154, 154, 164)),
                            );
                        }
                    });
                });
                ui.add_space(5.0);

                let (bar_rect, _) = ui.allocate_exact_size(
                    egui::vec2(ui.available_width(), 6.0),
                    egui::Sense::hover(),
                );
                ui.painter()
                    .rect_filled(bar_rect, 2.0, egui::Color32::from_rgb(34, 34, 40));
                if work.progress > 0.0 {
                    let fill_rect = egui::Rect::from_min_size(
                        bar_rect.min,
                        egui::vec2(bar_rect.width() * work.progress.clamp(0.0, 1.0), bar_rect.height()),
                    );
                    ui.painter()
                        .rect_filled(fill_rect, 2.0, egui::Color32::from_rgb(158, 34, 40));
                }

                if let Some(err) = &work.last_error {
                    ui.add_space(6.0);
                    ui.label(
                        egui::RichText::new(err)
                            .size(11.0)
                            .color(egui::Color32::from_rgb(235, 110, 110)),
                    );
                }

                // Bottom-anchored Actions + Footer
                ui.with_layout(egui::Layout::bottom_up(egui::Align::LEFT), |ui| {
                    // Footer Row
                    ui.horizontal(|ui| {
                        ui.label(
                            egui::RichText::new(format!("{} · kagefortysix", MOD_VERSION))
                                .size(11.5)
                                .color(egui::Color32::from_rgb(116, 116, 126)),
                        );
                        ui.with_layout(egui::Layout::right_to_left(egui::Align::Center), |ui| {
                            let link = ui.add(
                                egui::Label::new(
                                    egui::RichText::new("GitHub")
                                        .size(11.5)
                                        .underline()
                                        .color(egui::Color32::from_rgb(156, 156, 166)),
                                )
                                .sense(egui::Sense::click()),
                            );
                            if link.hovered() {
                                ctx.set_cursor_icon(egui::CursorIcon::PointingHand);
                            }
                            if link.clicked() {
                                let _ = open::that(REPO_URL);
                            }
                        });
                    });

                    ui.add_space(8.0);
                    let (sep_rect, _) = ui.allocate_exact_size(
                        egui::vec2(ui.available_width(), 1.0),
                        egui::Sense::hover(),
                    );
                    ui.painter()
                        .rect_filled(sep_rect, 0.0, egui::Color32::from_rgb(36, 36, 42));
                    ui.add_space(14.0);

                    // Action Buttons Row
                    ui.horizontal(|ui| {
                        let un_w = 116.0;
                        let in_w = (ui.available_width() - un_w - 10.0).max(120.0);
                        let can_install = !work.busy && self.valid_game && !self.version_mismatch;
                        let can_uninstall = !work.busy && self.valid_game && self.has_backup;

                        let install_label = if self.is_installed {
                            "Pasang Ulang"
                        } else {
                            "Pasang Mod"
                        };
                        let install_btn = egui::Button::new(
                            egui::RichText::new(install_label)
                                .size(12.5)
                                .strong()
                                .color(egui::Color32::from_rgb(248, 248, 250)),
                        )
                        .fill(if can_install {
                            egui::Color32::from_rgb(139, 26, 31)
                        } else {
                            egui::Color32::from_rgb(58, 22, 25)
                        })
                        .stroke(egui::Stroke::new(
                            1.0,
                            if can_install {
                                egui::Color32::from_rgb(168, 38, 44)
                            } else {
                                egui::Color32::from_rgb(72, 30, 34)
                            },
                        ))
                        .min_size(egui::vec2(in_w, 36.0))
                        .corner_radius(3.0);

                        if ui.add_enabled(can_install, install_btn).clicked() {
                            self.confirm_uninstall = false;
                            self.start_install(ctx.clone());
                        }

                        let un_label = if self.confirm_uninstall {
                            "Yakin Hapus?"
                        } else {
                            "Uninstall"
                        };
                        let un_btn = egui::Button::new(
                            egui::RichText::new(un_label)
                                .size(12.5)
                                .strong()
                                .color(if can_uninstall {
                                    egui::Color32::from_rgb(228, 228, 234)
                                } else {
                                    egui::Color32::from_rgb(100, 100, 110)
                                }),
                        )
                        .min_size(egui::vec2(un_w, 36.0))
                        .corner_radius(3.0);

                        if ui.add_enabled(can_uninstall, un_btn).clicked() {
                            if self.confirm_uninstall {
                                self.confirm_uninstall = false;
                                self.start_uninstall(ctx.clone());
                            } else {
                                self.confirm_uninstall = true;
                            }
                        }
                    });
                });
            });
    }
}

fn is_valid_game_dir(dir: &Path) -> bool {
    dir.join("FatalFrameII.exe").is_file()
        && dir.join("archive").join("archive_06.lnk").is_file()
        && dir.join("archive").join("load_inf_06.bin").is_file()
}

fn read_lnk_entry_count(path: &Path) -> io::Result<u64> {
    let mut f = fs::File::open(path)?;
    let mut buf = [0u8; 16];
    f.read_exact(&mut buf)?;
    if &buf[0..4] != b"K300" {
        return Ok(0);
    }
    Ok(u64::from_le_bytes(buf[8..16].try_into().unwrap()))
}

fn compute_sha256(path: &Path) -> io::Result<String> {
    let mut f = fs::File::open(path)?;
    let mut hasher = Sha256::new();
    let mut buf = [0u8; 65536];
    loop {
        let n = f.read(&mut buf)?;
        if n == 0 {
            break;
        }
        hasher.update(&buf[..n]);
    }
    Ok(format!("{:x}", hasher.finalize()))
}

fn detect_game_dir() -> Option<String> {
    let mut candidates: Vec<PathBuf> = Vec::new();

    if let Ok(exe) = std::env::current_exe() {
        if let Some(parent) = exe.parent() {
            candidates.push(parent.to_path_buf());
        }
    }

    // Steam Registry + libraryfolders.vdf
    let steam_paths = [
        (HKEY_LOCAL_MACHINE, r"SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath"),
        (HKEY_LOCAL_MACHINE, r"SOFTWARE\Valve\Steam", "InstallPath"),
        (HKEY_CURRENT_USER, r"Software\Valve\Steam", "SteamPath"),
    ];
    for (hive, subkey, val) in steam_paths {
        if let Ok(key) = RegKey::predef(hive).open_subkey(subkey) {
            if let Ok(sp) = key.get_value::<String, _>(val) {
                let sp = sp.replace('/', "\\");
                let base = PathBuf::from(&sp);
                candidates.push(base.join(r"steamapps\common\FatalFrameII"));
                candidates.push(base.join(r"steamapps\common\FATAL FRAME II Crimson Butterfly REMAKE"));

                let vdf = base.join(r"steamapps\libraryfolders.vdf");
                if let Ok(text) = fs::read_to_string(vdf) {
                    for line in text.lines() {
                        if let Some(idx) = line.find("\"path\"") {
                            let rest = &line[idx + 6..];
                            let parts: Vec<&str> = rest.split('"').collect();
                            if parts.len() >= 2 {
                                let lib = parts[1].replace("\\\\", "\\");
                                let lb = PathBuf::from(lib);
                                candidates.push(lb.join(r"steamapps\common\FatalFrameII"));
                                candidates.push(lb.join(r"steamapps\common\FATAL FRAME II Crimson Butterfly REMAKE"));
                            }
                        }
                    }
                }
            }
        }
    }

    candidates.push(PathBuf::from(DEFAULT_GAME_PATH));
    for drv in ["C:", "D:", "E:", "F:"] {
        candidates.push(PathBuf::from(format!(r"{}\SteamLibrary\steamapps\common\FatalFrameII", drv)));
        candidates.push(PathBuf::from(format!(r"{}\FATAL.FRAME.II-Crimson.Butterfly.REMAKE\FATAL FRAME II Crimson Butterfly REMAKE", drv)));
    }

    for c in candidates {
        if is_valid_game_dir(&c) {
            return Some(c.to_string_lossy().to_string());
        }
    }
    None
}

fn set_work(work: &Arc<Mutex<WorkState>>, ctx: &egui::Context, prog: f32, msg: &str) {
    if let Ok(mut w) = work.lock() {
        w.progress = prog;
        w.message = msg.to_string();
    }
    ctx.request_repaint();
}

fn run_install(dir: &Path, work: &Arc<Mutex<WorkState>>, ctx: &egui::Context) -> Result<(), String> {
    let arch_dir = dir.join("archive");
    let lnk = arch_dir.join("archive_06.lnk");
    let li = arch_dir.join("load_inf_06.bin");
    let bak_lnk = arch_dir.join("archive_06.lnk.bak_orig");
    let bak_li = arch_dir.join("load_inf_06.bin.bak_orig");

    let cur_is_mod = compute_sha256(&lnk)
        .map(|h| h.eq_ignore_ascii_case(MOD_LNK_SHA256))
        .unwrap_or(false);

    if !bak_lnk.exists() && !cur_is_mod {
        set_work(work, ctx, 0.2, "Mem-backup archive_06.lnk asli...");
        fs::copy(&lnk, &bak_lnk).map_err(|e| format!("Gagal backup archive_06.lnk: {}", e))?;
    }
    if !bak_li.exists() && !cur_is_mod {
        set_work(work, ctx, 0.35, "Mem-backup load_inf_06.bin asli...");
        fs::copy(&li, &bak_li).map_err(|e| format!("Gagal backup load_inf_06.bin: {}", e))?;
    }

    set_work(work, ctx, 0.55, "Mengekstrak mod Bahasa Indonesia...");
    let reader = io::Cursor::new(PAYLOAD_ZIP);
    let mut zip = zip::ZipArchive::new(reader).map_err(|e| format!("Arsip internal rusak: {}", e))?;

    for (entry_name, dst_path, prog, label) in [
        ("archive/archive_06.lnk", &lnk, 0.72, "Menulis archive_06.lnk..."),
        ("archive/load_inf_06.bin", &li, 0.88, "Menulis load_inf_06.bin..."),
    ] {
        set_work(work, ctx, prog, label);
        let mut entry = zip
            .by_name(entry_name)
            .map_err(|e| format!("File {} tidak ditemukan: {}", entry_name, e))?;
        let tmp_path = dst_path.with_extension("tmp_mod");
        {
            let mut out = fs::File::create(&tmp_path)
                .map_err(|e| format!("Gagal menulis file sementara (tutup game / run as admin): {}", e))?;
            io::copy(&mut entry, &mut out).map_err(|e| format!("Gagal menyalin data: {}", e))?;
        }
        fs::copy(&tmp_path, dst_path)
            .map_err(|e| format!("Gagal memasang file (pastikan game ditutup): {}", e))?;
        let _ = fs::remove_file(&tmp_path);
    }

    set_work(work, ctx, 0.96, "Memverifikasi integritas file...");
    let hash = compute_sha256(&lnk).map_err(|e| format!("Gagal verifikasi hash: {}", e))?;
    if !hash.eq_ignore_ascii_case(MOD_LNK_SHA256) {
        return Err("Verifikasi SHA-256 archive_06.lnk gagal.".to_string());
    }
    Ok(())
}

fn run_uninstall(dir: &Path, work: &Arc<Mutex<WorkState>>, ctx: &egui::Context) -> Result<(), String> {
    let arch_dir = dir.join("archive");
    let lnk = arch_dir.join("archive_06.lnk");
    let li = arch_dir.join("load_inf_06.bin");
    let bak_lnk = arch_dir.join("archive_06.lnk.bak_orig");
    let bak_li = arch_dir.join("load_inf_06.bin.bak_orig");

    if !bak_lnk.is_file() || !bak_li.is_file() {
        return Err("File backup (.bak_orig) tidak lengkap.".to_string());
    }

    set_work(work, ctx, 0.4, "Mengembalikan archive_06.lnk asli...");
    fs::copy(&bak_lnk, &lnk).map_err(|e| format!("Gagal memulihkan archive_06.lnk: {}", e))?;

    set_work(work, ctx, 0.75, "Mengembalikan load_inf_06.bin asli...");
    fs::copy(&bak_li, &li).map_err(|e| format!("Gagal memulihkan load_inf_06.bin: {}", e))?;

    set_work(work, ctx, 0.9, "Membersihkan file backup...");
    let _ = fs::remove_file(&bak_lnk);
    let _ = fs::remove_file(&bak_li);
    Ok(())
}

fn load_window_icon() -> Option<egui::IconData> {
    let ico_bytes = include_bytes!("../../installer/assets/app.ico");
    let img = image::load_from_memory(ico_bytes).ok()?.to_rgba8();
    let (w, h) = img.dimensions();
    Some(egui::IconData {
        rgba: img.into_raw(),
        width: w,
        height: h,
    })
}

fn main() -> eframe::Result<()> {
    let mut viewport = egui::ViewportBuilder::default()
        .with_inner_size([620.0, 380.0])
        .with_resizable(false)
        .with_maximize_button(false);
    if let Some(icon) = load_window_icon() {
        viewport = viewport.with_icon(icon);
    }

    let options = eframe::NativeOptions {
        viewport,
        ..Default::default()
    };

    eframe::run_native(
        "FATAL FRAME II Remake — Mod Bahasa Indonesia",
        options,
        Box::new(|cc| Ok(Box::new(InstallerApp::new(cc)))),
    )
}
