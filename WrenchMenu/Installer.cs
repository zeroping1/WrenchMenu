using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Reflection;
using System.Windows.Forms;

namespace WrenchMenuInstaller
{
    internal sealed class InstallerForm : Form
    {
        private const string LoaderVersion = "0.7.3";
        private const string LoaderUrl = "https://github.com/LavaGang/MelonLoader/releases/download/v0.7.3/MelonLoader.x64.zip";
        private readonly Color bg = Color.FromArgb(15, 19, 29);
        private readonly Color card = Color.FromArgb(25, 31, 44);
        private readonly Color accent = Color.FromArgb(255, 83, 55);
        private TextBox pathBox;
        private Button installButton;
        private ProgressBar progress;
        private Label status;
        private Point dragStart;

        public InstallerForm()
        {
            Text = "Wrench Menu Setup"; Size = new Size(740, 510); MinimumSize = Size; MaximumSize = Size;
            FormBorderStyle = FormBorderStyle.None; StartPosition = FormStartPosition.CenterScreen;
            BackColor = bg; Font = new Font("Segoe UI", 10f); DoubleBuffered = true;
            Build();
        }

        private void Build()
        {
            Panel top = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Color.FromArgb(21, 26, 38) };
            top.MouseDown += StartDrag; top.MouseMove += Drag;
            Label mark = new Label { Text = "W", Font = new Font("Segoe UI", 19f, FontStyle.Bold), ForeColor = accent, Location = new Point(24, 9), Size = new Size(38, 36), BackColor = Color.Transparent };
            Label brand = new Label { Text = "WRENCH MENU", Font = new Font("Segoe UI Semibold", 10f), ForeColor = Color.White, Location = new Point(65, 17), AutoSize = true, BackColor = Color.Transparent };
            mark.MouseDown += StartDrag; mark.MouseMove += Drag; brand.MouseDown += StartDrag; brand.MouseMove += Drag;
            Button close = new Button { Text = "×", FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(190, 199, 215), BackColor = Color.Transparent, Font = new Font("Segoe UI", 17f), Size = new Size(48, 42), Location = new Point(684, 6), Cursor = Cursors.Hand };
            close.FlatAppearance.BorderSize = 0; close.FlatAppearance.MouseOverBackColor = Color.FromArgb(170, 45, 45); close.Click += delegate { Close(); };
            top.Controls.Add(mark); top.Controls.Add(brand); top.Controls.Add(close); Controls.Add(top);

            Label eyebrow = new Label { Text = "SINGLE PLAYER MOD", ForeColor = accent, Font = new Font("Segoe UI", 9f, FontStyle.Bold), Location = new Point(42, 83), AutoSize = true };
            Label title = new Label { Text = "Install Wrench Menu", ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 24f), Location = new Point(39, 104), AutoSize = true };
            Label subtitle = new Label { Text = "Set up MelonLoader and the mod in your Red Life folder.", ForeColor = Color.FromArgb(164, 174, 193), Location = new Point(43, 155), AutoSize = true };
            Controls.Add(eyebrow); Controls.Add(title); Controls.Add(subtitle);

            Panel box = new Panel { BackColor = card, Location = new Point(40, 211), Size = new Size(660, 112) };
            Label step = new Label { Text = "GAME FOLDER", ForeColor = Color.FromArgb(183, 193, 211), Font = new Font("Segoe UI", 9f, FontStyle.Bold), Location = new Point(18, 15), AutoSize = true };
            pathBox = new TextBox { Text = "", Location = new Point(18, 46), Size = new Size(493, 34), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(13, 17, 25), ForeColor = Color.White, Font = new Font("Segoe UI", 10f) };
            Button browse = MakeButton("Browse", false); browse.Location = new Point(524, 44); browse.Size = new Size(116, 38); browse.Click += Browse;
            box.Controls.Add(step); box.Controls.Add(pathBox); box.Controls.Add(browse); Controls.Add(box);

