using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("FATAL FRAME II Remake — Patch Bahasa Indonesia")]
[assembly: AssemblyDescription("Installer Mod Terjemahan Bahasa Indonesia untuk FATAL FRAME II: Crimson Butterfly REMAKE (v1.04)")]
[assembly: AssemblyCompany("kagefortysix")]
[assembly: AssemblyProduct("FF2R Bahasa Indonesia Mod")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace FF2RInstaller
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string initialPath = (args != null && args.Length > 0) ? args[0] : null;
            Application.Run(new InstallerForm(initialPath));
        }
    }

    internal class SlimProgressBar : Control
    {
        private int _value = 0;
        public int Value
        {
            get { return _value; }
            set
            {
                int clamped = Math.Max(0, Math.Min(100, value));
                if (_value != clamped)
                {
                    _value = clamped;
                    Invalidate();
                }
            }
        }

        public Color TrackColor { get; set; }
        public Color FillColor { get; set; }

        public SlimProgressBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            TrackColor = Color.FromArgb(34, 34, 40);
            FillColor = Color.FromArgb(158, 34, 40);
            Height = 6;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            using (var trackBrush = new SolidBrush(TrackColor))
            {
                e.Graphics.FillRectangle(trackBrush, ClientRectangle);
            }
            if (_value > 0)
            {
                int w = (int)Math.Round(ClientRectangle.Width * (_value / 100.0));
                if (w > 0)
                {
                    using (var fillBrush = new SolidBrush(FillColor))
                    {
                        e.Graphics.FillRectangle(fillBrush, 0, 0, w, ClientRectangle.Height);
                    }
                }
            }
        }
    }

    internal class PosterPanel : Control
    {
        public Image PosterImage { get; set; }

        public PosterPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            BackColor = Color.FromArgb(16, 14, 17);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (PosterImage != null)
            {
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
                e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                // Cover-fit scaling preserving aspect ratio
                float scaleX = (float)ClientRectangle.Width / PosterImage.Width;
                float scaleY = (float)ClientRectangle.Height / PosterImage.Height;
                float scale = Math.Max(scaleX, scaleY);
                float drawW = PosterImage.Width * scale;
                float drawH = PosterImage.Height * scale;
                float drawX = (ClientRectangle.Width - drawW) / 2f;
                float drawY = (ClientRectangle.Height - drawH) / 2f;
                e.Graphics.DrawImage(PosterImage, drawX, drawY, drawW, drawH);
            }

            // Crisp 1px right hairline divider
            using (var pen = new Pen(Color.FromArgb(38, 38, 44)))
            {
                e.Graphics.DrawLine(pen, ClientRectangle.Width - 1, 0, ClientRectangle.Width - 1, ClientRectangle.Height);
            }
        }
    }

    internal class FlatDarkButton : Button
    {
        public Color NormalBack { get; set; }
        public Color HoverBack { get; set; }
        public Color DownBack { get; set; }
        public Color DisabledBack { get; set; }
        public Color BorderColor { get; set; }
        public Color HoverBorderColor { get; set; }
        public Color DisabledFore { get; set; }

        private bool _hover = false;
        private bool _down = false;

        public FlatDarkButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            Cursor = Cursors.Hand;
            NormalBack = Color.FromArgb(31, 31, 36);
            HoverBack = Color.FromArgb(40, 40, 47);
            DownBack = Color.FromArgb(24, 24, 29);
            DisabledBack = Color.FromArgb(24, 24, 29);
            BorderColor = Color.FromArgb(54, 54, 62);
            HoverBorderColor = Color.FromArgb(74, 74, 84);
            ForeColor = Color.FromArgb(228, 228, 232);
            DisabledFore = Color.FromArgb(100, 100, 110);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _down = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color bg = !Enabled ? DisabledBack : (_down ? DownBack : (_hover ? HoverBack : NormalBack));
            Color bd = !Enabled ? Color.FromArgb(40, 40, 46) : (_hover ? HoverBorderColor : BorderColor);
            Color fg = !Enabled ? DisabledFore : ForeColor;

            using (var b = new SolidBrush(bg))
                e.Graphics.FillRectangle(b, ClientRectangle);
            using (var p = new Pen(bd))
                e.Graphics.DrawRectangle(p, 0, 0, ClientRectangle.Width - 1, ClientRectangle.Height - 1);

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                ClientRectangle,
                fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
            );
        }
    }

    internal class InstallerForm : Form
    {
        private const string DEFAULT_GAME_PATH = @"C:\Program Files (x86)\Steam\steamapps\common\FatalFrameII";
        private const string MOD_VERSION = "v1.0.0";
        private const string REPO_URL = "https://github.com/kagefortysix/fatal-frame-2-remake-indonesia";
        private const string MOD_LNK_SHA256 = "1d1c86a009b50de89dd0f29eb04956d688c06eabd265497c0533adc555333397";
        private const ulong EXPECTED_ENTRIES = 220;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private PosterPanel _poster;
        private TextBox _pathBox;
        private FlatDarkButton _btnBrowse;
        private Label _lblStatus;
        private Label _lblProgText;
        private Label _lblProgPct;
        private SlimProgressBar _progBar;
        private FlatDarkButton _btnInstall;
        private FlatDarkButton _btnUninstall;

        private bool _busy = false;
        private bool _validGame = false;
        private bool _isInstalled = false;
        private bool _hasBackup = false;
        private bool _versionMismatch = false;

        public InstallerForm(string initialPath)
        {
            Text = "FATAL FRAME II Remake — Patch Bahasa Indonesia";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(20, 20, 23);
            ForeColor = Color.FromArgb(226, 226, 230);
            Font = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
            ClientSize = new Size(620, 380);

            LoadEmbeddedIcon();
            BuildUI();

            string detected = !string.IsNullOrWhiteSpace(initialPath) ? initialPath : DetectGameDirectory();
            _pathBox.Text = !string.IsNullOrWhiteSpace(detected) ? detected : DEFAULT_GAME_PATH;
            RefreshGameState();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try
            {
                int dark = 1;
                // Windows 10 20H1+ & Windows 11 dark title bar (attribute 20, fallback 19)
                if (DwmSetWindowAttribute(Handle, 20, ref dark, sizeof(int)) != 0)
                {
                    DwmSetWindowAttribute(Handle, 19, ref dark, sizeof(int));
                }
            }
            catch { }
        }

        private void LoadEmbeddedIcon()
        {
            try
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch { }
        }

        private Image LoadEmbeddedPoster()
        {
            var asm = Assembly.GetExecutingAssembly();
            using (var s = asm.GetManifestResourceStream("poster.jpg"))
            {
                if (s == null) return null;
                using (var ms = new MemoryStream())
                {
                    s.CopyTo(ms);
                    ms.Position = 0;
                    return Image.FromStream(new MemoryStream(ms.ToArray()));
                }
            }
        }

        private void BuildUI()
        {
            const int leftW = 214;
            const int pad = 22;
            int rightX = leftW + pad;
            int rightW = ClientSize.Width - leftW - pad * 2;

            // Left Poster Panel (exact 9:16: 214 x 380)
            _poster = new PosterPanel
            {
                Location = new Point(0, 0),
                Size = new Size(leftW, ClientSize.Height),
                PosterImage = LoadEmbeddedPoster()
            };
            Controls.Add(_poster);

            // Title & Subtitle
            var lblTitle = new Label
            {
                Text = "Mod Terjemahan Bahasa Indonesia",
                Font = new Font("Segoe UI Semibold", 11.5f, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(242, 242, 245),
                Location = new Point(rightX, 24),
                Size = new Size(rightW, 24)
            };
            Controls.Add(lblTitle);

            var lblSub = new Label
            {
                Text = "Untuk game versi v1.04  \u00B7  Backup otomatis sebelum pemasangan",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(142, 142, 152),
                Location = new Point(rightX, 49),
                Size = new Size(rightW, 20)
            };
            Controls.Add(lblSub);

            // Folder Picker Label
            var lblPath = new Label
            {
                Text = "Lokasi Folder Game",
                Font = new Font("Segoe UI", 8.75f),
                ForeColor = Color.FromArgb(182, 182, 192),
                Location = new Point(rightX, 92),
                Size = new Size(rightW, 18)
            };
            Controls.Add(lblPath);

            // Dark Border Wrapper for TextBox (native TextBox lacks custom border color)
            int btnBrowseW = 78;
            int boxW = rightW - btnBrowseW - 8;
            var pathBorder = new Panel
            {
                Location = new Point(rightX, 114),
                Size = new Size(boxW, 28),
                BackColor = Color.FromArgb(14, 14, 17),
                Padding = new Padding(7, 5, 7, 4)
            };
            pathBorder.Paint += (s, ev) =>
            {
                using (var pen = new Pen(Color.FromArgb(46, 46, 54)))
                    ev.Graphics.DrawRectangle(pen, 0, 0, pathBorder.Width - 1, pathBorder.Height - 1);
            };

            _pathBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(14, 14, 17),
                ForeColor = Color.FromArgb(216, 216, 222),
                Font = new Font("Segoe UI", 8.75f),
                Dock = DockStyle.Fill
            };
            _pathBox.TextChanged += (s, ev) => { if (!_busy) RefreshGameState(); };
            pathBorder.Controls.Add(_pathBox);
            Controls.Add(pathBorder);

            _btnBrowse = new FlatDarkButton
            {
                Text = "Browse",
                Location = new Point(rightX + boxW + 8, 114),
                Size = new Size(btnBrowseW, 28),
                Font = new Font("Segoe UI", 8.75f)
            };
            _btnBrowse.Click += OnBrowseClick;
            Controls.Add(_btnBrowse);

            // Single-line status under folder picker
            _lblStatus = new Label
            {
                Text = "Status: Memeriksa folder...",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(158, 158, 168),
                Location = new Point(rightX, 148),
                Size = new Size(rightW, 34)
            };
            Controls.Add(_lblStatus);

            // Slim Progress Bar section
            _lblProgText = new Label
            {
                Text = "Siap memasang mod.",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(154, 154, 164),
                Location = new Point(rightX, 206),
                Size = new Size(rightW - 44, 18)
            };
            Controls.Add(_lblProgText);

            _lblProgPct = new Label
            {
                Text = "",
                Font = new Font("Consolas", 8.5f),
                ForeColor = Color.FromArgb(154, 154, 164),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(rightX + rightW - 44, 206),
                Size = new Size(44, 18)
            };
            Controls.Add(_lblProgPct);

            _progBar = new SlimProgressBar
            {
                Location = new Point(rightX, 229),
                Size = new Size(rightW, 6)
            };
            Controls.Add(_progBar);

            // Action Buttons
            int btnUnW = 118;
            int btnInW = rightW - btnUnW - 10;

            _btnInstall = new FlatDarkButton
            {
                Text = "Pasang Mod",
                Location = new Point(rightX, 272),
                Size = new Size(btnInW, 36),
                Font = new Font("Segoe UI Semibold", 9f),
                NormalBack = Color.FromArgb(139, 26, 31),
                HoverBack = Color.FromArgb(160, 32, 38),
                DownBack = Color.FromArgb(115, 20, 25),
                DisabledBack = Color.FromArgb(58, 22, 25),
                BorderColor = Color.FromArgb(168, 38, 44),
                HoverBorderColor = Color.FromArgb(196, 52, 58),
                ForeColor = Color.FromArgb(248, 248, 250)
            };
            _btnInstall.Click += OnInstallClick;
            Controls.Add(_btnInstall);

            _btnUninstall = new FlatDarkButton
            {
                Text = "Uninstall",
                Location = new Point(rightX + btnInW + 10, 272),
                Size = new Size(btnUnW, 36),
                Font = new Font("Segoe UI Semibold", 9f)
            };
            _btnUninstall.Click += OnUninstallClick;
            Controls.Add(_btnUninstall);

            // Quiet Footer Divider + Credits
            var sep = new Panel
            {
                Location = new Point(rightX, 332),
                Size = new Size(rightW, 1),
                BackColor = Color.FromArgb(36, 36, 42)
            };
            Controls.Add(sep);

            var lblCredit = new Label
            {
                Text = MOD_VERSION + "  \u00B7  kagefortysix",
                Font = new Font("Segoe UI", 8.25f),
                ForeColor = Color.FromArgb(116, 116, 126),
                Location = new Point(rightX, 344),
                Size = new Size(rightW - 60, 18)
            };
            Controls.Add(lblCredit);

            var lnkGit = new LinkLabel
            {
                Text = "GitHub",
                Font = new Font("Segoe UI", 8.25f),
                LinkColor = Color.FromArgb(156, 156, 166),
                ActiveLinkColor = Color.FromArgb(220, 220, 228),
                VisitedLinkColor = Color.FromArgb(156, 156, 166),
                LinkBehavior = LinkBehavior.HoverUnderline,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(rightX + rightW - 56, 344),
                Size = new Size(56, 18)
            };
            lnkGit.LinkClicked += (s, ev) =>
            {
                try { Process.Start(new ProcessStartInfo(REPO_URL) { UseShellExecute = true }); }
                catch { }
            };
            Controls.Add(lnkGit);
        }

        private static string DetectGameDirectory()
        {
            var candidates = new List<string>();

            // 1. Directory where installer exe itself is located
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            if (!string.IsNullOrEmpty(exeDir))
                candidates.Add(exeDir.TrimEnd('\\'));

            // 2. Steam libraries from registry + libraryfolders.vdf
            string[] regKeys = {
                @"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam",
                @"HKEY_LOCAL_MACHINE\SOFTWARE\Valve\Steam",
                @"HKEY_CURRENT_USER\Software\Valve\Steam"
            };
            foreach (string rk in regKeys)
            {
                try
                {
                    string steamPath = Registry.GetValue(rk, "InstallPath", null) as string
                                    ?? Registry.GetValue(rk, "SteamPath", null) as string;
                    if (string.IsNullOrWhiteSpace(steamPath)) continue;
                    steamPath = steamPath.Replace('/', '\\').TrimEnd('\\');
                    candidates.Add(Path.Combine(steamPath, @"steamapps\common\FatalFrameII"));
                    candidates.Add(Path.Combine(steamPath, @"steamapps\common\FATAL FRAME II Crimson Butterfly REMAKE"));

                    string vdf = Path.Combine(steamPath, @"steamapps\libraryfolders.vdf");
                    if (File.Exists(vdf))
                    {
                        string text = File.ReadAllText(vdf);
                        foreach (Match m in Regex.Matches(text, "\"path\"\\s+\"([^\"]+)\""))
                        {
                            string lib = m.Groups[1].Value.Replace("\\\\", "\\");
                            candidates.Add(Path.Combine(lib, @"steamapps\common\FatalFrameII"));
                            candidates.Add(Path.Combine(lib, @"steamapps\common\FATAL FRAME II Crimson Butterfly REMAKE"));
                        }
                    }
                }
                catch { }
            }

            // 3. Common fallback locations across drives
            candidates.Add(DEFAULT_GAME_PATH);
            foreach (string drive in new[] { "C:", "D:", "E:", "F:" })
            {
                candidates.Add(drive + @"\SteamLibrary\steamapps\common\FatalFrameII");
                candidates.Add(drive + @"\SteamLibrary\steamapps\common\FATAL FRAME II Crimson Butterfly REMAKE");
                candidates.Add(drive + @"\Games\FatalFrameII");
                candidates.Add(drive + @"\FATAL.FRAME.II-Crimson.Butterfly.REMAKE\FATAL FRAME II Crimson Butterfly REMAKE");
            }

            foreach (string dir in candidates)
            {
                if (IsValidGameDir(dir))
                    return dir;
            }
            return "";
        }

        private static bool IsValidGameDir(string dir)
        {
            if (string.IsNullOrWhiteSpace(dir) || !Directory.Exists(dir)) return false;
            string exe = Path.Combine(dir, "FatalFrameII.exe");
            string lnk = Path.Combine(dir, @"archive\archive_06.lnk");
            string li = Path.Combine(dir, @"archive\load_inf_06.bin");
            return File.Exists(exe) && File.Exists(lnk) && File.Exists(li);
        }

        private static ulong ReadLnkEntryCount(string lnkPath)
        {
            try
            {
                using (var fs = File.OpenRead(lnkPath))
                using (var br = new BinaryReader(fs))
                {
                    if (fs.Length < 24) return 0;
                    byte[] magic = br.ReadBytes(4);
                    if (magic[0] != 'K' || magic[1] != '3' || magic[2] != '0' || magic[3] != '0')
                        return 0;
                    br.ReadBytes(4);
                    return br.ReadUInt64();
                }
            }
            catch { return 0; }
        }

        private static string ComputeSha256(string filePath)
        {
            using (var sha = SHA256.Create())
            using (var fs = File.OpenRead(filePath))
            {
                byte[] hash = sha.ComputeHash(fs);
                return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }

        private static bool IsGameRunning()
        {
            try
            {
                return Process.GetProcessesByName("FatalFrameII").Length > 0;
            }
            catch { return false; }
        }

        private void RefreshGameState()
        {
            string dir = _pathBox.Text.Trim();
            _validGame = IsValidGameDir(dir);
            _isInstalled = false;
            _hasBackup = false;
            _versionMismatch = false;

            if (!_validGame)
            {
                _lblStatus.ForeColor = Color.FromArgb(165, 165, 175);
                _lblStatus.Text = string.IsNullOrWhiteSpace(dir)
                    ? "Pilih folder instalasi FATAL FRAME II Remake."
                    : "Folder tidak valid (FatalFrameII.exe tidak ditemukan).";
                _lblProgText.Text = "Menunggu folder game yang valid.";
                _lblProgPct.Text = "";
                _progBar.Value = 0;
                UpdateButtons();
                return;
            }

            string lnk = Path.Combine(dir, @"archive\archive_06.lnk");
            string bakLnk = lnk + ".bak_orig";
            string bakLi = Path.Combine(dir, @"archive\load_inf_06.bin.bak_orig");

            _hasBackup = File.Exists(bakLnk) && File.Exists(bakLi);
            ulong cnt = ReadLnkEntryCount(lnk);
            if (cnt != EXPECTED_ENTRIES)
            {
                _versionMismatch = true;
                _lblStatus.ForeColor = Color.FromArgb(224, 168, 92);
                _lblStatus.Text = string.Format(
                    "Versi game tidak cocok ({0} entri, butuh v1.04 / {1} entri).",
                    cnt, EXPECTED_ENTRIES);
                _lblProgText.Text = "Update game ke v1.04 terlebih dahulu.";
                UpdateButtons();
                return;
            }

            try
            {
                _isInstalled = string.Equals(ComputeSha256(lnk), MOD_LNK_SHA256, StringComparison.OrdinalIgnoreCase);
            }
            catch { }

            _lblStatus.ForeColor = Color.FromArgb(180, 180, 190);
            if (_isInstalled)
            {
                _lblStatus.Text = _hasBackup
                    ? "Status: Mod Terpasang (Indonesia)  \u00B7  Backup asli tersimpan"
                    : "Status: Mod Terpasang (Indonesia)  \u00B7  Backup tidak ditemukan";
                _lblProgText.Text = "Mod sudah terpasang di folder ini.";
            }
            else
            {
                _lblStatus.Text = _hasBackup
                    ? "Status: Original (Inggris)  \u00B7  Backup tersedia"
                    : "Status: Original (Inggris)  \u00B7  Siap dipasang";
                _lblProgText.Text = "Siap memasang mod Bahasa Indonesia.";
            }
            _lblProgPct.Text = "";
            _progBar.Value = 0;
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            _btnBrowse.Enabled = !_busy;
            _pathBox.Enabled = !_busy;

            _btnInstall.Enabled = !_busy && _validGame && !_versionMismatch;
            _btnInstall.Text = _isInstalled ? "Pasang Ulang" : "Pasang Mod";

            _btnUninstall.Enabled = !_busy && _validGame && _hasBackup;
        }

        private void OnBrowseClick(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Pilih folder utama game FATAL FRAME II: Crimson Butterfly REMAKE";
                if (Directory.Exists(_pathBox.Text))
                    dlg.SelectedPath = _pathBox.Text;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _pathBox.Text = dlg.SelectedPath;
                }
            }
        }

        private void SetProgress(int pct, string msg)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetProgress(pct, msg)));
                return;
            }
            _progBar.Value = pct;
            _lblProgPct.Text = pct + "%";
            _lblProgText.Text = msg;
        }

        private async void OnInstallClick(object sender, EventArgs e)
        {
            if (_busy || !_validGame || _versionMismatch) return;

            if (IsGameRunning())
            {
                MessageBox.Show(this,
                    "FATAL FRAME II sedang berjalan. Tutup game terlebih dahulu sebelum memasang mod.",
                    "Game Sedang Berjalan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string dir = _pathBox.Text.Trim();
            string archDir = Path.Combine(dir, "archive");
            string lnkPath = Path.Combine(archDir, "archive_06.lnk");
            string liPath = Path.Combine(archDir, "load_inf_06.bin");
            string bakLnk = lnkPath + ".bak_orig";
            string bakLi = liPath + ".bak_orig";

            _busy = true;
            UpdateButtons();

            try
            {
                await Task.Run(() =>
                {
                    // 1. Auto-backup original files safely (never overwrite existing original backup)
                    SetProgress(15, "Memeriksa dan membuat backup file asli...");
                    bool curIsMod = string.Equals(ComputeSha256(lnkPath), MOD_LNK_SHA256, StringComparison.OrdinalIgnoreCase);

                    if (!File.Exists(bakLnk) && !curIsMod)
                    {
                        File.Copy(lnkPath, bakLnk, false);
                    }
                    SetProgress(35, "Mem-backup load_inf_06.bin...");
                    if (!File.Exists(bakLi) && !curIsMod)
                    {
                        File.Copy(liPath, bakLi, false);
                    }

                    // 2. Extract embedded mod_payload.zip via temp files for atomic replacement
                    SetProgress(55, "Mengekstrak mod Bahasa Indonesia...");
                    var asm = Assembly.GetExecutingAssembly();
                    using (var resStream = asm.GetManifestResourceStream("mod_payload.zip"))
                    {
                        if (resStream == null)
                            throw new InvalidOperationException("Data mod internal tidak ditemukan.");

                        using (var zip = new ZipArchive(resStream, ZipArchiveMode.Read))
                        {
                            var lnkEntry = zip.GetEntry("archive/archive_06.lnk");
                            var liEntry = zip.GetEntry("archive/load_inf_06.bin");
                            if (lnkEntry == null || liEntry == null)
                                throw new InvalidOperationException("Isi arsip mod internal tidak lengkap.");

                            string tmpLnk = lnkPath + ".tmp_mod";
                            string tmpLi = liPath + ".tmp_mod";

                            SetProgress(70, "Menulis archive_06.lnk...");
                            using (var src = lnkEntry.Open())
                            using (var dst = File.Create(tmpLnk))
                                src.CopyTo(dst);

                            SetProgress(88, "Menulis load_inf_06.bin...");
                            using (var src = liEntry.Open())
                            using (var dst = File.Create(tmpLi))
                                src.CopyTo(dst);

                            // Replace originals cleanly
                            File.Copy(tmpLnk, lnkPath, true);
                            File.Delete(tmpLnk);
                            File.Copy(tmpLi, liPath, true);
                            File.Delete(tmpLi);
                        }
                    }

                    // 3. Verify installed hash
                    SetProgress(96, "Memverifikasi integritas file...");
                    if (!string.Equals(ComputeSha256(lnkPath), MOD_LNK_SHA256, StringComparison.OrdinalIgnoreCase))
                        throw new IOException("Verifikasi hash archive_06.lnk gagal setelah penyalinan.");

                    SetProgress(100, "Selesai. Mod Bahasa Indonesia berhasil dipasang.");
                });

                _busy = false;
                RefreshGameState();
                _progBar.Value = 100;
                _lblProgPct.Text = "100%";
                _lblProgText.Text = "Selesai. Mod Bahasa Indonesia berhasil dipasang.";

                MessageBox.Show(this,
                    "Mod Bahasa Indonesia berhasil dipasang!\n\nFile asli sudah diamankan otomatis ke backup (.bak_orig) dan dapat dikembalikan kapan saja lewat tombol Uninstall.",
                    "Instalasi Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _busy = false;
                RefreshGameState();
                MessageBox.Show(this,
                    "Gagal memasang mod:\n" + ex.Message + "\n\nJika folder game berada di Program Files, coba jalankan installer sebagai Administrator.",
                    "Kesalahan Instalasi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void OnUninstallClick(object sender, EventArgs e)
        {
            if (_busy || !_validGame || !_hasBackup) return;

            if (IsGameRunning())
            {
                MessageBox.Show(this,
                    "FATAL FRAME II sedang berjalan. Tutup game terlebih dahulu sebelum mengembalikan file asli.",
                    "Game Sedang Berjalan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(this,
                "Kembalikan file game ke Bahasa Inggris asli dari backup?",
                "Konfirmasi Uninstall", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            string dir = _pathBox.Text.Trim();
            string archDir = Path.Combine(dir, "archive");
            string lnkPath = Path.Combine(archDir, "archive_06.lnk");
            string liPath = Path.Combine(archDir, "load_inf_06.bin");
            string bakLnk = lnkPath + ".bak_orig";
            string bakLi = liPath + ".bak_orig";

            _busy = true;
            UpdateButtons();

            try
            {
                await Task.Run(() =>
                {
                    if (!File.Exists(bakLnk) || !File.Exists(bakLi))
                        throw new FileNotFoundException("File backup (.bak_orig) tidak lengkap.");

                    SetProgress(35, "Mengembalikan archive_06.lnk asli...");
                    File.Copy(bakLnk, lnkPath, true);

                    SetProgress(70, "Mengembalikan load_inf_06.bin asli...");
                    File.Copy(bakLi, liPath, true);

                    SetProgress(90, "Membersihkan file backup...");
                    File.Delete(bakLnk);
                    File.Delete(bakLi);

                    SetProgress(100, "Selesai. File asli game berhasil dikembalikan.");
                });

                _busy = false;
                RefreshGameState();
                _progBar.Value = 100;
                _lblProgPct.Text = "100%";
                _lblProgText.Text = "Selesai. File asli game berhasil dikembalikan.";

                MessageBox.Show(this,
                    "Uninstall selesai! File Bahasa Inggris asli sudah dikembalikan dan file backup dibersihkan.",
                    "Uninstall Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _busy = false;
                RefreshGameState();
                MessageBox.Show(this,
                    "Gagal mengembalikan file asli:\n" + ex.Message,
                    "Kesalahan Uninstall", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
