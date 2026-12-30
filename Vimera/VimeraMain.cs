// ======================================================================================================
// Vimera - Hash Analysis Software
// © Copyright 2023-2027, Eray Türkay.
// Publisher: Türkaysoft
// Project Type: Open Source
// License: MIT License
// Website: https://turkaysoft.com
// GitHub: https://github.com/turkaysoft/vimera
// ======================================================================================================

using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TSUpdaterIntegration;
using Vimera.Properties;
// TS MODULES
using static Vimera.TSCrcChecksumModule;
using static Vimera.TSModules;
using FormsTimer = global::System.Windows.Forms.Timer;

namespace Vimera
{
    public partial class VimeraMain : Form
    {
        public VimeraMain()
        {
            InitializeComponent();
            // LANGUAGE SET TAGS
            // ==================
            arabicToolStripMenuItem.Tag = "ar";
            chineseToolStripMenuItem.Tag = "zh";
            englishToolStripMenuItem.Tag = "en";
            dutchToolStripMenuItem.Tag = "nl";
            frenchToolStripMenuItem.Tag = "fr";
            germanToolStripMenuItem.Tag = "de";
            hindiToolStripMenuItem.Tag = "hi";
            italianToolStripMenuItem.Tag = "it";
            japaneseToolStripMenuItem.Tag = "ja";
            koreanToolStripMenuItem.Tag = "ko";
            polishToolStripMenuItem.Tag = "pl";
            portugueseToolStripMenuItem.Tag = "pt";
            russianToolStripMenuItem.Tag = "ru";
            spanishToolStripMenuItem.Tag = "es";
            turkishToolStripMenuItem.Tag = "tr";
            // LANGUAGE SET EVENTS
            // ==================
            arabicToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            chineseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            englishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            dutchToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            frenchToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            germanToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            hindiToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            italianToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            japaneseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            koreanToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            polishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            portugueseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            russianToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            spanishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            turkishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            // DYNAMIC THEME LISTENER
            // ==================
            SystemEvents.UserPreferenceChanged += SystemEvents_UserPreferenceChanged;
        }
        // GLOBAL VARIABLES
        // ======================================================================================================
        public static string lang, lang_path;
        public static int theme, themeSystem;
        // VARIABLES
        // ======================================================================================================
        int menu_btns = 1, menu_rp = 1, startup_status, context_menu_status;
        // CONTEXT MENU IPC BUFFER (classic right-click -> single instance aggregation)
        // ======================================================================================================
        // All batches are enqueued and dispatched on the UI thread. Only adjacent
        // requests for the same algorithm may share a batch.
        private readonly LinkedList<TSContextMenuModule.CtxLaunchArgs> ctx_batches =
            new LinkedList<TSContextMenuModule.CtxLaunchArgs>();
        private bool ctx_dispatching;
        private FormsTimer ctx_aggregator;
        private volatile bool ctx_pipe_running;
        private CancellationTokenSource ctx_pipe_cancellation;
        private Task ctx_pipe_task;
        private bool ctx_completing;
        // HASH ALGORITHMS
        // ======================================================================================================
        private readonly HashSet<string> validExtensions = new HashSet<string>(
            new[] { ".txt", ".csv", ".xml", ".json", ".md" }.Concat(
                TSContextMenuModule.HashDefs.Select(def => def.Extension)), StringComparer.OrdinalIgnoreCase);
        // FILE HASH
        // ======================================================================================================
        int file_hash_algorithm_mode, file_hash_preloader = 0, file_hash_cancel_async = 0;
        private int file_hash_run_mode = -1;
        private int file_hash_result_mode = -1;
        private readonly Stopwatch file_hash_stopwatch = new Stopwatch();
        private FormsTimer file_hash_ui_timer;
        // ======================================================================================================
        // COLOR MODES / Index Mode | 0 = Dark - 1 = Light
        readonly List<Color> btn_colors_active = new List<Color>() { Color.Transparent };
        static readonly List<Color> header_colors = new List<Color>() { Color.Transparent, Color.Transparent, Color.Transparent };
        // HEADER SETTINGS
        // ======================================================================================================
        private class HeaderMenuColors : ToolStripProfessionalRenderer
        {
            public HeaderMenuColors() : base(new HeaderColors()) { }
            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e) { e.ArrowColor = header_colors[1]; base.OnRenderArrow(e); }
            protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float dpiScale = TSDpiHelper.Scale(g.DpiX);
                Rectangle rect = e.ImageRectangle;
                using (Pen anti_alias_pen = new Pen(header_colors[2], 2.2f * dpiScale))
                {
                    anti_alias_pen.StartCap = LineCap.Round;
                    anti_alias_pen.EndCap = LineCap.Round;
                    anti_alias_pen.LineJoin = LineJoin.Round;
                    PointF p1 = new PointF(rect.Left + rect.Width * 0.18f, rect.Top + rect.Height * 0.52f);
                    PointF p2 = new PointF(rect.Left + rect.Width * 0.38f, rect.Top + rect.Height * 0.72f);
                    PointF p3 = new PointF(rect.Left + rect.Width * 0.78f, rect.Top + rect.Height * 0.28f);
                    g.DrawLines(anti_alias_pen, new[] { p1, p2, p3 });
                }
            }
        }
        private class HeaderColors : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => header_colors[0];
            public override Color MenuStripGradientEnd => header_colors[0];
            public override Color MenuItemSelected => header_colors[0];
            public override Color ToolStripDropDownBackground => header_colors[0];
            public override Color ImageMarginGradientBegin => header_colors[0];
            public override Color ImageMarginGradientEnd => header_colors[0];
            public override Color ImageMarginGradientMiddle => header_colors[0];
            public override Color MenuItemSelectedGradientBegin => header_colors[0];
            public override Color MenuItemSelectedGradientEnd => header_colors[0];
            public override Color MenuItemPressedGradientBegin => header_colors[0];
            public override Color MenuItemPressedGradientMiddle => header_colors[0];
            public override Color MenuItemPressedGradientEnd => header_colors[0];
            public override Color MenuItemBorder => header_colors[0];
            public override Color CheckBackground => header_colors[0];
            public override Color ButtonSelectedBorder => header_colors[0];
            public override Color CheckSelectedBackground => header_colors[0];
            public override Color CheckPressedBackground => header_colors[0];
            public override Color MenuBorder => header_colors[0];
            public override Color SeparatorLight => header_colors[1];
            public override Color SeparatorDark => header_colors[1];
        }
        // UI DPI (shared standard: TSDpiHelper)
        // ======================================================================================================
        private void ApplyDpiScaling()
        {
            if (IsDisposed || Disposing) return;
            try
            {
                ScaleMainTables();
                TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi);
                try
                {
                    int btn_dpi_height = FileHashAlgorithmSelect.Height;
                    FileHashExportHashsBtn.Height = btn_dpi_height;
                    FileHashSelectFileBtn.Height = btn_dpi_height;
                    FileHashCompareBtn.Height = FileHashSizer.Height;
                }
                catch { }
            }
            catch (Exception) { }
        }
        private void ScaleMainTables(int dpiOverride = 0)
        {
            try
            {
                TSDpiHelper.ScaleDataGridView(FileHashDGV, new[] { 250, 100 }, 32, dpiOverride: dpiOverride);
            }
            catch (Exception) { }
        }
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                this.SuspendLayout();
                ApplyDpiScaling();
                if (e.DeviceDpiNew != e.DeviceDpiOld)
                    Theme_engine(theme);
                MainContent?.PerformLayout();
                try { MainContent?.SelectedTab?.Invalidate(true); } catch { }
                this.ResumeLayout(true);
                this.PerformLayout();
                this.Invalidate(true);
            }
            catch (Exception) { }
        }
        // LOAD SOFTWARE SETTINGS
        // ======================================================================================================
        private void InitializeHashSelectors()
        {
            foreach (var definition in TSContextMenuModule.HashDefs)
                FileHashAlgorithmSelect.Items.Add(definition.Display);
            FileHashAlgorithmSelect.SelectedIndex = 3;
            TextHashAlgorithmSelect.Items.Add(new TSGetLangs(lang_path).TSReadLangs("TextHashTool", "tht_binary"));
            TextHashAlgorithmSelect.Items.Add("Base64");
            foreach (var definition in TSContextMenuModule.HashDefs)
            {
                if (definition.Mode == 2)
                    TextHashAlgorithmSelect.Items.Add("RIPEMD-160");
                TextHashAlgorithmSelect.Items.Add(definition.Display);
            }
            TextHashAlgorithmSelect.SelectedIndex = 6;
        }
        private void RunSoftwareEngine()
        {
            try
            {
                ApplyDpiScaling();
                foreach (TabPage tp in MainContent.TabPages)
                {
                    try { _ = tp.Handle; } catch { }
                }
                // FILE HASH PRELOAD
                // ======================================================================================================
                InitializeHashSelectors();
                // DVG
                var initialLanguage = new TSGetLangs(lang_path);
                FileHashDGV.Columns.Add("FileHash", initialLanguage.TSReadLangs("FileHashTool", "fht_file_path"));
                FileHashDGV.Columns.Add("TextHash", initialLanguage.TSReadLangs("FileHashTool", "fht_file_size"));
                FileHashDGV.Columns.Add("HashCompare", initialLanguage.TSReadLangs("FileHashTool", "fht_hash_value"));
                foreach (DataGridViewColumn OSD_Column in FileHashDGV.Columns)
                {
                    OSD_Column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
                // DGV WIDTH - HEIGHT - PADDING (applied after columns are created)
                // ======================================================================================================
                ApplyDpiScaling();
                FileHashDGV.ClearSelection();
                // TEXT HASH PRELOAD
                // ======================================================================================================

                TextHashSaltingLocateMode.Items.Add(initialLanguage.TSReadLangs("TextHashTool", "tht_add_to_start"));
                TextHashSaltingLocateMode.Items.Add(initialLanguage.TSReadLangs("TextHashTool", "tht_add_to_end"));
                TextHashSaltingLocateMode.Items.Add(initialLanguage.TSReadLangs("TextHashTool", "tht_add_to_between"));
                TextHashSaltingLocateMode.SelectedIndex = 0;
            }
            catch (Exception) { }
            // DOUBLE BUFFERS
            // ======================================================================================================
            typeof(DataGridView).InvokeMember("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty, null, FileHashDGV, new object[] { true });
            // THEME - LANG - VIEW MODE PRELOADER
            // ======================================================================================================
            TSSettingsModule software_read_settings = new TSSettingsModule(ts_sf);
            //
            int theme_mode = int.TryParse(software_read_settings.TSReadSettings(ts_settings_container, "ThemeStatus"), out int the_status) && (the_status == 0 || the_status == 1 || the_status == 2) ? the_status : 1;
            if (theme_mode == 2) { themeSystem = 2; Theme_engine(TSThemeModeHelper.GetSystemTheme(2)); } else Theme_engine(theme_mode);
            darkThemeToolStripMenuItem.Checked = theme_mode == 0;
            lightThemeToolStripMenuItem.Checked = theme_mode == 1;
            systemThemeToolStripMenuItem.Checked = theme_mode == 2;
            //
            string lang_mode = software_read_settings.TSReadSettings(ts_settings_container, "LanguageStatus");
            var languageFiles = new Dictionary<string, (object langResource, ToolStripMenuItem menuItem, bool fileExists)>{
                { "ar", (ts_lang_ar, arabicToolStripMenuItem, File.Exists(ts_lang_ar)) },
                { "zh", (ts_lang_zh, chineseToolStripMenuItem, File.Exists(ts_lang_zh)) },
                { "en", (ts_lang_en, englishToolStripMenuItem, File.Exists(ts_lang_en)) },
                { "nl", (ts_lang_nl, dutchToolStripMenuItem, File.Exists(ts_lang_nl)) },
                { "fr", (ts_lang_fr, frenchToolStripMenuItem, File.Exists(ts_lang_fr)) },
                { "de", (ts_lang_de, germanToolStripMenuItem, File.Exists(ts_lang_de)) },
                { "hi", (ts_lang_hi, hindiToolStripMenuItem, File.Exists(ts_lang_hi)) },
                { "it", (ts_lang_it, italianToolStripMenuItem, File.Exists(ts_lang_it)) },
                { "ja", (ts_lang_ja, japaneseToolStripMenuItem, File.Exists(ts_lang_ja)) },
                { "ko", (ts_lang_ko, koreanToolStripMenuItem, File.Exists(ts_lang_ko)) },
                { "pl", (ts_lang_pl, polishToolStripMenuItem, File.Exists(ts_lang_pl)) },
                { "pt", (ts_lang_pt, portugueseToolStripMenuItem, File.Exists(ts_lang_pt)) },
                { "ru", (ts_lang_ru, russianToolStripMenuItem, File.Exists(ts_lang_ru)) },
                { "es", (ts_lang_es, spanishToolStripMenuItem, File.Exists(ts_lang_es)) },
                { "tr", (ts_lang_tr, turkishToolStripMenuItem, File.Exists(ts_lang_tr)) },
            };
            foreach (var langLoader in languageFiles) { langLoader.Value.menuItem.Enabled = langLoader.Value.fileExists; }
            var (langResource, selectedMenuItem, _) = languageFiles.ContainsKey(lang_mode) ? languageFiles[lang_mode] : languageFiles["en"];
            Lang_engine(Convert.ToString(langResource), lang_mode);
            selectedMenuItem.Checked = true;
            //
            string startup_mode = software_read_settings.TSReadSettings(ts_settings_container, "StartupStatus");
            startup_status = int.TryParse(startup_mode, out int str_status) && (str_status == 0 || str_status == 1) ? str_status : 0;
            WindowState = startup_status == 1 ? FormWindowState.Maximized : FormWindowState.Normal;
            windowedToolStripMenuItem.Checked = startup_status == 0;
            fullScreenToolStripMenuItem.Checked = startup_status == 1;
            //
            string context_menu_mode = software_read_settings.TSReadSettings(ts_settings_container, "ContextMenuStatus");
            context_menu_status = int.TryParse(context_menu_mode, out int cms_status) && (cms_status == 0 || cms_status == 1) ? cms_status : 0;
            contextMenuOffToolStripMenuItem.Checked = context_menu_status == 0;
            contextMenuOnToolStripMenuItem.Checked = context_menu_status == 1;
        }
        // LOAD
        // ====================================================================================================== 
        private void Vimera_Load(object sender, EventArgs e)
        {
            Text = TS_VersionEngine.TS_SoftwareVersion(0);
            HeaderMenu.Cursor = Cursors.Hand;
            // LOAD MODULE
            RunSoftwareEngine();
            // CONTEXT MENU INTEGRATION (registry repair + pipe server + startup args)
            InitContextMenuIntegration();
            // SOFTWARE UPDATE CHECK NATIVE
            // ====================================
            try { _ = Software_update_check(0); } catch (Exception) { }
        }
        // ======================================================================================================
        // FILE HASH
        // ======================================================================================================
        // FILE HASH HASH ALGORITHM SELECT CHANGED INDEX
        // ======================================================================================================
        private void FileHashAlgorithmSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            file_hash_algorithm_mode = FileHashAlgorithmSelect.SelectedIndex;
            if (file_hash_preloader == 1 && !scanningFiles && !FileHash_BG_Worker.IsBusy)
            {
                FileHashStartBtn.Enabled = FileHashDGV.Rows.Count > 0;
            }
        }
        // FILE HASH DRAG ENTER FUNCTION
        // ======================================================================================================
        private void FileHashPanel_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop, false))
            {
                e.Effect = DragDropEffects.All;
            }
        }
        // FILE HASH DRAG AND DROP PROCESS
        // ======================================================================================================
        private async void FileHashPanel_DragDrop(object sender, DragEventArgs e)
        {
            if (!scanningFiles && !FileHash_BG_Worker.IsBusy && e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                try
                {
                    var select_files = (string[])e.Data.GetData(DataFormats.FileDrop);
                    File_select_clear_function();
                    await File_hash_process_paths(select_files);
                }
                catch (Exception) { }
            }
        }
        // FILE HASH CLIPBOARD PASTE PROCESS (CTRL+V)
        // ======================================================================================================
        private bool File_hash_paste_clipboard()
        {
            try
            {
                if (scanningFiles || FileHash_BG_Worker.IsBusy || !Clipboard.ContainsFileDropList())
                    return false;
                var paste_files = Clipboard.GetFileDropList();
                if (paste_files == null || paste_files.Count == 0)
                    return false;
                File_select_clear_function();
                _ = File_hash_process_paths(paste_files.Cast<string>());
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        // FILE HASH PROCESS SELECTED PATHS (SHARED BY DRAG & DROP AND CLIPBOARD PASTE)
        // ======================================================================================================
        private sealed class HashFileEntry
        {
            internal string Path, Expected;
            internal long Size;
            internal int Mode = -1;
            internal bool Conflict;
        }
        private sealed class HashScan
        {
            internal readonly Dictionary<string, HashFileEntry> Entries = new Dictionary<string, HashFileEntry>(StringComparer.OrdinalIgnoreCase);
            internal int Skipped, ManifestMode = -1;
            internal HashFileEntry[] SortedEntries;
        }
        private readonly Dictionary<string, HashFileEntry> selectedFiles = new Dictionary<string, HashFileEntry>(StringComparer.OrdinalIgnoreCase);
        private const int MaxScanFiles = 50000;
        private const int MaxScanDirectories = 50000;
        private static readonly int[] DigestLengths = { 8, 16, 32, 40, 64, 96, 128, 64, 96, 128, 16, 128 };
        private bool scanningFiles, closeAfterFileOperation, fileDialogActive;
        private CancellationTokenSource scanCancellation;
        private static bool IsDigest(string value, int mode)
        {
            return TSContextMenuModule.IsFileHashMode(mode) && value != null && value.Length == DigestLengths[mode] &&
                value.All(c => (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F'));
        }
        private static void AddScanEntry(HashScan scan, string path, string expected = null, int mode = -1)
        {
            try
            {
                path = Path.GetFullPath(path);
                if (scan.Entries.TryGetValue(path, out HashFileEntry old))
                {
                    if (expected != null)
                    {
                        if (old.Expected == null) { old.Expected = expected; old.Mode = mode; }
                        else if (old.Mode != mode || !string.Equals(old.Expected, expected, StringComparison.OrdinalIgnoreCase)) old.Conflict = true;
                    }
                    return;
                }
                if (scan.Entries.Count >= MaxScanFiles) { scan.Skipped++; return; }
                var info = new FileInfo(path);
                if (!info.Exists || (info.Attributes & FileAttributes.ReparsePoint) != 0) { scan.Skipped++; return; }
                scan.Entries.Add(path, new HashFileEntry { Path = path, Size = info.Length, Expected = expected, Mode = mode });
            }
            catch (Exception ex) { Debug.WriteLine(ex); scan.Skipped++; }
        }
        private static void ReadChecksum(HashScan scan, string filePath, CancellationToken token)
        {
            int mode = Array.FindIndex(TSContextMenuModule.HashDefs, d => string.Equals(d.Extension, Path.GetExtension(filePath), StringComparison.OrdinalIgnoreCase));
            if (mode < 0) { scan.Skipped++; return; }
            try
            {
                var info = new FileInfo(filePath);
                if (!info.Exists || (info.Attributes & FileAttributes.ReparsePoint) != 0 || info.Length > 16L * 1024 * 1024) { scan.Skipped++; return; }
                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var reader = new StreamReader(stream, new UTF8Encoding(false, true), true))
                {
                    string line;
                    int lines = 0;
                    while ((line = reader.ReadLine()) != null)
                    {
                        token.ThrowIfCancellationRequested();
                        if (++lines > MaxScanFiles) { scan.Skipped++; break; }
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        var match = Regex.Match(line, @"^([0-9a-fA-F]+)[ \t]+(\*?)(.+)$");
                        if (!match.Success || !IsDigest(match.Groups[1].Value, mode)) { scan.Skipped++; continue; }
                        string target = match.Groups[3].Value;
                        try
                        {
                            if (!Path.IsPathRooted(target)) target = Path.Combine(info.DirectoryName, target);
                            AddScanEntry(scan, target, match.Groups[1].Value, mode);
                            if (scan.ManifestMode < 0) scan.ManifestMode = mode;
                        }
                        catch (Exception ex) { Debug.WriteLine(ex); scan.Skipped++; }
                    }
                }
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex) { Debug.WriteLine(ex); scan.Skipped++; }
        }
        private static HashScan ScanFiles(IEnumerable<string> paths, bool importChecksums, CancellationToken token)
        {
            var scan = new HashScan();
            var pending = new Stack<string>(paths.Reverse());
            var directories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int visited = 0;
            while (pending.Count > 0)
            {
                token.ThrowIfCancellationRequested();
                if (++visited > MaxScanFiles + MaxScanDirectories || scan.Entries.Count >= MaxScanFiles) { scan.Skipped++; break; }
                string path = pending.Pop();
                try
                {
                    path = Path.GetFullPath(path);
                    var attributes = File.GetAttributes(path);
                    if ((attributes & FileAttributes.ReparsePoint) != 0) { scan.Skipped++; continue; }
                    if ((attributes & FileAttributes.Directory) != 0)
                    {
                        if (!directories.Add(path)) continue;
                        if (directories.Count > MaxScanDirectories) { scan.Skipped++; break; }
                        // Enumerate one directory at a time. A denied folder cannot discard accessible siblings.
                        foreach (string child in Directory.EnumerateFileSystemEntries(path))
                        {
                            token.ThrowIfCancellationRequested();
                            if (pending.Count >= MaxScanFiles + MaxScanDirectories) { scan.Skipped++; break; }
                            try
                            {
                                if ((File.GetAttributes(child) & (FileAttributes.Hidden | FileAttributes.System)) == 0) pending.Push(child);
                            }
                            catch (Exception ex) { Debug.WriteLine(ex); scan.Skipped++; }
                        }
                    }
                    else if (importChecksums && TSContextMenuModule.HashDefs.Any(d => string.Equals(d.Extension, Path.GetExtension(path), StringComparison.OrdinalIgnoreCase)))
                    {
                        ReadChecksum(scan, path, token);
                    }
                    else AddScanEntry(scan, path);
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex) { Debug.WriteLine(ex); scan.Skipped++; }
            }
            scan.SortedEntries = scan.Entries.Values.OrderBy(item => TSNaturalSortKey(item.Path)).ToArray();
            return scan;
        }
        private void AddFileEntry(HashFileEntry entry)
        {
            if (selectedFiles.ContainsKey(entry.Path)) return;
            selectedFiles.Add(entry.Path, entry);
            int index = FileHashDGV.Rows.Add(entry.Path, TS_FormatSize(entry.Size));
            FileHashDGV.Rows[index].Tag = entry;
        }
        private async Task ApplyScanAsync(HashScan scan, bool selectManifestMode, CancellationToken token)
        {
            if (selectManifestMode && scan.ManifestMode >= 0) FileHashAlgorithmSelect.SelectedIndex = scan.ManifestMode;
            var entries = scan.SortedEntries ?? scan.Entries.Values.ToArray();
            for (int start = 0; start < entries.Length; start += 256)
            {
                token.ThrowIfCancellationRequested();
                if (IsDisposed || Disposing) return;
                FileHashDGV.SuspendLayout();
                try
                {
                    for (int i = start; i < Math.Min(start + 256, entries.Length); i++) AddFileEntry(entries[i]);
                }
                finally { FileHashDGV.ResumeLayout(false); }
                if (start + 256 < entries.Length) await Task.Delay(1);
            }
            FileHashRowsTotalSize();
            FileHashDGV.ClearSelection();
        }
        private async Task<bool> File_hash_process_paths(IEnumerable<string> select_paths, bool importChecksums = true)
        {
            if (scanningFiles || FileHash_BG_Worker.IsBusy || closeAfterFileOperation) return false;
            scanningFiles = true;
            var cancellation = new CancellationTokenSource();
            scanCancellation = cancellation;
            FileHashSelectFileBtn.Enabled = FileHashStartBtn.Enabled = FileHashAlgorithmSelect.Enabled = false;
            FileHashStopBtn.Enabled = true;
            FileHashPanel.AllowDrop = false;
            try
            {
                var paths = select_paths.ToArray();
                var scan = await Task.Run(() => ScanFiles(paths, importChecksums, cancellation.Token));
                if (IsDisposed || Disposing || cancellation.IsCancellationRequested) return false;
                await ApplyScanAsync(scan, importChecksums, cancellation.Token);
                cancellation.Token.ThrowIfCancellationRequested();
                if (scan.Skipped > 0)
                {
                    var langReader = new TSGetLangs(lang_path);
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(langReader.TSReadLangs("FileHashTool", "fht_scan_skipped"), scan.Skipped));
                }
                return FileHashDGV.Rows.Count > 0;
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed && !Disposing) { File_select_clear_function(); FileHashRowsTotalSize(); }
                return false;
            }
            finally
            {
                scanCancellation = null;
                cancellation.Dispose();
                scanningFiles = false;
                if (!IsDisposed && !Disposing)
                {
                    FileHashSelectFileBtn.Enabled = FileHashAlgorithmSelect.Enabled = true;
                    FileHashStartBtn.Enabled = FileHashDGV.Rows.Count > 0;
                    FileHashStopBtn.Enabled = false;
                    FileHashPanel.AllowDrop = true;
                    if (closeAfterFileOperation) BeginInvoke(new Action(Close));
                    else ScheduleCtxDispatch();
                }
            }
        }
        private async void FileHashSelectFileBtn_Click(object sender, EventArgs e)
        {
            if (scanningFiles || FileHash_BG_Worker.IsBusy || fileDialogActive) return;
            fileDialogActive = true;
            try
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                using (var select_file = new OpenFileDialog())
                {
                    select_file.Filter = software_lang.TSReadLangs("FileHashTool", "fht_all_files") + " (*.*)|*.*";
                    select_file.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    select_file.Title = Application.ProductName + " - " + software_lang.TSReadLangs("FileHashTool", "fht_file_select_notification");
                    select_file.Multiselect = true;
                    if (select_file.ShowDialog() == DialogResult.OK)
                    {
                        File_select_clear_function();
                        await File_hash_process_paths(select_file.FileNames);
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine(ex); }
            finally { fileDialogActive = false; ScheduleCtxDispatch(); }
        }
        private void FileHashRowsTotalSize()
        {
            FileHashSizer.Visible = true;
            FileHashSizer.Text = TS_FormatSize(selectedFiles.Values.Sum(entry => (double)entry.Size));
        }

        // FILE HASH FILE SELECT CLEAR FUNCTION
        // ======================================================================================================
        private void File_select_clear_function()
        {
            FileHashDGV.Rows.Clear();
            selectedFiles.Clear();
            lastRun = null;
            file_hash_result_mode = -1;
            FileHashStartBtn.Enabled = false;
            FileHashCompareTextBox.Visible = false;
            FileHashCompareTextBox.Enabled = false;
            FileHashCompareTextBox.Text = string.Empty;
            FileHashCompareBtn.Visible = false;
            FileHashCompareBtn.Enabled = false;
            FileHashUpperHashMode.Visible = false;
            FileHashUpperHashMode.Checked = false;
            FileHashExportHashsBtn.Visible = false;
            FileHashTimer.Visible = false;
        }
        // FILE HASH ASYNC ALGORITHM
        // ======================================================================================================
        private sealed class HashRun
        {
            internal HashFileEntry[] Entries;
            internal string[] Digests;
            internal int[] Status;
            internal int Mode;
        }
        private HashRun activeRun, lastRun;
        private void FileHash_BG_Worker_DoWork(object sender, DoWorkEventArgs e)
        {
            var run = (HashRun)e.Argument;
            int processed = 0;
            object progressLock = new object();
            var progressClock = Stopwatch.StartNew();
            Parallel.For(0, run.Entries.Length, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Math.Min(4, Environment.ProcessorCount)) },
                () => new byte[128 * 1024], (index, state, buffer) =>
                {
                    if (FileHash_BG_Worker.CancellationPending) { state.Stop(); return buffer; }
                    var item = run.Entries[index];
                    try
                    {
                        if (item.Conflict || (item.Expected != null && item.Mode != run.Mode)) { run.Status[index] = 1; }
                        else
                        {
                            using (var file = new FileStream(item.Path, FileMode.Open, FileAccess.Read, FileShare.Read, 128 * 1024, FileOptions.SequentialScan))
                            using (var hasher = GetHashAlgorithm(run.Mode))
                            {
                                if (hasher == null || (File.GetAttributes(item.Path) & FileAttributes.ReparsePoint) != 0) throw new IOException();
                                int bytes;
                                while ((bytes = file.Read(buffer, 0, buffer.Length)) > 0)
                                {
                                    if (FileHash_BG_Worker.CancellationPending) { state.Stop(); return buffer; }
                                    hasher.TransformBlock(buffer, 0, bytes, null, 0);
                                }
                                if (FileHash_BG_Worker.CancellationPending) { state.Stop(); return buffer; }
                                hasher.TransformFinalBlock(buffer, 0, 0);
                                string digest = HashStringRotate(hasher.Hash);
                                if (!IsDigest(digest, run.Mode)) throw new InvalidDataException();
                                run.Digests[index] = digest;
                                run.Status[index] = item.Expected == null || string.Equals(item.Expected, digest, StringComparison.OrdinalIgnoreCase) ? 0 : 2;
                            }
                        }
                    }
                    catch (Exception ex) { Debug.WriteLine(ex); run.Digests[index] = null; run.Status[index] = 1; }
                    lock (progressLock)
                    {
                        processed++;
                        if (processed == run.Entries.Length || progressClock.ElapsedMilliseconds >= 50)
                        {
                            FileHash_BG_Worker.ReportProgress((int)((long)processed * 100 / run.Entries.Length));
                            progressClock.Restart();
                        }
                    }
                    return buffer;
                }, buffer => { });
            if (FileHash_BG_Worker.CancellationPending) e.Cancel = true;
        }

        // HASH ALGORITHM SELECTION METHOD
        private HashAlgorithm GetHashAlgorithm(int algorithmMode)
        {
            switch (algorithmMode)
            {
                case 0: return new TSCrc32();
                case 1: return new TSCrc64();
                case 2: return MD5.Create();
                case 3: return SHA1.Create();
                case 4: return SHA256.Create();
                case 5: return SHA384.Create();
                case 6: return SHA512.Create();
                case 7: return new TSSha3(256);
                case 8: return new TSSha3(384);
                case 9: return new TSSha3(512);
                case 10: return new TSXxHash64();
                case 11: return new TSBlake2b512();
                default: return null;
            }
        }
        // FILE HASH PROCESS CHANGED
        // ======================================================================================================
        private void FileHash_BG_Worker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            Text = TS_VersionEngine.TS_SoftwareVersion(0) + " - " + "%" + e.ProgressPercentage;
            FileHashLoadFE_Panel.Width = e.ProgressPercentage * FileHashLoadBG_Panel.Width / 100;
        }
        // FILE HASH PROCESS RUNWORKER COMPLETED
        // ======================================================================================================
        private void FileHash_BG_Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Error != null) Debug.WriteLine(e.Error);
            if (e.Cancelled) file_hash_cancel_async = 1;
            CompleteFileHashRun(message => TS_MessageBoxEngine.TS_MessageBox(this, lastRun != null && lastRun.Status.All(status => status == 0) ? 1 : 2, message));
        }
        private void CompleteFileHashRun(Action<string> showResult)
        {
            var software_lang = new TSGetLangs(lang_path);
            Text = TS_VersionEngine.TS_SoftwareVersion(0);
            StopFileHashTimer();
            UpdateFileHashTimer();
            var run = activeRun;
            activeRun = null;
            if (IsDisposed || Disposing) return;
            ctx_completing = true;
            try
            {
                if (file_hash_cancel_async == 1 || run == null || closeAfterFileOperation)
                {
                    lastRun = null;
                    file_hash_result_mode = -1;
                    File_hash_disabled_ui_cancel_async();
                    if (!closeAfterFileOperation) showResult(software_lang.TSReadLangs("FileHashTool", "fht_hash_cancel"));
                }
                else
                {
                    lastRun = run;
                    file_hash_result_mode = run.Mode;
                    int success = 0, failed = 0, mismatch = 0, remaining = 0;
                    for (int i = 0; i < run.Entries.Length; i++)
                    {
                        int status = run.Status[i];
                        if (status == 0) success++;
                        else if (status == 1) failed++;
                        else if (status == 2) mismatch++;
                        else remaining++;
                        var cell = FileHashDGV.Rows[i].Cells[2];
                        var entry = run.Entries[i];
                        cell.Value = DisplayHashResult(run, i, software_lang);
                        if (entry.Expected != null)
                        {
                            string reason = entry.Conflict ? software_lang.TSReadLangs("FileHashTool", "fht_manifest_conflict") :
                                entry.Mode != run.Mode ? software_lang.TSReadLangs("FileHashTool", "fht_manifest_wrong_mode") :
                                status == 0 ? software_lang.TSReadLangs("FileHashTool", "fht_hash_match") :
                                status == 2 ? software_lang.TSReadLangs("FileHashTool", "fht_hash_not_match") : software_lang.TSReadLangs("FileHashTool", "fht_unreadable");
                            cell.ToolTipText = reason + Environment.NewLine + entry.Expected;
                        }
                    }
                    File_hash_enabled_ui();
                    showResult(success == run.Entries.Length ? software_lang.TSReadLangs("FileHashTool", "fht_hash_success") :
                        string.Format(software_lang.TSReadLangs("FileHashTool", "fht_result_summary"), success, failed, mismatch, remaining));
                }
            }
            finally
            {
                ctx_completing = false;
                if (closeAfterFileOperation && IsHandleCreated) { BeginInvoke(new Action(Close)); }
                else if (ctx_batches.Count > 0 && !IsDisposed && !Disposing && IsHandleCreated)
                {
                    try { BeginInvoke(new Action(FlushCtxBuffer)); } catch (InvalidOperationException) { }
                }
            }
        }
        private string DisplayHashResult(HashRun run, int index, TSGetLangs language)
        {
            var entry = run.Entries[index];
            if (entry.Conflict) return language.TSReadLangs("FileHashTool", "fht_manifest_conflict");
            if (entry.Expected != null && entry.Mode != run.Mode) return language.TSReadLangs("FileHashTool", "fht_manifest_wrong_mode");
            if (run.Digests[index] == null) return language.TSReadLangs("FileHashTool", "fht_unreadable");
            string digest = FileHashUpperHashMode.Checked ? run.Digests[index].ToUpperInvariant() : run.Digests[index];
            return run.Status[index] == 2 ? language.TSReadLangs("FileHashTool", "fht_hash_not_match") + " | " + digest : digest;
        }
        private string ResultDigest(int index)
        {
            if (lastRun == null || file_hash_result_mode != lastRun.Mode || index < 0 || index >= lastRun.Digests.Length ||
                lastRun.Status[index] != 0 || !IsDigest(lastRun.Digests[index], lastRun.Mode)) return null;
            return FileHashUpperHashMode.Checked ? lastRun.Digests[index].ToUpperInvariant() : lastRun.Digests[index];
        }

        // FILE HASH STRING GENERATE
        // ======================================================================================================
        private static string HashStringRotate(byte[] hash_bytes)
        {
            StringBuilder hash = new StringBuilder(256);
            foreach (byte be in hash_bytes)
            {
                hash.Append(be.ToString("X2").ToLower());
            }
            return hash.ToString();
        }
        // FILE HASH START BTN
        // ======================================================================================================
        private void FileHashStartBtn_Click(object sender, EventArgs e)
        {
            if (scanningFiles || closeAfterFileOperation || FileHash_BG_Worker.IsBusy || FileHashDGV.Rows.Count == 0 ||
                !TSContextMenuModule.IsFileHashMode(file_hash_algorithm_mode)) return;
            try
            {
                var entries = FileHashDGV.Rows.Cast<DataGridViewRow>().Select(row => (HashFileEntry)row.Tag).ToArray();
                if (entries.Any(entry => entry == null)) return;
                FileHashLoadFE_Panel.Width = 0;
                file_hash_cancel_async = 0;
                file_hash_run_mode = file_hash_algorithm_mode;
                file_hash_result_mode = -1;
                lastRun = null;
                foreach (DataGridViewRow row in FileHashDGV.Rows) { row.Cells[2].Value = null; row.Cells[2].ToolTipText = string.Empty; }
                activeRun = new HashRun { Entries = entries, Mode = file_hash_run_mode, Digests = new string[entries.Length], Status = Enumerable.Repeat(3, entries.Length).ToArray() };
                File_hash_disabled_ui();
                StartFileHashTimer();
                FileHash_BG_Worker.RunWorkerAsync(activeRun);
            }
            catch (Exception ex) { Debug.WriteLine(ex); activeRun = null; StopFileHashTimer(); File_hash_disabled_ui_cancel_async(); }
        }
        // FILE HASH STOP BTN
        // ======================================================================================================
        private void FileHashStopBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (scanningFiles) { scanCancellation?.Cancel(); return; }
                if (FileHash_BG_Worker.IsBusy) { FileHash_BG_Worker.CancelAsync(); file_hash_cancel_async = 1; }
            }
            catch (Exception) { }
        }
        // FILE HASH DISABLED UI
        // ======================================================================================================
        private void File_hash_disabled_ui()
        {
            FileHashStopBtn.Enabled = true;
            FileHashLoadBG_Panel.Visible = true;
            FileHashTimer.Visible = true;
            FileHashAlgorithmSelect.Enabled = false;
            FileHashSelectFileBtn.Enabled = false;
            FileHashStartBtn.Enabled = false;
            FileHashDGV.ClearSelection();
            FileHashPanel.AllowDrop = false;
            FileHashExportHashsBtn.Visible = false;
            FileHashCompareTextBox.Enabled = false;
            FileHashCompareBtn.Enabled = false;
            FileHashUpperHashMode.Visible = false;
        }
        // FILE HASH ENABLED UI
        // ======================================================================================================
        private void File_hash_enabled_ui()
        {
            FileHashStopBtn.Enabled = false;
            FileHashAlgorithmSelect.Enabled = true;
            FileHashSelectFileBtn.Enabled = true;
            bool hasResults = lastRun != null && lastRun.Status.Any(status => status == 0);
            FileHashUpperHashMode.Visible = hasResults;
            FileHashExportHashsBtn.Visible = hasResults;
            FileHashLoadBG_Panel.Visible = false;
            FileHashCompareTextBox.Visible = hasResults;
            FileHashCompareTextBox.Enabled = hasResults;
            FileHashCompareBtn.Visible = hasResults;
            FileHashCompareBtn.Enabled = hasResults && !string.IsNullOrWhiteSpace(FileHashCompareTextBox.Text);
            FileHashPanel.AllowDrop = true;

            if (WindowState == FormWindowState.Minimized)
            {
                WindowState = FormWindowState.Normal;
            }
            file_hash_preloader = 1;
        }
        // FILE HASH CANCEL ASYNC FILE HASH DISABLED UI
        // ======================================================================================================
        private void File_hash_disabled_ui_cancel_async()
        {
            file_hash_cancel_async = 0;
            FileHashStartBtn.Enabled = FileHashDGV.Rows.Count > 0;
            FileHashStopBtn.Enabled = false;
            FileHashTimer.Visible = false;
            FileHashCompareTextBox.Visible = FileHashCompareBtn.Visible = FileHashExportHashsBtn.Visible = FileHashUpperHashMode.Visible = false;
            FileHashCompareTextBox.Enabled = FileHashCompareBtn.Enabled = false;
            foreach (DataGridViewRow row in FileHashDGV.Rows) { row.Cells[2].Value = null; row.Cells[2].ToolTipText = string.Empty; }
            FileHashAlgorithmSelect.Enabled = true;
            FileHashSelectFileBtn.Enabled = true;
            FileHashLoadBG_Panel.Visible = false;
            FileHashPanel.AllowDrop = true;
            if (WindowState == FormWindowState.Minimized)
            {
                WindowState = FormWindowState.Normal;
            }
            file_hash_preloader = 1;
        }
        // FILE HASH VALUE UPPER & LOWER CASE FUNCTION
        // ======================================================================================================
        private void FileHashUpperHashMode_CheckedChanged(object sender, EventArgs e)
        {
            if (lastRun == null) return;
            var language = new TSGetLangs(lang_path);
            for (int i = 0; i < lastRun.Digests.Length; i++)
            {
                FileHashDGV.Rows[i].Cells[2].Value = DisplayHashResult(lastRun, i, language);
            }
        }
        // FILE HASH DGV CELL CLICK COPY HASH
        // ======================================================================================================
        private void FileHashDGV_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string digest = ResultDigest(e.RowIndex);
                if (digest != null)
                {
                    Clipboard.SetText(digest);
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, new TSGetLangs(lang_path).TSReadLangs("FileHashTool", "fht_hash_value_copy_success"));
                }
            }
            catch (Exception ex) { Debug.WriteLine(ex); }
        }
        // FILE HASH COMPARE BTN ENABLED CHECK MODE
        // ======================================================================================================
        private void FileHashCompareTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(FileHashCompareTextBox.Text))
            {
                FileHashCompareBtn.Enabled = true;
            }
            else
            {
                FileHashCompareBtn.Enabled = false;
            }
        }
        // FILE HASH COMPARE
        // ======================================================================================================
        private void FileHashCompareBtn_Click(object sender, EventArgs e)
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                if (FileHashDGV.SelectedRows.Count > 0)
                {
                    string generate_hash_value = ResultDigest(FileHashDGV.SelectedRows[0].Index);
                    string original_value = FileHashCompareTextBox.Text.Trim();
                    if (generate_hash_value == null || !IsDigest(original_value, file_hash_result_mode))
                    {
                        TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("FileHashTool", "fht_hash_select_notification"));
                        return;
                    }
                    if (string.Equals(original_value, generate_hash_value, StringComparison.OrdinalIgnoreCase))
                    {
                        TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("FileHashTool", "fht_hash_match"));
                    }
                    else
                    {
                        TS_MessageBoxEngine.TS_MessageBox(this, 3, software_lang.TSReadLangs("FileHashTool", "fht_hash_not_match"));
                    }
                    FileHashDGV.ClearSelection();
                }
                else
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("FileHashTool", "fht_hash_select_notification"));
                }
            }
            catch (Exception) { }
        }
        // FILE HASH TIMER
        // ======================================================================================================
        private void StartFileHashTimer()
        {
            if (file_hash_ui_timer == null)
            {
                if (components == null) components = new Container();
                file_hash_ui_timer = new FormsTimer(components) { Interval = 1000 };
                file_hash_ui_timer.Tick += (s, e) => UpdateFileHashTimer();
            }
            file_hash_stopwatch.Restart();
            UpdateFileHashTimer();
            file_hash_ui_timer.Start();
        }
        private void UpdateFileHashTimer()
        {
            TimeSpan elapsed = file_hash_stopwatch.Elapsed;
            FileHashTimer.Text = string.Format("{0:D2}:{1:D2}:{2:D2}",
                (int)elapsed.TotalHours, elapsed.Minutes, elapsed.Seconds);
        }
        private void StopFileHashTimer()
        {
            file_hash_ui_timer?.Stop();
            file_hash_stopwatch.Stop();
        }
        // FILE HASH EXPORT HASH DATA
        // ======================================================================================================
        readonly List<string> PrintEngineList = new List<string>();
        private static string BuildFileHashExportFilter(int mode, TSGetLangs software_lang)
        {
            if (!TSContextMenuModule.IsFileHashMode(mode))
                throw new ArgumentOutOfRangeException(nameof(mode));
            var definition = TSContextMenuModule.HashDefs[mode];
            string key = "fhpe_document_" + definition.Extension.Substring(1).Replace("-", "");
            return software_lang.TSReadLangs("FileHashPrintEngine", key) +
                " (*" + definition.Extension + ")|*" + definition.Extension;
        }
        private void FileHashExportHashsBtn_Click(object sender, EventArgs e)
        {
            if (fileDialogActive) return;
            fileDialogActive = true;
            try
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                if (scanningFiles || FileHash_BG_Worker.IsBusy || !TSContextMenuModule.IsFileHashMode(file_hash_result_mode))
                    return;
                string file_hash_current_mode = BuildFileHashExportFilter(file_hash_result_mode, software_lang);
                //
                for (int i = 0; i < FileHashDGV.Rows.Count; i++)
                {
                    if (!FileHashDGV.Rows[i].IsNewRow)
                    {
                        string digest = ResultDigest(i);
                        if (digest != null) PrintEngineList.Add(digest + "  " + selectedFiles[Convert.ToString(FileHashDGV.Rows[i].Cells[0].Value)].Path);
                    }
                }
                //
                if (PrintEngineList.Count == 0) return;
                SaveFileDialog save_engine = new SaveFileDialog
                {
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    Title = string.Format(software_lang.TSReadLangs("FileHashPrintEngine", "fhpe_save_directory_notification"), Application.ProductName),
                    FileName = string.Format(software_lang.TSReadLangs("FileHashPrintEngine", "fhpe_save_file_name"), Application.ProductName),
                    Filter = file_hash_current_mode + "|" + software_lang.TSReadLangs("FileHashPrintEngine", "fhpe_document_txt") + " (*.txt)|*.txt"
                };
                try
                {
                    if (save_engine.ShowDialog() == DialogResult.OK)
                    {
                        String combinedText = String.Join(Environment.NewLine, PrintEngineList);
                        string target = save_engine.FileName;
                        string stage = Path.Combine(Path.GetDirectoryName(target), ".vimera-" + Guid.NewGuid().ToString("N") + ".tmp");
                        try
                        {
                            using (var stream = new FileStream(stage, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                            using (var writer = new StreamWriter(stream, new UTF8Encoding(false)))
                            {
                                writer.Write(combinedText);
                                writer.Flush();
                                stream.Flush(true);
                            }
                            if (File.Exists(target)) File.Replace(stage, target, null);
                            else File.Move(stage, target);
                        }
                        finally { if (File.Exists(stage)) File.Delete(stage); }
                        DialogResult vimera_print_engine_query = TS_MessageBoxEngine.TS_MessageBox(this, 5, string.Format(software_lang.TSReadLangs("FileHashPrintEngine", "fhpe_save_hash_success"), Application.ProductName, save_engine.FileName, "\n\n"));
                        if (vimera_print_engine_query == DialogResult.Yes)
                        {
                            Process.Start(save_engine.FileName);
                        }
                    }
                }
                finally
                {
                    PrintEngineList.Clear();
                    save_engine.Dispose();
                }
            }
            catch (Exception ex) { Debug.WriteLine(ex); TS_MessageBoxEngine.TS_MessageBox(this, 3, new TSGetLangs(lang_path).TSReadLangs("FileHashTool", "fht_export_failed")); }
            finally { PrintEngineList.Clear(); fileDialogActive = false; ScheduleCtxDispatch(); }
        }
        // ======================================================================================================
        // FILE HASH
        // ======================================================================================================
        // ======================================================================================================
        // TEXT HASH
        // ======================================================================================================
        // TEXT HASH ALGORITHM SELECT INDEX CHANGED
        // ======================================================================================================
        private void TextHashPanel_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop, false))
            {
                e.Effect = DragDropEffects.All;
            }
        }
        private async void TextHashPanel_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                try
                {
                    TSGetLangs software_lang = new TSGetLangs(lang_path);
                    var selectedFiles = (string[])e.Data.GetData(DataFormats.FileDrop);
                    if (selectedFiles.Length > 1)
                    {
                        TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("TextHashTool", "tht_one_file_select"), 1));
                        return;
                    }
                    //
                    var get_file = selectedFiles.FirstOrDefault();
                    //
                    if (get_file != null && File.Exists(get_file))
                    {
                        string fileExtension = Path.GetExtension(get_file).ToLower();
                        if (validExtensions.Contains(fileExtension))
                        {
                            int revision = textHashRevision;
                            string value = await Task.Run(() =>
                            {
                                using (var stream = new FileStream(get_file, FileMode.Open, FileAccess.Read, FileShare.Read))
                                {
                                    if (stream.Length > 4L * MaxTextCharacters) throw new InvalidDataException();
                                    using (var reader = new StreamReader(stream, new UTF8Encoding(false, true), true))
                                    {
                                        var data = new StringBuilder();
                                        char[] buffer = new char[8192];
                                        int read;
                                        while ((read = reader.Read(buffer, 0, buffer.Length)) > 0)
                                        {
                                            if (data.Length + read > MaxTextCharacters) throw new InvalidDataException();
                                            data.Append(buffer, 0, read);
                                        }
                                        return data.ToString();
                                    }
                                }
                            });
                            if (!IsDisposed && !Disposing && revision == textHashRevision) TextHashOriginalTextBox.Text = value;
                        }
                        else
                        {
                            TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("TextHashTool", "tht_one_file_select_valid"), Environment.NewLine + Environment.NewLine, string.Join(", ", validExtensions)));
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex);
                    if (!IsDisposed && !Disposing)
                        TS_MessageBoxEngine.TS_MessageBox(this, 2, new TSGetLangs(lang_path).TSReadLangs("TextHashTool", ex is InvalidDataException ? "tht_too_large" : "tht_failed"));
                }
            }
        }
        private void TextHashAlgorithmSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            TextUpdateHash();
        }
        // TEXT HASH ORIGINAL TEXTBOX TEXT CHANGED
        // ======================================================================================================
        private void TextHashOriginalTextBox_TextChanged(object sender, EventArgs e)
        {
            TextHashUpdateUI();
            TextUpdateHash();
        }
        // TEXT HASH SALTING TEXTBOX TEXT CHANGED
        // ======================================================================================================
        private void TextHashSaltingTextBox_TextChanged(object sender, EventArgs e)
        {
            TextUpdateHash();
        }
        // TEXT HASH SALTING LOCATE MODE INDEX CHANGED
        // ======================================================================================================
        private void TextHashSaltingLocateMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            TextUpdateHash();
        }
        // TEXT HASH SALTING MODE CHECKED CHANGED
        // ======================================================================================================
        private void TextHashSaltingMode_CheckedChanged(object sender, EventArgs e)
        {
            TextHashSaltingTextBox.Enabled = TextHashSaltingMode.Checked;
            TextHashSaltingLocateMode.Visible = TextHashSaltingMode.Checked;
            TextUpdateHash();
        }
        private const int MaxTextCharacters = 4 * 1024 * 1024;
        private const int MaxBinaryBytes = 256 * 1024;
        private int textHashRevision;
        private bool textHashWorkerActive;
        private void TextUpdateHash()
        {
            int revision = ++textHashRevision;
            string original = TextHashOriginalTextBox.Text;
            TextHashResultCopyBtn.Enabled = false;
            if (string.IsNullOrEmpty(original))
            {
                TextHashSaltingMode.Enabled = false;
                TextHashSaltingMode.Checked = false;
                TextHashResultTextBox.Clear();
                return;
            }
            TextHashSaltingMode.Enabled = true;
            TextHashResultTextBox.Clear();
            if (original.Length <= 16384 && TextHashSaltingTextBox.TextLength <= 16384)
            {
                ComputeTextResult(revision, TextHashAlgorithmSelect.SelectedIndex, BuildTextInput());
            }
            else if (!textHashWorkerActive)
            {
                _ = ProcessLargeTextAsync();
            }
        }
        private string BuildTextInput()
        {
            string original = TextHashOriginalTextBox.Text;
            if (!TextHashSaltingMode.Checked) return original;
            string salt = TextHashSaltingTextBox.Text;
            switch (TextHashSaltingLocateMode.SelectedIndex)
            {
                case 0: return salt + original;
                case 1: return original + salt;
                case 2: return salt + original + salt;
                default: return original;
            }
        }
        private bool TextInputWithinLimit(int mode, string value)
        {
            return value.Length <= MaxTextCharacters && (mode != 0 || Encoding.UTF8.GetByteCount(value) <= MaxBinaryBytes);
        }
        private void PublishTextResult(int revision, string result, string errorKey)
        {
            if (IsDisposed || Disposing || revision != textHashRevision) return;
            TextHashResultTextBox.Text = errorKey == null ? result : new TSGetLangs(lang_path).TSReadLangs("TextHashTool", errorKey);
            TextHashResultCopyBtn.Enabled = errorKey == null && !string.IsNullOrEmpty(result);
        }
        private void ComputeTextResult(int revision, int mode, string value)
        {
            try
            {
                if (!TextInputWithinLimit(mode, value)) { PublishTextResult(revision, null, "tht_too_large"); return; }
                PublishTextResult(revision, TextComputeHash(mode, value), null);
            }
            catch (Exception ex) { Debug.WriteLine(ex); PublishTextResult(revision, null, "tht_failed"); }
        }
        private async Task ProcessLargeTextAsync()
        {
            textHashWorkerActive = true;
            try
            {
                while (!IsDisposed && !Disposing)
                {
                    int revision = textHashRevision;
                    await Task.Delay(120);
                    if (IsDisposed || Disposing) return;
                    if (revision != textHashRevision) continue;
                    if (string.IsNullOrEmpty(TextHashOriginalTextBox.Text) ||
                        (TextHashOriginalTextBox.TextLength <= 16384 && TextHashSaltingTextBox.TextLength <= 16384)) return;
                    int mode = TextHashAlgorithmSelect.SelectedIndex;
                    string value = BuildTextInput();
                    string result = null, errorKey = null;
                    try
                    {
                        if (!TextInputWithinLimit(mode, value)) errorKey = "tht_too_large";
                        else result = await Task.Run(() => TextComputeHash(mode, value));
                    }
                    catch (Exception ex) { Debug.WriteLine(ex); errorKey = "tht_failed"; }
                    if (IsDisposed || Disposing) return;
                    if (revision != textHashRevision) continue;
                    PublishTextResult(revision, result, errorKey);
                    return;
                }
            }
            finally { textHashWorkerActive = false; }
        }
        private void TextHashUpdateUI()
        {
            bool isTextNotEmpty = !string.IsNullOrEmpty(TextHashOriginalTextBox.Text);
            TextHashSaltingMode.Enabled = isTextNotEmpty;
            TextHashResultCopyBtn.Enabled = false;
        }

        private string TextComputeHash(int hash_mode, string original_text)
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(original_text);
            byte[] hashBytes;
            switch (hash_mode)
            {
                case 0:
                    return ToBinary(inputBytes);
                case 1:
                    return Convert.ToBase64String(inputBytes);
                case 2:
                    uint textCrc32 = CalculateCrc32(original_text);
                    return $"{textCrc32:X8}";
                case 3:
                    ulong textCrc64 = CalculateCrc64(original_text);
                    return $"{textCrc64:X16}";
                case 4:
                    using (var ripemd160 = new RIPEMD160Managed())
                    {
                        hashBytes = ripemd160.ComputeHash(inputBytes);
                        return HashStringRotate(hashBytes);
                    }
                case 5:
                    using (MD5 md5 = MD5.Create())
                    {
                        hashBytes = md5.ComputeHash(inputBytes);
                        return HashStringRotate(hashBytes);
                    }
                case 6:
                    using (SHA1 sha1 = SHA1.Create())
                    {
                        hashBytes = sha1.ComputeHash(inputBytes);
                        return HashStringRotate(hashBytes);
                    }
                case 7:
                    using (SHA256 sha256 = SHA256.Create())
                    {
                        hashBytes = sha256.ComputeHash(inputBytes);
                        return HashStringRotate(hashBytes);
                    }
                case 8:
                    using (SHA384 sha384 = SHA384.Create())
                    {
                        hashBytes = sha384.ComputeHash(inputBytes);
                        return HashStringRotate(hashBytes);
                    }
                case 9:
                    using (SHA512 sha512 = SHA512.Create())
                    {
                        hashBytes = sha512.ComputeHash(inputBytes);
                        return HashStringRotate(hashBytes);
                    }
                case 10:
                case 11:
                case 12:
                case 13:
                case 14:
                    using (HashAlgorithm algorithm = GetHashAlgorithm(hash_mode - 3))
                    {
                        return HashStringRotate(algorithm.ComputeHash(inputBytes));
                    }
                default:
                    throw new NotSupportedException("Unsupported hash mode.");
            }
        }
        // BINARY CONVERTER
        // ======================================================================================================
        public static string ToBinary(byte[] hash_data)
        {
            if (hash_data.Length == 0) return string.Empty;
            var chars = new char[checked(hash_data.Length * 9 - 1)];
            for (int i = 0, offset = 0; i < hash_data.Length; i++)
            {
                if (i > 0) chars[offset++] = ' ';
                for (int bit = 7; bit >= 0; bit--) chars[offset++] = (hash_data[i] & (1 << bit)) == 0 ? '0' : '1';
            }
            return new string(chars);
        }
        // COPY TEXT HASH RESULT
        // ======================================================================================================
        private void TextHashResultCopyBtn_Click(object sender, EventArgs e)
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                if (TextHashResultCopyBtn.Enabled && !string.IsNullOrEmpty(TextHashResultTextBox.Text) && Clipboard.GetText() != TextHashResultTextBox.Text)
                {
                    Clipboard.SetText(TextHashResultTextBox.Text);
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("TextHashTool", "tht_hash_copy_notiftication"));
                }
            }
            catch (Exception) { }
        }
        // ======================================================================================================
        // TEXT HASH
        // ======================================================================================================
        // ======================================================================================================
        // HASH COMPARE
        // ======================================================================================================
        // HASH COMPARE FIRST HASH VALUE TEXT CHANGED
        // ======================================================================================================
        private void FirstHashValueTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(FirstHashValueTextBox.Text))
            {
                SecondHashValueTextBox.Enabled = true;
                if (!string.IsNullOrEmpty(SecondHashValueTextBox.Text))
                {
                    Hash_compare_engine();
                }
            }
            else
            {
                SecondHashValueTextBox.Enabled = false;
                HashCompareResult.Visible = false;
            }
        }
        // HASH COMPARE SECOND HASH VALUE TEXT CHANGED
        // ======================================================================================================
        private void SecondHashValueTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(FirstHashValueTextBox.Text))
            {
                if (!string.IsNullOrEmpty(SecondHashValueTextBox.Text))
                {
                    Hash_compare_engine();
                }
                else
                {
                    HashCompareResult.Visible = false;
                }
            }
        }
        // HASH COMPARE ENGINE
        // ======================================================================================================
        private void Hash_compare_engine()
        {
            try
            {
                HashCompareResult.Visible = true;

                bool hashesMatch = CompareValues(FirstHashValueTextBox.Text, SecondHashValueTextBox.Text);
                UpdateHashCompareText(hashesMatch);
                Dynamic_hash_compare_ui(hashesMatch);
            }
            catch (Exception) { }
        }
        private static bool CompareValues(string first, string second)
        {
            first = first.Trim();
            second = second.Trim();
            if (first.Length == 0 || second.Length == 0) return false;
            bool hex = DigestLengths.Contains(first.Length) && first.Length == second.Length &&
                first.All(Uri.IsHexDigit) && second.All(Uri.IsHexDigit);
            return string.Equals(first, second, hex ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
        }
        private void Dynamic_hash_compare_ui(bool hashesMatch)
        {
            string accentColorKey = hashesMatch ? "AccentGreen" : "AccentRed";
            Image resultImage = Convert.ToBoolean(theme) ? (hashesMatch ? Resources.ct_compare_success_light : Resources.ct_compare_failed_light) : (hashesMatch ? Resources.ct_compare_success_dark : Resources.ct_compare_failed_dark);
            var accentColor = TS_ThemeEngine.ColorMode(theme, accentColorKey);
            HashCompareResult.BackColor = accentColor;
            HashCompareResult.ForeColor = TS_ThemeEngine.ColorMode(theme, "HashCompareResultFE");
            HashCompareResult.FlatAppearance.BorderColor = accentColor;
            HashCompareResult.FlatAppearance.MouseDownBackColor = accentColor;
            HashCompareResult.FlatAppearance.MouseOverBackColor = accentColor;
            TSImageRenderer(HashCompareResult, resultImage, 22, ContentAlignment.MiddleRight);
        }
        private void UpdateHashCompareText(bool hashesMatch)
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            HashCompareResult.Text = " " + software_lang.TSReadLangs("HashCompareTool", hashesMatch ? "hct_values_match" : "hct_values_not_match");
        }
        // ROTATE BTNS
        // ======================================================================================================
        private void Active_page(object btn_target)
        {
            Button active_btn = null;
            Disabled_page();
            if (btn_target != null)
            {
                if (active_btn != (Button)btn_target)
                {
                    active_btn = (Button)btn_target;
                    active_btn.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                    active_btn.Cursor = Cursors.Default;
                }
            }
        }
        private void Disabled_page()
        {
            foreach (Control disabled_btn in LeftPanel.Controls)
            {
                disabled_btn.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                disabled_btn.Cursor = Cursors.Hand;
            }
        }
        private void FileHashBtn_Click(object sender, EventArgs e)
        {
            Left_menu_preloader(1, sender);
        }
        private void TextHashBtn_Click(object sender, EventArgs e)
        {
            Left_menu_preloader(2, sender);
        }
        private void HashCompareBtn_Click(object sender, EventArgs e)
        {
            Left_menu_preloader(3, sender);
        }
        // DYNAMIC ARROW KEYS ROTATE
        // ======================================================================================================
        private void MainContent_Selecting(object sender, TabControlCancelEventArgs e)
        {
            try
            {
                var tabButtons = new Dictionary<int, Button>{
                    { 0, FileHashBtn },
                    { 1, TextHashBtn },
                    { 2, HashCompareBtn }
                };
                if (!e.TabPage.Enabled)
                {
                    e.Cancel = true;
                }
                else if (tabButtons.TryGetValue(MainContent.SelectedIndex, out var button))
                {
                    button.PerformClick();
                }
            }
            catch (Exception) { }
        }
        private void MainContent_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Refresh the selected page's DPI/layout (it may have missed the DPI change while hidden)
                int pageDpi = this.DeviceDpi;
                if (pageDpi <= 0) pageDpi = TSDpiHelper.BaseDpi;
                ScaleMainTables(pageDpi);
                var selectedTab = MainContent.SelectedTab;
                if (selectedTab != null && !selectedTab.IsDisposed)
                {
                    selectedTab.PerformLayout();
                    selectedTab.Invalidate(true);
                }
            }
            catch (Exception) { }
        }
        // DYNAMIC LEFT MENU PRELOADER
        // ======================================================================================================
        private void Left_menu_preloader(int target_menu, object sender)
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                var menuTargets = new Dictionary<int, (TabPage tab, Button button, string headerKey)>{
                    { 1, (FileHash, FileHashBtn, "header_file_hash") },
                    { 2, (TextHash, TextHashBtn, "header_text_hash") },
                    { 3, (HashCompare, HashCompareBtn, "header_hash_compare") }
                };
                if (menu_btns != target_menu && menuTargets.TryGetValue(target_menu, out var target))
                {
                    MainContent.SelectedTab = target.tab;
                    if (!btn_colors_active.Contains(target.button.BackColor))
                    {
                        Active_page(sender);
                    }
                    HeaderText.Text = software_lang.TSReadLangs("Header", target.headerKey);
                }
                menu_btns = target_menu;
                menu_rp = target_menu;
                Header_image_reloader(menu_btns);
            }
            catch (Exception) { }
        }
        // INTERFACE NAVIGATION: Returns the innermost focused control (used to skip paste overcomes on text inputs)
        // ======================================================================================================
        private Control Get_focused_control()
        {
            Control focused = this;
            while (focused is ContainerControl container && container.ActiveControl != null)
            {
                focused = container.ActiveControl;
            }
            return focused;
        }
        // INTERFACE NAVIGATION: Prevents focus traps and enables cyclic page switching with arrow keys
        // ======================================================================================================
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // FILE HASH PAGE: CTRL+V PASTES COPIED FILES LIKE DRAG & DROP
            if (keyData == (Keys.Control | Keys.V) && MainContent.SelectedTab == FileHash && FileHashPanel.AllowDrop && !(Get_focused_control() is TextBoxBase))
            {
                if (File_hash_paste_clipboard())
                {
                    return true;
                }
            }
            if (keyData == Keys.Up || keyData == Keys.Down || keyData == Keys.Left || keyData == Keys.Right)
            {
                // Let text inputs handle caret movement instead of changing pages.
                if (Get_focused_control() is TextBoxBase)
                {
                    return base.ProcessCmdKey(ref msg, keyData);
                }
                int currentIndex = MainContent.SelectedIndex;
                int totalTabs = MainContent.TabCount;
                if (keyData == Keys.Down || keyData == Keys.Right)
                {
                    MainContent.SelectedIndex = (currentIndex + 1) % totalTabs;
                }
                else if (keyData == Keys.Up || keyData == Keys.Left)
                {
                    MainContent.SelectedIndex = (currentIndex - 1 + totalTabs) % totalTabs;
                }
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        // LANGUAGES SETTINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_lang = null;
        private void Select_lang_active(object target_lang)
        {
            if (target_lang == null)
                return;
            ToolStripMenuItem clicked_lang = (ToolStripMenuItem)target_lang;
            if (selected_lang == clicked_lang)
                return;
            Select_lang_deactive();
            selected_lang = clicked_lang;
            selected_lang.Checked = true;
        }
        private void Select_lang_deactive()
        {
            foreach (ToolStripMenuItem disabled_lang in languageToolStripMenuItem.DropDownItems)
            {
                disabled_lang.Checked = false;
            }
        }
        private void LanguageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem menuItem && menuItem.Tag is string langCode)
            {
                if (lang != langCode && AllLanguageFiles.ContainsKey(langCode))
                {
                    Lang_preload(AllLanguageFiles[langCode], langCode);
                    Select_lang_active(sender);
                }
            }
        }
        private void Lang_preload(string lang_type, string lang_code)
        {
            Lang_engine(lang_type, lang_code);
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "LanguageStatus", lang_code);
            }
            catch (Exception) { }
            // REFRESH CONTEXT MENU LABELS IN THE NEW UI LANGUAGE
            try
            {
                bool success = true;
                lock (ctxRegistryLock)
                {
                    if (context_menu_status == 1) success = TSContextMenuModule.Register(BuildCtxLabels());
                }
                if (!success) TS_MessageBoxEngine.TS_MessageBox(this, 3, new TSGetLangs(lang_path).TSReadLangs("HeaderContextMenu", "header_context_menu_failed"));
            }
            catch (Exception) { }
            // LANG CHANGE NOTIFICATION
        }
        private void Lang_engine(string lang_type, string lang_code)
        {
            try
            {
                lang_path = lang_type;
                lang = lang_code;
                // GLOBAL ENGINE
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                var headers = new Dictionary<int, string>{
                    { 1, "header_file_hash" },
                    { 2, "header_text_hash" },
                    { 3, "header_hash_compare" }
                };
                if (headers.TryGetValue(menu_rp, out var headerKey))
                {
                    HeaderText.Text = software_lang.TSReadLangs("Header", headerKey);
                }
                FileHash.Text = software_lang.TSReadLangs("Header", "header_file_hash");
                TextHash.Text = software_lang.TSReadLangs("Header", "header_text_hash");
                HashCompare.Text = software_lang.TSReadLangs("Header", "header_hash_compare");
                // SETTINGS
                settingsToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_settings");
                // THEMES
                themeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_theme");
                lightThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_light");
                darkThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_dark");
                systemThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_system");
                // LANGS
                languageToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_language");
                arabicToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ar");
                chineseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_zh");
                englishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_en");
                dutchToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_nl");
                frenchToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_fr");
                germanToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_de");
                hindiToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_hi");
                italianToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_it");
                japaneseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ja");
                koreanToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ko");
                polishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_pl");
                portugueseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_pt");
                russianToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ru");
                spanishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_es");
                turkishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_tr");
                // STARTUP MODE
                startupToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_start");
                windowedToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderViewMode", "header_view_mode_windowed");
                fullScreenToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderViewMode", "header_view_mode_full_screen");
                // CONTEXT MENU
                contextMenuToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderContextMenu", "header_context_menu");
                contextMenuOnToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderContextMenu", "header_context_menu_on");
                contextMenuOffToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderContextMenu", "header_context_menu_off");
                // UPDATE
                checkForUpdatesToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_update");
                // DONATE
                donateToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_donate");
                // ABOUT
                aboutToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_about");
                // MENU
                FileHashBtn.Text = " " + " " + software_lang.TSReadLangs("LeftMenu", "left_file_hash");
                TextHashBtn.Text = " " + " " + software_lang.TSReadLangs("LeftMenu", "left_text_hash");
                HashCompareBtn.Text = " " + " " + software_lang.TSReadLangs("LeftMenu", "left_hash_compare");
                // FILE HASH
                FileHashSelectFileBtn.Text = " " + software_lang.TSReadLangs("FileHashTool", "fht_select");
                FileHashDGV.Columns[0].HeaderText = software_lang.TSReadLangs("FileHashTool", "fht_file_path");
                FileHashDGV.Columns[1].HeaderText = software_lang.TSReadLangs("FileHashTool", "fht_file_size");
                FileHashDGV.Columns[2].HeaderText = software_lang.TSReadLangs("FileHashTool", "fht_hash_value");
                FileHashUpperHashMode.Text = software_lang.TSReadLangs("FileHashTool", "fht_hash_uppercase");
                FileHashExportHashsBtn.Text = " " + software_lang.TSReadLangs("FileHashTool", "fht_export_hashs");
                FileHashCompareBtn.Text = " " + software_lang.TSReadLangs("FileHashTool", "fht_compare");
                FileHashStartBtn.Text = " " + software_lang.TSReadLangs("FileHashTool", "fht_start");
                FileHashStopBtn.Text = " " + software_lang.TSReadLangs("FileHashTool", "fht_stop");
                // TEXT HASH
                TextHashAlgorithmSelect.Items[0] = software_lang.TSReadLangs("TextHashTool", "tht_binary");
                TextHashL1.Text = software_lang.TSReadLangs("TextHashTool", "tht_original_value_input");
                TextHashL2.Text = software_lang.TSReadLangs("TextHashTool", "tht_salting_value_input");
                TextHashL3.Text = software_lang.TSReadLangs("TextHashTool", "tht_creating_hash_value");
                TextHashSaltingMode.Text = software_lang.TSReadLangs("TextHashTool", "tht_salting_mode");
                TextHashSaltingLocateMode.Items[0] = software_lang.TSReadLangs("TextHashTool", "tht_add_to_start");
                TextHashSaltingLocateMode.Items[1] = software_lang.TSReadLangs("TextHashTool", "tht_add_to_end");
                TextHashSaltingLocateMode.Items[2] = software_lang.TSReadLangs("TextHashTool", "tht_add_to_between");
                TextHashResultCopyBtn.Text = " " + software_lang.TSReadLangs("TextHashTool", "tht_copy");
                // HASH COMPARE
                FirstHashValueLabel.Text = software_lang.TSReadLangs("HashCompareTool", "hct_first_hash_value_input");
                SecondHashValueLabel.Text = software_lang.TSReadLangs("HashCompareTool", "hct_secondary_hash_value_input");
                UpdateHashCompareText(CompareValues(FirstHashValueTextBox.Text, SecondHashValueTextBox.Text));
                // OTHER PAGE DYNAMIC UI
                Software_other_page_preloader();
            }
            catch (Exception) { }
        }
        // THEME MODE
        // ======================================================================================================
        private ToolStripMenuItem selected_theme = null;
        private void Select_theme_active(object target_theme)
        {
            if (target_theme == null)
                return;
            ToolStripMenuItem clicked_theme = (ToolStripMenuItem)target_theme;
            if (selected_theme == clicked_theme)
                return;
            Select_theme_deactive();
            selected_theme = clicked_theme;
            selected_theme.Checked = true;
        }
        private void Select_theme_deactive()
        {
            foreach (ToolStripMenuItem theme in themeToolStripMenuItem.DropDownItems)
            {
                theme.Checked = false;
            }
        }
        // THEME SWAP
        // ======================================================================================================
        private void SystemThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 2; Theme_engine(TSThemeModeHelper.GetSystemTheme(2)); SaveTheme(2); Select_theme_active(sender);
        }
        private void LightThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 0; Theme_engine(1); SaveTheme(1); Select_theme_active(sender);
        }
        private void DarkThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 0; Theme_engine(0); SaveTheme(0); Select_theme_active(sender);
        }
        private void SystemEvents_UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            TSUseSystemTheme();
        }
        private void TSUseSystemTheme()
        {
            if (themeSystem != 2) return;
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(() => TSUseSystemTheme())); } catch { }
                return;
            }
            Theme_engine(TSThemeModeHelper.GetSystemTheme(2));
        }
        private void SaveTheme(int ts)
        {
            // SAVE CURRENT THEME
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "ThemeStatus", Convert.ToString(ts));
            }
            catch (Exception) { }
        }
        // THEME ENGINE
        // ======================================================================================================
        private void Theme_engine(int ts)
        {
            try
            {
                try { TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi); } catch { }
                theme = ts;
                //
                TSThemeModeHelper.SetThemeMode(ts == 0);
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                if (theme == 1)
                {
                    // SETTINGS
                    TSImageRenderer(settingsToolStripMenuItem, Resources.tm_settings_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(themeToolStripMenuItem, Resources.tm_theme_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(languageToolStripMenuItem, Resources.tm_language_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(startupToolStripMenuItem, Resources.tm_startup_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(contextMenuToolStripMenuItem, Resources.tm_context_menu_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(checkForUpdatesToolStripMenuItem, Resources.tm_update_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(donateToolStripMenuItem, Resources.tm_donate_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(aboutToolStripMenuItem, Resources.tm_about_light, 0, ContentAlignment.MiddleCenter);
                    // THEME LOGOS
                    TSImageRenderer(FileHashBtn, Resources.lm_file_hash_light, 15, ContentAlignment.MiddleLeft);
                    TSImageRenderer(TextHashBtn, Resources.lm_text_hash_light, 15, ContentAlignment.MiddleLeft);
                    TSImageRenderer(HashCompareBtn, Resources.lm_hash_compare_light, 15, ContentAlignment.MiddleLeft);
                    // UI
                    TSImageRenderer(FileHashExportHashsBtn, Resources.ct_export_light, 12, ContentAlignment.MiddleRight);
                    TSImageRenderer(FileHashSelectFileBtn, Resources.ct_file_select_light, 12, ContentAlignment.MiddleRight);
                    TSImageRenderer(FileHashCompareBtn, Resources.ct_compare_light, 12, ContentAlignment.MiddleRight);
                    TSImageRenderer(FileHashStartBtn, Resources.ct_start_light, 21, ContentAlignment.MiddleRight);
                    TSImageRenderer(FileHashStopBtn, Resources.ct_stop_light, 21, ContentAlignment.MiddleRight);
                    //
                    TSImageRenderer(TextHashResultCopyBtn, Resources.ct_copy_light, 22, ContentAlignment.MiddleRight);
                }
                else if (theme == 0)
                {
                    // SETTINGS
                    TSImageRenderer(settingsToolStripMenuItem, Resources.tm_settings_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(themeToolStripMenuItem, Resources.tm_theme_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(languageToolStripMenuItem, Resources.tm_language_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(startupToolStripMenuItem, Resources.tm_startup_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(contextMenuToolStripMenuItem, Resources.tm_context_menu_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(checkForUpdatesToolStripMenuItem, Resources.tm_update_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(donateToolStripMenuItem, Resources.tm_donate_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(aboutToolStripMenuItem, Resources.tm_about_dark, 0, ContentAlignment.MiddleCenter);
                    // THEME LOGOS
                    TSImageRenderer(FileHashBtn, Resources.lm_file_hash_dark, 15, ContentAlignment.MiddleLeft);
                    TSImageRenderer(TextHashBtn, Resources.lm_text_hash_dark, 15, ContentAlignment.MiddleLeft);
                    TSImageRenderer(HashCompareBtn, Resources.lm_hash_compare_dark, 15, ContentAlignment.MiddleLeft);
                    // UI
                    TSImageRenderer(FileHashExportHashsBtn, Resources.ct_export_dark, 12, ContentAlignment.MiddleRight);
                    TSImageRenderer(FileHashSelectFileBtn, Resources.ct_file_select_dark, 12, ContentAlignment.MiddleRight);
                    TSImageRenderer(FileHashCompareBtn, Resources.ct_compare_dark, 12, ContentAlignment.MiddleRight);
                    TSImageRenderer(FileHashStartBtn, Resources.ct_start_dark, 21, ContentAlignment.MiddleRight);
                    TSImageRenderer(FileHashStopBtn, Resources.ct_stop_dark, 21, ContentAlignment.MiddleRight);
                    //
                    TSImageRenderer(TextHashResultCopyBtn, Resources.ct_copy_dark, 22, ContentAlignment.MiddleRight);
                }
                // OTHER PAGE DYNAMIC UI
                Software_other_page_preloader();
                // HEADER
                Header_image_reloader(menu_btns);
                header_colors[0] = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                header_colors[1] = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                header_colors[2] = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                HeaderMenu.Renderer = new HeaderMenuColors();
                // ACTIVE BTN 
                btn_colors_active[0] = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                // HEADER PANEL
                HeaderInPanel.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                // HEADER PANEL TEXT
                HeaderText.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                // HEADER MENU
                var bg = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                var fg = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                HeaderMenu.ForeColor = fg;
                HeaderMenu.BackColor = bg;
                SetMenuStripColors(HeaderMenu, bg, fg);
                // LEFT MENU
                LeftPanel.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                FileHashBtn.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                TextHashBtn.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                HashCompareBtn.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                // LEFT MENU BORDER
                FileHashBtn.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                TextHashBtn.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                HashCompareBtn.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                // LEFT MENU MOUSE HOVER
                FileHashBtn.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                TextHashBtn.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                HashCompareBtn.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                // LEFT MENU MOUSE DOWN
                FileHashBtn.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                TextHashBtn.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                HashCompareBtn.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                // LEFT MENU BUTTON TEXT COLOR
                FileHashBtn.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                TextHashBtn.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                HashCompareBtn.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                // CONTENT BG
                BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FileHash.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                TextHash.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                HashCompare.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                // FILE HASH
                FileHashPanel.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                //
                FileHashAlgorithmSelect.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FileHashAlgorithmSelect.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                FileHashAlgorithmSelect.HoverBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FileHashAlgorithmSelect.ButtonColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                FileHashAlgorithmSelect.ArrowColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                FileHashAlgorithmSelect.HoverButtonColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                FileHashAlgorithmSelect.BorderColor = TS_ThemeEngine.ColorMode(theme, "SelectBoxColor");
                FileHashAlgorithmSelect.FocusedBorderColor = TS_ThemeEngine.ColorMode(theme, "SelectBoxColor");
                FileHashAlgorithmSelect.DisabledBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FileHashAlgorithmSelect.DisabledForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                FileHashAlgorithmSelect.DisabledButtonColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                FileHashAlgorithmSelect.HoverForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                FileHashAlgorithmSelect.SelectedBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashAlgorithmSelect.SelectedForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                //
                FileHashSelectFileBtn.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashSelectFileBtn.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashSelectFileBtn.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashSelectFileBtn.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(theme, "AccentColorHover");
                FileHashSelectFileBtn.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FileHashUpperHashMode.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                FileHashUpperHashMode.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                FileHashUpperHashMode.CheckedColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashUpperHashMode.CheckMarkColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FileHashUpperHashMode.UncheckedBorderColor = TS_ThemeEngine.ColorMode(theme, "CheckBoxUnCheckBorderColor");
                FileHashExportHashsBtn.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashExportHashsBtn.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashExportHashsBtn.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashExportHashsBtn.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(theme, "AccentColorHover");
                FileHashExportHashsBtn.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FileHashLoadFE_Panel.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashDGV.BackgroundColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FileHashDGV.GridColor = TS_ThemeEngine.ColorMode(theme, "SelectBoxColor");
                FileHashDGV.DefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FileHashDGV.DefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                FileHashDGV.AlternatingRowsDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                FileHashDGV.ColumnHeadersDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashDGV.ColumnHeadersDefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashDGV.ColumnHeadersDefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                FileHashDGV.DefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashDGV.DefaultCellStyle.SelectionForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                FileHashCompareBtn.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashCompareBtn.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashCompareBtn.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashCompareBtn.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(theme, "AccentColorHover");
                FileHashCompareBtn.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FileHashStartBtn.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashStartBtn.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashStartBtn.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashStartBtn.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(theme, "AccentColorHover");
                FileHashStartBtn.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FileHashStopBtn.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashStopBtn.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashStopBtn.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FileHashStopBtn.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(theme, "AccentColorHover");
                FileHashStopBtn.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FileHashSizer.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FileHashSizer.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                FileHashTimer.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FileHashTimer.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                FileHashCompareTextBox.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FileHashCompareTextBox.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                // TEXT HASH
                TextHashPanel.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                //
                TextHashAlgorithmSelect.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                TextHashAlgorithmSelect.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                TextHashAlgorithmSelect.HoverBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                TextHashAlgorithmSelect.ButtonColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                TextHashAlgorithmSelect.ArrowColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                TextHashAlgorithmSelect.HoverButtonColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                TextHashAlgorithmSelect.BorderColor = TS_ThemeEngine.ColorMode(theme, "SelectBoxColor");
                TextHashAlgorithmSelect.FocusedBorderColor = TS_ThemeEngine.ColorMode(theme, "SelectBoxColor");
                TextHashAlgorithmSelect.HoverForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                TextHashAlgorithmSelect.SelectedBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                TextHashAlgorithmSelect.SelectedForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                //
                TextHashL1.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                TextHashL2.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                TextHashL3.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                TextHashOriginalTextBox.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                TextHashOriginalTextBox.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                TextHashSaltingMode.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                TextHashSaltingMode.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                TextHashSaltingMode.CheckedColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                TextHashSaltingMode.CheckMarkColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                TextHashSaltingMode.UncheckedBorderColor = TS_ThemeEngine.ColorMode(theme, "CheckBoxUnCheckBorderColor");
                TextHashSaltingTextBox.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                TextHashSaltingTextBox.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                //
                TextHashSaltingLocateMode.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                TextHashSaltingLocateMode.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                TextHashSaltingLocateMode.HoverBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                TextHashSaltingLocateMode.ButtonColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                TextHashSaltingLocateMode.ArrowColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                TextHashSaltingLocateMode.HoverButtonColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                TextHashSaltingLocateMode.BorderColor = TS_ThemeEngine.ColorMode(theme, "SelectBoxColor");
                TextHashSaltingLocateMode.FocusedBorderColor = TS_ThemeEngine.ColorMode(theme, "SelectBoxColor");
                TextHashSaltingLocateMode.HoverForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                TextHashSaltingLocateMode.SelectedBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                TextHashSaltingLocateMode.SelectedForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                //
                TextHashResultTextBox.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                TextHashResultTextBox.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                TextHashResultCopyBtn.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                TextHashResultCopyBtn.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                TextHashResultCopyBtn.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                TextHashResultCopyBtn.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(theme, "AccentColorHover");
                TextHashResultCopyBtn.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                // HASH COMPARE
                HashComparePanel.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                FirstHashValueLabel.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                FirstHashValueTextBox.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FirstHashValueTextBox.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                SecondHashValueLabel.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                SecondHashValueTextBox.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                SecondHashValueTextBox.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                Dynamic_hash_compare_ui(FirstHashValueTextBox.Text.Trim().ToLower() == SecondHashValueTextBox.Text.Trim().ToLower());
                // ROTATE MENU
                var buttonMapping = new Dictionary<int, Button>{
                    { 1, FileHashBtn },
                    { 2, TextHashBtn },
                    { 3, HashCompareBtn }
                };
                if (buttonMapping.TryGetValue(menu_btns, out var button))
                {
                    button.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                }
            }
            catch (Exception) { }
        }
        private void SetMenuStripColors(MenuStrip menuStrip, Color bgColor, Color fgColor)
        {
            if (menuStrip == null) return;
            foreach (ToolStripItem item in menuStrip.Items)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    SetMenuItemColors(menuItem, bgColor, fgColor);
                }
            }
        }
        private void SetMenuItemColors(ToolStripMenuItem menuItem, Color bgColor, Color fgColor)
        {
            if (menuItem == null) return;
            menuItem.BackColor = bgColor;
            menuItem.ForeColor = fgColor;
            foreach (ToolStripItem item in menuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem subMenuItem)
                {
                    SetMenuItemColors(subMenuItem, bgColor, fgColor);
                }
            }
        }
        private void Header_image_reloader(int hi_value)
        {
            try
            {
                var images = new Dictionary<(int theme, int value), Image>{
                    { (1, 1), Resources.lm_file_hash_light },
                    { (1, 2), Resources.lm_text_hash_light },
                    { (1, 3), Resources.lm_hash_compare_light },
                    { (0, 1), Resources.lm_file_hash_dark },
                    { (0, 2), Resources.lm_text_hash_dark },
                    { (0, 3), Resources.lm_hash_compare_dark }
                };
                if (images.TryGetValue((theme, hi_value), out var image))
                {
                    TSImageRenderer(HeaderImage, image, 0, ContentAlignment.MiddleCenter);
                }
            }
            catch (Exception) { }
        }
        // MODULES PAGE DYNAMIC UI
        // ======================================================================================================
        private void Software_other_page_preloader()
        {
            // SOFTWARE ABOUT
            try
            {
                if (Application.OpenForms["vimera_about"] is VimeraAbout software_about)
                {
                    software_about.About_Preloader();
                }
            }
            catch (Exception) { }
        }
        // STARTUP SETINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_startup_mode = null;
        private void Select_startup_mode_active(object target_startup_mode)
        {
            if (target_startup_mode == null)
                return;
            ToolStripMenuItem clicked_startup_mode = (ToolStripMenuItem)target_startup_mode;
            if (selected_startup_mode == clicked_startup_mode)
                return;
            Select_startup_mode_deactive();
            selected_startup_mode = clicked_startup_mode;
            selected_startup_mode.Checked = true;
        }
        private void Select_startup_mode_deactive()
        {
            foreach (ToolStripMenuItem disabled_startup in startupToolStripMenuItem.DropDownItems)
            {
                disabled_startup.Checked = false;
            }
        }
        private void WindowedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (startup_status != 0) { startup_status = 0; Startup_mode_settings("0"); Select_startup_mode_active(sender); }
        }
        private void FullScreenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (startup_status != 1) { startup_status = 1; Startup_mode_settings("1"); Select_startup_mode_active(sender); }
        }
        private void Startup_mode_settings(string get_startup_value)
        {
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "StartupStatus", get_startup_value);
            }
            catch (Exception) { }
        }
        // CONTEXT MENU SETTINGS (classic right-click, HKCU only)
        // ======================================================================================================
        private ToolStripMenuItem selected_context_menu_mode = null;
        private void Select_context_menu_mode_active(object target_context_menu_mode)
        {
            if (target_context_menu_mode == null)
                return;
            ToolStripMenuItem clicked_context_menu_mode = (ToolStripMenuItem)target_context_menu_mode;
            if (selected_context_menu_mode == clicked_context_menu_mode)
                return;
            Select_context_menu_mode_deactive();
            selected_context_menu_mode = clicked_context_menu_mode;
            selected_context_menu_mode.Checked = true;
        }
        private void Select_context_menu_mode_deactive()
        {
            foreach (ToolStripMenuItem disabled_context_menu in contextMenuToolStripMenuItem.DropDownItems)
            {
                disabled_context_menu.Checked = false;
            }
        }
        private readonly object ctxRegistryLock = new object();
        private void ContextMenuOnToolStripMenuItem_Click(object sender, EventArgs e) { ChangeContextMenu(true, sender); }
        private void ContextMenuOffToolStripMenuItem_Click(object sender, EventArgs e) { ChangeContextMenu(false, sender); }
        private void ChangeContextMenu(bool enabled, object sender)
        {
            bool success;
            lock (ctxRegistryLock)
            {
                success = enabled ? TSContextMenuModule.Register(BuildCtxLabels()) : TSContextMenuModule.Unregister();
                if (success)
                {
                    context_menu_status = enabled ? 1 : 0;
                    Context_menu_mode_settings(enabled ? "1" : "0");
                }
            }
            if (!success)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 3, new TSGetLangs(lang_path).TSReadLangs("HeaderContextMenu", "header_context_menu_failed"));
                return;
            }
            Select_context_menu_mode_active(sender);
        }

        private void Context_menu_mode_settings(string get_context_menu_value)
        {
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "ContextMenuStatus", get_context_menu_value);
            }
            catch (Exception) { }
        }
        // CONTEXT MENU LABELS FROM THE ACTIVE UI LANGUAGE
        // ======================================================================================================
        private TSContextMenuModule.CtxLabels BuildCtxLabels()
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                return TSContextMenuModule.BuildLabels(software_lang, Application.ProductName);
            }
            catch (Exception) { }
            return TSContextMenuModule.DefaultLabels(Application.ProductName);
        }
        // CONTEXT MENU INTEGRATION ENGINE
        // ======================================================================================================
        private void InitContextMenuIntegration()
        {
            try
            {
                try
                {
                    Task.Run(() =>
                    {
                        try
                        {
                            bool success;
                            lock (ctxRegistryLock) success = TSContextMenuModule.RepairIfNeeded(context_menu_status == 1, BuildCtxLabels());
                            if (!success) Debug.WriteLine("Vimera context menu repair failed.");
                        }
                        catch (Exception ex) { Debug.WriteLine(ex); }
                    });
                }
                catch { }
                StartCtxPipeServer();
                try
                {
                    string[] startFiles = null;
                    int startHash = -1;
                    try { startFiles = Program.StartupFiles; startHash = Program.StartupHashMode; } catch { }
                    if (startFiles != null && startFiles.Length > 0)
                        EnqueueCtxFiles(startHash, startFiles);
                }
                catch { }
            }
            catch { }
        }
        private void StartCtxPipeServer()
        {
            if (ctx_pipe_running) return;
            ctx_pipe_running = true;
            ctx_pipe_cancellation = new CancellationTokenSource();
            CancellationToken token = ctx_pipe_cancellation.Token;
            ctx_pipe_task = Task.Run(() => TSContextMenuModule.RunPipeServerAsync(
                TSContextMenuModule.PipeName, TryAcceptCtxRequest, token));
        }
        private bool TryAcceptCtxRequest(TSContextMenuModule.CtxLaunchArgs request)
        {
            if (!ctx_pipe_running || IsDisposed || Disposing || !IsHandleCreated || request == null)
                return false;
            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (!ctx_pipe_running || IsDisposed || Disposing) return;
                    if (request.Files.Count == 0)
                    {
                        if (WindowState == FormWindowState.Minimized)
                            WindowState = FormWindowState.Normal;
                        BringToFront();
                        Activate();
                    }
                    else
                    {
                        EnqueueCtxFiles(request.HashMode, request.Files);
                    }
                }));
                return true;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }
        private void StopCtxPipeServer()
        {
            ctx_pipe_running = false;
            var cancellation = ctx_pipe_cancellation;
            var task = ctx_pipe_task;
            ctx_pipe_cancellation = null;
            ctx_pipe_task = null;
            if (cancellation == null) return;
            cancellation.Cancel();
            if (task == null || task.IsCompleted) cancellation.Dispose();
            else _ = task.ContinueWith(_ => cancellation.Dispose(), TaskScheduler.Default);
        }
        private void EnqueueCtxFiles(int hashMode, IEnumerable<string> files)
        {
            if (files == null || IsDisposed || Disposing)
                return;
            // -1 means the currently selected file hash, not the mode of a
            // later request. Capture it before any other batch can change it.
            int mode = hashMode == -1 ? FileHashAlgorithmSelect.SelectedIndex : hashMode;
            if (!TSContextMenuModule.IsFileHashMode(mode))
                return;
            var paths = files.Where(file => !string.IsNullOrWhiteSpace(file)).ToList();
            if (paths.Count == 0)
                return;
            var last = ctx_batches.Last;
            if (last != null && last.Value.HashMode == mode)
            {
                last.Value.Files.AddRange(paths);
            }
            else
            {
                ctx_batches.AddLast(new TSContextMenuModule.CtxLaunchArgs
                {
                    HashMode = mode,
                    Files = paths
                });
            }
            ScheduleCtxDispatch();
        }
        private void ScheduleCtxDispatch()
        {
            if (IsDisposed || Disposing || ctx_dispatching || ctx_completing ||
                fileDialogActive || scanningFiles || closeAfterFileOperation || FileHash_BG_Worker.IsBusy || ctx_batches.Count == 0)
                return;
            if (ctx_aggregator == null)
            {
                if (components == null) components = new Container();
                ctx_aggregator = new FormsTimer(components) { Interval = 150 };
                ctx_aggregator.Tick += (s, e) => FlushCtxBuffer();
            }
            // Fixed window: repeated requests cannot postpone dispatch forever.
            if (!ctx_aggregator.Enabled)
                ctx_aggregator.Start();
        }
        private async void FlushCtxBuffer()
        {
            ctx_aggregator?.Stop();
            if (IsDisposed || Disposing || ctx_dispatching || ctx_completing ||
                fileDialogActive || scanningFiles || closeAfterFileOperation || FileHash_BG_Worker.IsBusy)
                return;
            ctx_dispatching = true;
            try
            {
                // An invalid or removed file must not block the next request.
                while (ctx_batches.First != null && !FileHash_BG_Worker.IsBusy)
                {
                    var batch = ctx_batches.First.Value;
                    ctx_batches.RemoveFirst();
                    await LoadCtxFilesIntoTable(batch.HashMode, batch.Files);
                }
            }
            finally
            {
                ctx_dispatching = false;
                ScheduleCtxDispatch();
            }
        }
        private async Task LoadCtxFilesIntoTable(int hashMode, List<string> files)
        {
            if (IsDisposed || Disposing || closeAfterFileOperation || scanningFiles || FileHash_BG_Worker.IsBusy ||
                files == null || files.Count == 0 || !TSContextMenuModule.IsFileHashMode(hashMode)) return;
            try
            {
                if (MainContent.SelectedTab != FileHash)
                {
                    MainContent.SelectedTab = FileHash;
                    menu_btns = menu_rp = 1;
                    HeaderText.Text = new TSGetLangs(lang_path).TSReadLangs("Header", "header_file_hash");
                    Header_image_reloader(1);
                }
                FileHashAlgorithmSelect.SelectedIndex = hashMode;
                file_hash_algorithm_mode = hashMode;
                File_select_clear_function();
                if (await File_hash_process_paths(files, false) && !closeAfterFileOperation && !IsDisposed && !Disposing)
                    FileHashStartBtn_Click(FileHashStartBtn, EventArgs.Empty);
                if (!closeAfterFileOperation && !IsDisposed && !Disposing)
                {
                    if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
                    BringToFront();
                    Activate();
                }
            }
            catch (Exception ex) { Debug.WriteLine(ex); }
        }
        // UPDATE CHECK ENGINE
        // ======================================================================================================
        private void CheckForUpdatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _ = Software_update_check(1);
            }
            catch (Exception) { }
        }
        private int _tsUpdateCheckActive;

        private bool CanRunUpdateCheck() => !IsDisposed && !Disposing;

        public async Task Software_update_check(int _check_update_ui)
        {
            if (!CanRunUpdateCheck() || Interlocked.Exchange(ref _tsUpdateCheckActive, 1) != 0) return;
            try
            {
                var language = new TSGetLangs(lang_path);
                SetUpdateMenuEnabled(false);
                if (!TSUpdaterBridge.TryVersion(Application.ProductVersion, out Version local))
                    throw new InvalidDataException();
                Version online = await TSUpdaterBridge.CheckOnlineAsync(Application.ProductName, TS_LinkSystem.github_link_lv);
                if (!CanRunUpdateCheck()) return;
                string current = TSUpdaterBridge.DisplayVersion(local);
                string latest = TSUpdaterBridge.DisplayVersion(online);
                string title = string.Format(language.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName);
                if (online > local)
                {
                    DialogResult answer = TS_MessageBoxEngine.TS_MessageBox(this, 5,
                        string.Format(language.TSReadLangs("SoftwareUpdate", "su_available"), Application.ProductName, "\n\n", current, "\n", latest, "\n\n"), title);
                    if (answer != DialogResult.Yes || !CanRunUpdateCheck()) return;
                    var launch = await TSUpdaterBridge.LaunchAsync(Application.StartupPath, Program.updater_exe_name, Application.ProductName);
                    if (!CanRunUpdateCheck()) return;
                    switch (launch)
                    {
                        case UpdaterLaunchResult.Ready:
                            Application.Exit();
                            return;
                        case UpdaterLaunchResult.Busy:
                            TS_MessageBoxEngine.TS_MessageBox(this, 1, language.TSReadLangs("SoftwareUpdate", "su_ts_updater_c_running"), title);
                            return;
                        case UpdaterLaunchResult.Missing:
                            TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(language.TSReadLangs("SoftwareUpdate", "su_ts_updater_not_available"), Program.updater_exe_name), title);
                            Process.Start(new ProcessStartInfo(TS_LinkSystem.github_link_lr) { UseShellExecute = true });
                            return;
                        case UpdaterLaunchResult.Untrusted:
                            TS_MessageBoxEngine.TS_MessageBox(this, 3, language.TSReadLangs("TSUpdater", "tsu_error_release_integrity"), title);
                            return;
                        default:
                            TS_MessageBoxEngine.TS_MessageBox(this, 3, language.TSReadLangs("TSUpdater", "tsu_error_during_operation"), title);
                            return;
                    }
                }
                if (_check_update_ui == 1)
                {
                    string result = local == online
                        ? string.Format(language.TSReadLangs("SoftwareUpdate", "su_not_available"), Application.ProductName, "\n", current)
                        : string.Format(language.TSReadLangs("SoftwareUpdate", "su_newer"), "\n\n", $"v{current}");
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, result, title);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex, "Software_update_check()");
                if (_check_update_ui == 1 && CanRunUpdateCheck())
                {
                    var language = new TSGetLangs(lang_path);
                    string title = string.Format(language.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName);
                    string message = ex is InvalidDataException
                        ? language.TSReadLangs("TSUpdater", "tsu_error_version_invalid")
                        : (ex is HttpRequestException || ex is TaskCanceledException
                            ? string.Format(language.TSReadLangs("SoftwareUpdate", "su_not_connection"), "\n\n")
                            : language.TSReadLangs("TSUpdater", "tsu_error_during_operation"));
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, message, title);
                }
            }
            finally
            {
                Interlocked.Exchange(ref _tsUpdateCheckActive, 0);
                if (!IsDisposed && !Disposing) SetUpdateMenuEnabled(true);
            }
        }
        private void SetUpdateMenuEnabled(bool enabled)
        {
            try
            {
                if (IsDisposed || Disposing) return;
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => checkForUpdatesToolStripMenuItem.Enabled = enabled));
                }
                else
                {
                    checkForUpdatesToolStripMenuItem.Enabled = enabled;
                }
            }
            catch { }
        }
        // DONATE LINK
        // ======================================================================================================
        private void DonateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(TS_LinkSystem.ts_donate) { UseShellExecute = true });
            }
            catch (Exception) { }
        }
        // TS TOOL LAUNCHER MODULE
        // ======================================================================================================
        private void TSToolLauncher<T>(string formName, string langKey) where T : Form, new()
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                T tool = new T { Name = formName };
                if (Application.OpenForms[formName] == null)
                {
                    tool.Show();
                }
                else
                {
                    if (Application.OpenForms[formName].WindowState == FormWindowState.Minimized)
                    {
                        Application.OpenForms[formName].WindowState = FormWindowState.Normal;
                    }
                    string public_message = string.Format(software_lang.TSReadLangs("HeaderHelp", "header_help_info_notification"), software_lang.TSReadLangs("HeaderMenu", langKey));
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, public_message);
                    Application.OpenForms[formName].Activate();
                }
            }
            catch (Exception) { }
        }
        // ABOUT
        // ======================================================================================================
        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TSToolLauncher<VimeraAbout>("vimera_about", "header_menu_about");
        }
        // EXIT
        // ======================================================================================================
        private void Vimera_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (scanningFiles || FileHash_BG_Worker.IsBusy)
            {
                e.Cancel = true;
                closeAfterFileOperation = true;
                StopCtxPipeServer();
                scanCancellation?.Cancel();
                if (FileHash_BG_Worker.IsBusy) { file_hash_cancel_async = 1; FileHash_BG_Worker.CancelAsync(); }
                return;
            }
            StopCtxPipeServer();
            ctx_aggregator?.Stop();
            ctx_aggregator?.Dispose();
            ctx_batches.Clear();
            StopFileHashTimer();
            file_hash_ui_timer?.Dispose();
            try { SystemEvents.UserPreferenceChanged -= SystemEvents_UserPreferenceChanged; } catch { }
            Application.Exit();
        }
    }
}