            Label hint = new Label { Text = "Choose the folder containing Red Life.exe", ForeColor = Color.FromArgb(139, 150, 170), Font = new Font("Segoe UI", 9f), Location = new Point(42, 333), AutoSize = true };
            status = new Label { Text = "Ready to install", ForeColor = Color.FromArgb(183, 193, 211), Location = new Point(42, 376), AutoSize = true };
            progress = new ProgressBar { Location = new Point(42, 402), Size = new Size(656, 7), Style = ProgressBarStyle.Marquee, MarqueeAnimationSpeed = 0, Visible = false };
            installButton = MakeButton("Install Wrench Menu", true); installButton.Location = new Point(42, 429); installButton.Size = new Size(250, 48); installButton.Click += Install;
            Label version = new Label { Text = "Wrench Menu  •  MelonLoader " + LoaderVersion, ForeColor = Color.FromArgb(117, 128, 148), Font = new Font("Segoe UI", 8.5f), Location = new Point(431, 445), AutoSize = true };
            Controls.Add(hint); Controls.Add(status); Controls.Add(progress); Controls.Add(installButton); Controls.Add(version);
        }

        private Button MakeButton(string text, bool primary)
        {
            Button b = new Button { Text = text, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Font = new Font("Segoe UI Semibold", 10f), ForeColor = Color.White, BackColor = primary ? accent : Color.FromArgb(43, 52, 70) };
            b.FlatAppearance.BorderSize = 0; b.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(255, 105, 78) : Color.FromArgb(56, 68, 89); return b;
        }

        private void StartDrag(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Left) dragStart = e.Location; }
        private void Drag(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Left) { Point p = PointToScreen(e.Location); Location = new Point(p.X - dragStart.X, p.Y - dragStart.Y); } }
        private void Browse(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select the folder containing Red Life.exe"; dialog.ShowNewFolderButton = false;
                if (Directory.Exists(pathBox.Text)) dialog.SelectedPath = pathBox.Text;
                if (dialog.ShowDialog(this) == DialogResult.OK) pathBox.Text = dialog.SelectedPath;
            }
        }

        private void Install(object sender, EventArgs e)
        {
            string folder = pathBox.Text.Trim().Trim('"');
            if (!File.Exists(Path.Combine(folder, "Red Life.exe")) || !Directory.Exists(Path.Combine(folder, "Red Life_Data"))) { MessageBox.Show(this, "Select the Red Life folder containing Red Life.exe and Red Life_Data.", "Game folder not found", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            foreach (Process process in Process.GetProcessesByName("Red Life"))
            {
                MessageBox.Show(this, "Close Red Life before installing the mod.", "Game is running", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            installButton.Enabled = false; progress.Visible = true; progress.MarqueeAnimationSpeed = 24;
            status.Text = "Preparing installation…";
            BackgroundWorker worker = new BackgroundWorker();
            worker.DoWork += delegate(object s, DoWorkEventArgs args) { InstallFiles(folder); };
            worker.RunWorkerCompleted += delegate(object s, RunWorkerCompletedEventArgs args)
            {
                progress.MarqueeAnimationSpeed = 0; progress.Visible = false; installButton.Enabled = true;
                if (args.Error != null) { status.Text = "Installation failed"; MessageBox.Show(this, args.Error.GetBaseException().Message, "Installation failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                else { status.Text = "Installation complete"; MessageBox.Show(this, "Wrench Menu is installed. Start Red Life and press F1 in game.", "All set", MessageBoxButtons.OK, MessageBoxIcon.Information); }
            };
            worker.RunWorkerAsync();
        }

        private static void InstallFiles(string gameFolder)
        {
            // Keep an existing MelonLoader setup intact. On a clean game folder, install the pinned official x64 release.
            if (!(File.Exists(Path.Combine(gameFolder, "version.dll")) && Directory.Exists(Path.Combine(gameFolder, "MelonLoader"))))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                string temp = Path.Combine(Path.GetTempPath(), "WrenchMenuSetup-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(temp);
                try
                {
                    string zipPath = Path.Combine(temp, "MelonLoader.x64.zip");
                    using (WebClient client = new WebClient()) client.DownloadFile(LoaderUrl, zipPath);
                    string staging = Path.Combine(temp, "payload"); Directory.CreateDirectory(staging);
                    using (ZipArchive archive = ZipFile.OpenRead(zipPath))
                    {
                        string root = Path.GetFullPath(staging) + Path.DirectorySeparatorChar;
                        foreach (ZipArchiveEntry entry in archive.Entries)
                        {
                            string destination = Path.GetFullPath(Path.Combine(staging, entry.FullName.Replace('/', Path.DirectorySeparatorChar)));
                            if (!destination.StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("The MelonLoader archive contains an invalid path.");
                            if (entry.FullName.EndsWith("/", StringComparison.Ordinal) || entry.FullName.EndsWith("\\", StringComparison.Ordinal)) { Directory.CreateDirectory(destination); continue; }
                            Directory.CreateDirectory(Path.GetDirectoryName(destination)); entry.ExtractToFile(destination, true);
                        }
                    }
                    string version = Path.Combine(staging, "version.dll"); string loader = Path.Combine(staging, "MelonLoader");
                    if (!File.Exists(version) || !Directory.Exists(loader)) throw new InvalidDataException("The official archive did not contain the expected MelonLoader files.");
                    File.Copy(version, Path.Combine(gameFolder, "version.dll"), true);
                    CopyDirectory(loader, Path.Combine(gameFolder, "MelonLoader"));
                }
                finally { try { Directory.Delete(temp, true); } catch { } }
            }

            string mods = Path.Combine(gameFolder, "Mods"); Directory.CreateDirectory(mods);
            string modPath = Path.Combine(mods, "WrenchMenu.dll");
            using (Stream input = Assembly.GetExecutingAssembly().GetManifestResourceStream("WrenchMenu.dll"))
            {
                if (input == null) throw new InvalidOperationException("Installer is missing its embedded WrenchMenu.dll.");
                using (FileStream output = new FileStream(modPath, FileMode.Create, FileAccess.Write, FileShare.None)) input.CopyTo(output);
            }
        }

        private static void CopyDirectory(string source, string destination)
        {
            Directory.CreateDirectory(destination);
            foreach (string file in Directory.GetFiles(source)) File.Copy(file, Path.Combine(destination, Path.GetFileName(file)), true);
            foreach (string directory in Directory.GetDirectories(source)) CopyDirectory(directory, Path.Combine(destination, Path.GetFileName(directory)));
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new InstallerForm());
        }
    }
}
