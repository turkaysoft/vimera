// ======================================================================================================
// Vimera - Hash Analysis Software
// © Copyright 2023-2026, Eray Türkay.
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
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
// TS MODULES
using static Vimera.TSCrcChecksumModule;
using static Vimera.TSModules;

namespace Vimera {
    public partial class VimeraMain : Form {
        public VimeraMain(){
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
        private readonly List<string> ctx_file_buffer = new List<string>();
        private int ctx_hash_buffer = -1;
        private readonly object ctx_buffer_lock = new object();
        private System.Windows.Forms.Timer ctx_aggregator;
        private volatile bool ctx_pipe_running;
        private bool ctx_followup_needed;
        // HASH ALGORITHMS
        // ======================================================================================================
        private readonly string[] hash_algorithms = { "Binary", "Base64", "CRC-32", "CRC-64", "RIPEMD-160", "MD5", "SHA-1", "SHA-256", "SHA-384", "SHA-512" };
        private readonly HashSet<string> checksumExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase){ ".crc32", ".crc64", ".md5", ".sha1", ".sha256", ".sha384", ".sha512" };
        private readonly HashSet<string> validExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".txt", ".csv", ".xml", ".json", ".md", ".crc32", ".crc64", ".md5", ".sha1", ".sha256", ".sha384", ".sha512" };
        // FILE HASH
        // ======================================================================================================
        int file_hash_algorithm_mode, file_hash_process_end, file_hash_preloader = 0, file_hash_cancel_async = 0;
        bool file_hash_timer_mode;
        // ======================================================================================================
        // COLOR MODES / Index Mode | 0 = Dark - 1 = Light
        readonly List<Color> btn_colors_active = new List<Color>(){ Color.Transparent };
        static readonly List<Color> header_colors = new List<Color>(){ Color.Transparent, Color.Transparent, Color.Transparent };
        // HEADER SETTINGS
        // ======================================================================================================
        private class HeaderMenuColors : ToolStripProfessionalRenderer{
            public HeaderMenuColors() : base(new HeaderColors()){ }
            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e){ e.ArrowColor = header_colors[1]; base.OnRenderArrow(e); }
            protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e){
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float dpiScale = TSDpiHelper.Scale(g.DpiX);
                Rectangle rect = e.ImageRectangle;
                using (Pen anti_alias_pen = new Pen(header_colors[2], 2.2f * dpiScale)){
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
        private class HeaderColors : ProfessionalColorTable{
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
        private void ApplyDpiScaling(){
            if (IsDisposed || Disposing) return;
            try{
                ScaleMainTables();
                TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi);
                try{
                    int btn_dpi_height = FileHashAlgorithmSelect.Height + 2;
                    FileHashExportHashsBtn.Height = btn_dpi_height;
                    FileHashCompareBtn.Height = btn_dpi_height;
                }catch{ }
            }catch (Exception){ }
        }
        private void ScaleMainTables(int dpiOverride = 0){
            try{
                TSDpiHelper.ScaleDataGridView(FileHashDGV, new[]{ 250, 100 }, 32, dpiOverride: dpiOverride);
            }catch (Exception){ }
        }
        protected override void OnDpiChanged(DpiChangedEventArgs e){
            base.OnDpiChanged(e);
            try{
                this.SuspendLayout();
                ApplyDpiScaling();
                if (e.DeviceDpiNew != e.DeviceDpiOld)
                    Theme_engine(theme);
                MainContent?.PerformLayout();
                try{ MainContent?.SelectedTab?.Invalidate(true); }catch{ }
                this.ResumeLayout(true);
                this.PerformLayout();
                this.Invalidate(true);
            }catch (Exception){ }
        }
        // LOAD SOFTWARE SETTINGS
        // ======================================================================================================
        private void RunSoftwareEngine(){
            try{
                ApplyDpiScaling();
                foreach (TabPage tp in MainContent.TabPages){
                    try{ var _ = tp.Handle; }catch{ }
                }
                // FILE HASH PRELOAD
                // ======================================================================================================
                for (int i = 2; i <= hash_algorithms.Length - 1; i++){
                    if (i != 4){
                        FileHashAlgorithmSelect.Items.Add(hash_algorithms[i]);
                    }
                }
                FileHashAlgorithmSelect.SelectedIndex = 3;
                // DVG
                FileHashDGV.Columns.Add("FileHash", "FileHash");
                FileHashDGV.Columns.Add("TextHash", "TextHash");
                FileHashDGV.Columns.Add("HashCompare", "HashCompare");
                foreach (DataGridViewColumn OSD_Column in FileHashDGV.Columns){
                    OSD_Column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
                // DGV WIDTH - HEIGHT - PADDING (applied after columns are created)
                // ======================================================================================================
                ApplyDpiScaling();
                FileHashDGV.ClearSelection();
                // TEXT HASH PRELOAD
                // ======================================================================================================
                for (int i = 0; i <= hash_algorithms.Length - 1; i++){
                    TextHashAlgorithmSelect.Items.Add(hash_algorithms[i]);
                }
                TextHashAlgorithmSelect.SelectedIndex = 6;
                for (int i = 0; i <= 2; i++){
                    TextHashSaltingLocateMode.Items.Add(i);
                }
                TextHashSaltingLocateMode.SelectedIndex = 0;
            }catch (Exception){ }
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
        private void Vimera_Load(object sender, EventArgs e){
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
        private void FileHashAlgorithmSelect_SelectedIndexChanged(object sender, EventArgs e){
            file_hash_algorithm_mode = FileHashAlgorithmSelect.SelectedIndex;
            if (file_hash_preloader == 1){
               FileHashStartBtn.Enabled = true;
            }
        }
        // FILE HASH DRAG ENTER FUNCTION
        // ======================================================================================================
        private void FileHashPanel_DragEnter(object sender, DragEventArgs e){
            if (e.Data.GetDataPresent(DataFormats.FileDrop, false)){
                e.Effect = DragDropEffects.All;
            }
        }
        // FILE HASH DRAG AND DROP PROCESS
        // ======================================================================================================
        private void FileHashPanel_DragDrop(object sender, DragEventArgs e){
            if (e.Data.GetDataPresent(DataFormats.FileDrop)){
                try{
                    var select_files = (string[])e.Data.GetData(DataFormats.FileDrop);
                    File_select_clear_function();
                    File_hash_process_paths(select_files);
                }catch (Exception){ }
            }
        }
        // FILE HASH CLIPBOARD PASTE PROCESS (CTRL+V)
        // ======================================================================================================
        private bool File_hash_paste_clipboard(){
            try{
                if (!Clipboard.ContainsFileDropList())
                    return false;
                var paste_files = Clipboard.GetFileDropList();
                if (paste_files == null || paste_files.Count == 0)
                    return false;
                File_select_clear_function();
                File_hash_process_paths(paste_files.Cast<string>());
                return true;
            }catch (Exception){
                return false;
            }
        }
        // FILE HASH PROCESS SELECTED PATHS (SHARED BY DRAG & DROP AND CLIPBOARD PASTE)
        // ======================================================================================================
        private void File_hash_process_paths(IEnumerable<string> select_paths){
            try{
                foreach (var path in select_paths){
                    if (Directory.Exists(path)){
                        string[] file_list = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories);
                        var sorted_file_list = file_list.Where(file => !Is_hidden_system_file(file)).OrderBy(file => TSNaturalSortKey(file)).ToArray();
                        foreach (string file in sorted_file_list){
                            string ext = Path.GetExtension(file);
                            if (checksumExtensions.Contains(ext)){
                                ChecksumFileImport(file);
                            }else{
                                File_select_process_function(file);
                            }
                        }
                    }else if (File.Exists(path)){
                        string ext = Path.GetExtension(path);
                        if (checksumExtensions.Contains(ext)){
                            ChecksumFileImport(path);
                        }else{
                            File_select_process_function(path);
                        }
                    }
                }
                FileHashRowsTotalSize();
                FileHashDGV.ClearSelection();
            }catch (Exception){ }
        }
        // FILE HASH HIDDEN / SYSTEM FILE CHECK (SKIPPED DURING FOLDER SCAN)
        // ======================================================================================================
        private static bool Is_hidden_system_file(string filePath){
            try{
                FileAttributes attributes = File.GetAttributes(filePath);
                return (attributes & (FileAttributes.Hidden | FileAttributes.System)) != 0;
            }catch (Exception){
                return false;
            }
        }
        // FILE HASH SELECT FILE BTN
        // ======================================================================================================
        private void FileHashSelectFileBtn_Click(object sender, EventArgs e){
            try{
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                using (var select_file = new OpenFileDialog()){
                    string allFilesFilter = software_lang.TSReadLangs("FileHashTool", "fht_all_files") + " (*.*)|*.*";
                    select_file.Filter = allFilesFilter;
                    select_file.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    select_file.Title = Application.ProductName + " - " + software_lang.TSReadLangs("FileHashTool", "fht_file_select_notification");
                    select_file.Multiselect = true;
                    if (select_file.ShowDialog() == DialogResult.OK){
                        File_select_clear_function();
                        var sortedFileNames = select_file.FileNames.OrderBy(name => TSNaturalSortKey(name)).ToArray();
                        foreach (string file in sortedFileNames){
                            string ext = Path.GetExtension(file);
                            if (checksumExtensions.Contains(ext)){
                                ChecksumFileImport(file);
                            }else{
                                File_select_process_function(file);
                            }
                        }
                        FileHashRowsTotalSize();
                        FileHashDGV.ClearSelection();
                    }
                }
            }catch (Exception){ }
        }
        // FILE HASH FILE SELECT PROCESS FUNCTION
        // ======================================================================================================
        private void File_select_process_function(string get_file){
            double file_size = new FileInfo(get_file).Length; // Byte
            FileHashDGV.Rows.Add(get_file, TS_FormatSize(file_size));
        }
        // FILE HASH IMPORTED TOTAL FILE SIZE
        // ======================================================================================================
        private void FileHashRowsTotalSize(){
            try{
                if (FileHashSizer.Visible == false){ FileHashSizer.Visible = true; }
                double file_hash_rows_total_size = 0;
                foreach (DataGridViewRow get_rows in FileHashDGV.Rows){
                    if (get_rows.Cells[1].Value is string fileSizeText && Regex.IsMatch(fileSizeText, @"([\d,.]+)\s?(B|KB|MB|GB|TB|PB|EB|ZB|YB)", RegexOptions.IgnoreCase)){
                        var regex_match = Regex.Match(fileSizeText, @"([\d,.]+)\s?(B|KB|MB|GB|TB|PB|EB|ZB|YB)", RegexOptions.IgnoreCase);
                        string numberPart = regex_match.Groups[1].Value.Replace(",", ".");
                        string unitPart = regex_match.Groups[2].Value;
                        if (double.TryParse(numberPart, NumberStyles.Any, CultureInfo.InvariantCulture, out double size)){
                            file_hash_rows_total_size += TS_FormatSizeToByte(size, unitPart);
                        }
                    }
                }
                FileHashSizer.Text = TS_FormatSize(file_hash_rows_total_size);
            }catch (Exception){ }
        }
        // FILE HASH UNHASHED ROW CHECK (context menu follow-up pass)
        // ======================================================================================================
        private bool HasUnhashedFileHashRows(){
            try{
                if (FileHashDGV.Columns.Count < 3)
                    return false;
                foreach (DataGridViewRow get_rows in FileHashDGV.Rows){
                    if (get_rows.IsNewRow)
                        continue;
                    object hashValue = get_rows.Cells[2].Value;
                    if (hashValue == null || string.IsNullOrWhiteSpace(hashValue.ToString()))
                        return true;
                }
            }catch (Exception){ }
            return false;
        }
        // CHECKSUM FILE IMPORTS
        // ======================================================================================================
        private void ChecksumFileImport(string filePath){
            try{
                foreach (var line in File.ReadLines(filePath)){
                    if (string.IsNullOrWhiteSpace(line))
                        continue;
                    var parts = line.Split(new char[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length < 2)
                        continue;
                    string file = parts[1].Trim();
                    if (File.Exists(file)){
                        File_select_process_function(file);
                    }
                }
            }catch (Exception){ }
        }
        // FILE HASH FILE SELECT CLEAR FUNCTION
        // ======================================================================================================
        private void File_select_clear_function(){
            FileHashDGV.Rows.Clear();
            FileHashStartBtn.Enabled = true;
            FileHashCompareTextBox.Visible = false;
            FileHashCompareTextBox.Enabled = false;
            FileHashCompareTextBox.Text = string.Empty;
            FileHashCompareBtn.Visible = false;
            FileHashCompareBtn.Enabled = false;
            FileHashUpperHashMode.Visible = false;
            FileHashUpperHashMode.Checked = false;
            FileHashExportHashsBtn.Visible = false;
            FileHashTimer.Visible = false;
            file_hash_process_end = 0;
        }
        // FILE HASH ASYNC ALGORITHM
        // ======================================================================================================
        private int FileHashTotalFiles;
        private List<int> FileProgressList;
        private void FileHash_BG_Worker_DoWork(object sender, DoWorkEventArgs e){
            if (FileHash_BG_Worker.CancellationPending){
                e.Cancel = true;
                return;
            }
            //
            file_hash_timer_mode = true;
            try{
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                //
                Task file_hash_timers = new Task(File_hash_timer);
                file_hash_timers.Start();
                //
                int buffer_size = 128 * 1024; // 128 KB
                //
                FileHashTotalFiles = FileHashDGV.Rows.Count;
                FileProgressList = new List<int>(new int[FileHashTotalFiles]);
                //
                object lockObject = new object();
                int processedFiles = 0;
                //
                var fileRows = FileHashDGV.Rows.Cast<DataGridViewRow>().Select((row, index) => new { Index = index, FilePath = row.Cells[0].Value?.ToString(), Row = row }).Where(x => !string.IsNullOrEmpty(x.FilePath)).ToList();
                Parallel.ForEach(fileRows, (item, state) => {
                    if (FileHash_BG_Worker.CancellationPending){
                        state.Stop();
                        return;
                    }
                    try{
                        byte[] buffer = new byte[buffer_size];
                        long total_bytes_read = 0;
                        using (Stream file = File.OpenRead(item.FilePath))
                        using (HashAlgorithm hasher = GetHashAlgorithm(file_hash_algorithm_mode)){
                            if (hasher == null)
                                return;

                            long size = file.Length;
                            int bytes_read;

                            do{
                                if (FileHash_BG_Worker.CancellationPending){
                                    state.Stop();
                                    return;
                                }

                                bytes_read = file.Read(buffer, 0, buffer_size);
                                total_bytes_read += bytes_read;
                                hasher.TransformBlock(buffer, 0, bytes_read, null, 0);
                                int progressPercentage = (int)((double)total_bytes_read / size * 100);
                                lock (lockObject){
                                    FileProgressList[item.Index] = progressPercentage;
                                }
                            } while (bytes_read > 0);
                            hasher.TransformFinalBlock(buffer, 0, 0);
                            //
                            if (item.Row.DataGridView.InvokeRequired){
                                item.Row.DataGridView.Invoke((MethodInvoker)(() => {
                                    item.Row.Cells[2].Value = HashStringRotate(hasher.Hash);
                                }));
                            }else{
                                item.Row.Cells[2].Value = HashStringRotate(hasher.Hash);
                            }
                        }
                        //
                        lock (lockObject){
                            processedFiles++;
                            int overallProgress = (int)((double)processedFiles / FileHashTotalFiles * 100);
                            FileHash_BG_Worker.ReportProgress(overallProgress);
                        }
                    }catch (Exception){ }
                });
            }finally{
                file_hash_timer_mode = false;
            }
        }
        // HASH ALGORITHM SELECTION METHOD
        private HashAlgorithm GetHashAlgorithm(int algorithmMode){
            switch (algorithmMode){
                case 0: return new TSCrc32();
                case 1: return new TSCrc64();
                case 2: return MD5.Create();
                case 3: return SHA1.Create();
                case 4: return SHA256.Create();
                case 5: return SHA384.Create();
                case 6: return SHA512.Create();
                default: return null;
            }
        }
        // FILE HASH PROCESS CHANGED
        // ======================================================================================================
        private void FileHash_BG_Worker_ProgressChanged(object sender, ProgressChangedEventArgs e){
            Text = TS_VersionEngine.TS_SoftwareVersion(0) + " - " + "%" + e.ProgressPercentage;
            FileHashLoadFE_Panel.Width = e.ProgressPercentage * FileHashLoadBG_Panel.Width / 100;
        }
        // FILE HASH PROCESS RUNWORKER COMPLETED
        // ======================================================================================================
        private void FileHash_BG_Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e){
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            Text = TS_VersionEngine.TS_SoftwareVersion(0);
            //
            FileProgressList = null;
            FileHashTotalFiles = 0;
            //
            if (file_hash_cancel_async == 1){
                try{ ctx_followup_needed = false; }catch{ }
                File_hash_disabled_ui_cancel_async();
                TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("FileHashTool", "fht_hash_cancel"));
            }else{
                bool ctx_followup = false;
                try{
                    ctx_followup = ctx_followup_needed;
                    ctx_followup_needed = false;
                }catch{ }
                if (ctx_followup){
                    try{
                        if (HasUnhashedFileHashRows() && !FileHash_BG_Worker.IsBusy){
                            File_hash_disabled_ui();
                            try{ FileHashLoadFE_Panel.Width = 0; }catch{ }
                            FileHash_BG_Worker.RunWorkerAsync();
                            return;
                        }
                    }catch{ }
                }
                File_hash_enabled_ui();
                TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("FileHashTool", "fht_hash_success"));
            }
        }
        // FILE HASH STRING GENERATE
        // ======================================================================================================
        private static string HashStringRotate(byte[] hash_bytes){
            StringBuilder hash = new StringBuilder(256);
            foreach (byte be in hash_bytes){
                hash.Append(be.ToString("X2").ToLower());
            }
            return hash.ToString();
        }
        // FILE HASH START BTN
        // ======================================================================================================
        private void FileHashStartBtn_Click(object sender, EventArgs e){
            try{
                FileHash_BG_Worker.RunWorkerAsync();
                File_hash_disabled_ui();
            }catch (Exception){ }
        }
        // FILE HASH STOP BTN
        // ======================================================================================================
        private void FileHashStopBtn_Click(object sender, EventArgs e){
            try{
                FileHash_BG_Worker.CancelAsync();
                file_hash_cancel_async = 1;
            }catch (Exception){ }
        }
        // FILE HASH DISABLED UI
        // ======================================================================================================
        private void File_hash_disabled_ui(){
            FileHashStopBtn.Enabled = true;
            FileHashLoadBG_Panel.Visible = true;
            FileHashTimer.Visible = true;
            FileHashAlgorithmSelect.Enabled = false;
            FileHashSelectFileBtn.Enabled = false;
            FileHashStartBtn.Enabled = false;
            FileHashDGV.ClearSelection();
            FileHashPanel.AllowDrop = false;
        }
        // FILE HASH ENABLED UI
        // ======================================================================================================
        private void File_hash_enabled_ui(){
            FileHashStopBtn.Enabled = false;
            file_hash_timer_mode = false;
            FileHashAlgorithmSelect.Enabled = true;
            FileHashSelectFileBtn.Enabled = true;
            FileHashUpperHashMode.Visible = true;
            FileHashExportHashsBtn.Visible = true;
            FileHashLoadBG_Panel.Visible = false;
            FileHashCompareTextBox.Visible = true;
            FileHashCompareTextBox.Enabled = true;
            FileHashCompareBtn.Visible = true;
            FileHashPanel.AllowDrop = true;
            try{
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                int rowCount = FileHashDGV.Rows.Count;
                for (int i = 0; i < rowCount; i++){
                    var cellValue = FileHashDGV.Rows[i].Cells[2].Value;
                    if (string.IsNullOrEmpty(cellValue as string)){
                        FileHashDGV.Rows[i].Cells[2].Value = software_lang.TSReadLangs("FileHashTool", "fht_unreadable");
                    }
                }
            }catch (Exception ){ }
            if (WindowState == FormWindowState.Minimized){
                WindowState = FormWindowState.Normal;
            }
            file_hash_process_end = 1;
            file_hash_preloader = 1;
        }
        // FILE HASH CANCEL ASYNC FILE HASH DISABLED UI
        // ======================================================================================================
        private void File_hash_disabled_ui_cancel_async(){
            file_hash_cancel_async = 0;
            FileHashStartBtn.Enabled = true;
            FileHashStopBtn.Enabled = false;
            file_hash_timer_mode = false;
            FileHashTimer.Visible = false;
            FileHashAlgorithmSelect.Enabled = true;
            FileHashSelectFileBtn.Enabled = true;
            FileHashLoadBG_Panel.Visible = false;
            FileHashPanel.AllowDrop = true;
            if (WindowState == FormWindowState.Minimized){
                WindowState = FormWindowState.Normal;
            }
            file_hash_process_end = 1;
            file_hash_preloader = 1;
        }
        // FILE HASH VALUE UPPER & LOWER CASE FUNCTION
        // ======================================================================================================
        private void FileHashUpperHashMode_CheckedChanged(object sender, EventArgs e){
            try{
                if (FileHashUpperHashMode.Checked == true){
                    for (int i = 0; i<= FileHashDGV.Rows.Count - 1; i++){
                        var cellValue = FileHashDGV.Rows[i].Cells[2].Value;
                        if (cellValue != null){
                            FileHashDGV.Rows[i].Cells[2].Value = cellValue.ToString().ToUpper();
                        }
                    }
                }else if (FileHashUpperHashMode.Checked == false){
                    for (int i = 0; i <= FileHashDGV.Rows.Count - 1; i++){
                        var cellValue = FileHashDGV.Rows[i].Cells[2].Value;
                        if (cellValue != null){
                            FileHashDGV.Rows[i].Cells[2].Value = cellValue.ToString().ToLower();
                        }
                    }
                }
            }catch (Exception){ }
        }
        // FILE HASH DGV CELL CLICK COPY HASH
        // ======================================================================================================
        private void FileHashDGV_CellDoubleClick(object sender, DataGridViewCellEventArgs e){
            try{
                if (file_hash_process_end == 1){
                    TSGetLangs software_lang = new TSGetLangs(lang_path);
                    if (Clipboard.GetText() != FileHashDGV.Rows[e.RowIndex].Cells[2].Value.ToString()){
                        Clipboard.SetText(FileHashDGV.Rows[e.RowIndex].Cells[2].Value.ToString());
                        //FileHashDGV.ClearSelection();
                        TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("FileHashTool", "fht_hash_value_copy_success"));
                    }
                }
            }catch (Exception){ }
        }
        // FILE HASH COMPARE BTN ENABLED CHECK MODE
        // ======================================================================================================
        private void FileHashCompareTextBox_TextChanged(object sender, EventArgs e){
            if (!string.IsNullOrEmpty(FileHashCompareTextBox.Text)){
                FileHashCompareBtn.Enabled = true;
            }else{
                FileHashCompareBtn.Enabled = false;
            }
        }
        // FILE HASH COMPARE
        // ======================================================================================================
        private void FileHashCompareBtn_Click(object sender, EventArgs e){
            try{
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                if (FileHashDGV.SelectedRows.Count > 0){
                    string generate_hash_value = FileHashDGV.Rows[FileHashDGV.CurrentCell.RowIndex].Cells[2].Value.ToString().ToLower();
                    string original_value = FileHashCompareTextBox.Text.Trim().ToLower();
                    if (original_value == generate_hash_value){
                        TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("FileHashTool", "fht_hash_match"));
                    }else{
                        TS_MessageBoxEngine.TS_MessageBox(this, 3, software_lang.TSReadLangs("FileHashTool", "fht_hash_not_match"));
                    }
                    FileHashDGV.ClearSelection();
                }else{
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("FileHashTool", "fht_hash_select_notification"));
                }
            }catch (Exception){ }
        }
        // FILE HASH TIMER
        // ======================================================================================================
        private void File_hash_timer(){
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            try{
                while (file_hash_timer_mode){
                    TimeSpan elapsed = stopwatch.Elapsed;
                    int fh_second = (int)elapsed.TotalSeconds % 60;
                    int fh_minute = (int)(elapsed.TotalMinutes % 60);
                    int fh_hour = (int)elapsed.TotalHours;
                    string time = string.Format("{0:D2}:{1:D2}:{2:D2}", fh_hour, fh_minute, fh_second);
                    if (FileHashTimer.InvokeRequired){
                        FileHashTimer.BeginInvoke((MethodInvoker)(() => FileHashTimer.Text = time));
                    }else{
                        FileHashTimer.Text = time;
                    }
                    Thread.Sleep(1000);
                }
            }catch (Exception){ }
        }
        // FILE HASH EXPORT HASH DATA
        // ======================================================================================================
        readonly List<string> PrintEngineList = new List<string>();
        private void FileHashExportHashsBtn_Click(object sender, EventArgs e){
            try{
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                string file_hash_current_mode = "";
                var hashAlgorithms = new Dictionary<int, string>{
                    { 0, "fhpe_document_crc32" },
                    { 1, "fhpe_document_crc64" },
                    { 2, "fhpe_document_md5" },
                    { 3, "fhpe_document_sha1" },
                    { 4, "fhpe_document_sha256" },
                    { 5, "fhpe_document_sha384" },
                    { 6, "fhpe_document_sha512" }
                };
                if (hashAlgorithms.TryGetValue(file_hash_algorithm_mode, out var hashAlgorithmKey)){
                    file_hash_current_mode = software_lang.TSReadLangs("FileHashPrintEngine", hashAlgorithmKey) + $" (*.{hashAlgorithmKey.Split('_')[2]})|*.{hashAlgorithmKey.Split('_')[2]}";
                }
                //
                for (int i = 0; i < FileHashDGV.Rows.Count; i++){
                    if (!FileHashDGV.Rows[i].IsNewRow){
                        PrintEngineList.Add(FileHashDGV.Rows[i].Cells[2].Value?.ToString().Trim() + "  " + FileHashDGV.Rows[i].Cells[0].Value?.ToString().Trim());
                    }
                }
                //
                SaveFileDialog save_engine = new SaveFileDialog{
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    Title = string.Format(software_lang.TSReadLangs("FileHashPrintEngine", "fhpe_save_directory_notification"), Application.ProductName),
                    FileName = string.Format(software_lang.TSReadLangs("FileHashPrintEngine", "fhpe_save_file_name"), Application.ProductName),
                    Filter = file_hash_current_mode + "|" + software_lang.TSReadLangs("FileHashPrintEngine", "fhpe_document_txt") + " (*.txt)|*.txt"
                };
                try{
                    if (save_engine.ShowDialog() == DialogResult.OK){
                        String combinedText = String.Join(Environment.NewLine, PrintEngineList);
                        File.WriteAllText(save_engine.FileName, combinedText);
                        DialogResult vimera_print_engine_query = TS_MessageBoxEngine.TS_MessageBox(this, 5, string.Format(software_lang.TSReadLangs("FileHashPrintEngine", "fhpe_save_hash_success"), Application.ProductName, save_engine.FileName, "\n\n"));
                        if (vimera_print_engine_query == DialogResult.Yes){
                            Process.Start(save_engine.FileName);
                        }
                    }
                }finally{
                    PrintEngineList.Clear();
                    save_engine.Dispose();
                }
            }catch (Exception){ }
        }
        // ======================================================================================================
        // FILE HASH
        // ======================================================================================================
        // ======================================================================================================
        // TEXT HASH
        // ======================================================================================================
        // TEXT HASH ALGORITHM SELECT INDEX CHANGED
        // ======================================================================================================
        private void TextHashPanel_DragEnter(object sender, DragEventArgs e){
            if (e.Data.GetDataPresent(DataFormats.FileDrop, false)){
                e.Effect = DragDropEffects.All;
            }
        }
        private void TextHashPanel_DragDrop(object sender, DragEventArgs e){
            if (e.Data.GetDataPresent(DataFormats.FileDrop)){
                try{
                    TSGetLangs software_lang = new TSGetLangs(lang_path);
                    var selectedFiles = (string[])e.Data.GetData(DataFormats.FileDrop);
                    if (selectedFiles.Length > 1){
                        TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("TextHashTool", "tht_one_file_select")), "1");
                        return;
                    }
                    //
                    var get_file = selectedFiles.FirstOrDefault();
                    //
                    if (get_file != null && File.Exists(get_file)){
                        string fileExtension = Path.GetExtension(get_file).ToLower();
                        if (validExtensions.Contains(fileExtension)){
                            TextHashOriginalTextBox.Text = File.ReadAllText(get_file);
                        }else{
                            TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("TextHashTool", "tht_one_file_select_valid"), "\n\n", string.Join(", ", validExtensions)));
                        }
                    }
                }catch (Exception){ }
            }
        }
        private void TextHashAlgorithmSelect_SelectedIndexChanged(object sender, EventArgs e){
            TextUpdateHash();
        }
        // TEXT HASH ORIGINAL TEXTBOX TEXT CHANGED
        // ======================================================================================================
        private void TextHashOriginalTextBox_TextChanged(object sender, EventArgs e){
            TextHashUpdateUI();
            TextUpdateHash();
        }
        // TEXT HASH SALTING TEXTBOX TEXT CHANGED
        // ======================================================================================================
        private void TextHashSaltingTextBox_TextChanged(object sender, EventArgs e){
            TextUpdateHash();
        }
        // TEXT HASH SALTING LOCATE MODE INDEX CHANGED
        // ======================================================================================================
        private void TextHashSaltingLocateMode_SelectedIndexChanged(object sender, EventArgs e){
            TextUpdateHash();
        }
        // TEXT HASH SALTING MODE CHECKED CHANGED
        // ======================================================================================================
        private void TextHashSaltingMode_CheckedChanged(object sender, EventArgs e){
            TextHashSaltingTextBox.Enabled = TextHashSaltingMode.Checked;
            TextHashSaltingLocateMode.Visible = TextHashSaltingMode.Checked;
            TextUpdateHash();
        }
        private void TextUpdateHash(){
            if (!string.IsNullOrWhiteSpace(TextHashOriginalTextBox.Text)){
                Text_hash_engine(
                    TextHashAlgorithmSelect.SelectedIndex,
                    TextHashSaltingMode.Checked,
                    TextHashSaltingLocateMode.SelectedIndex,
                    TextHashOriginalTextBox.Text
                );
            }else{
                TextHashSaltingMode.Enabled = false;
                TextHashSaltingMode.Checked = false;
                TextHashResultCopyBtn.Enabled = false;
                TextHashResultTextBox.Text = string.Empty;
            }
        }
        private void TextHashUpdateUI(){
            bool isTextNotEmpty = !string.IsNullOrWhiteSpace(TextHashOriginalTextBox.Text);
            TextHashSaltingMode.Enabled = isTextNotEmpty;
            TextHashResultCopyBtn.Enabled = isTextNotEmpty;
        }
        // TEXT HASH ENGINE
        // ======================================================================================================
        private void Text_hash_engine(int hash_mode, bool salt_mode, int salt_locate_mode, string original_text){
            try{
                if (salt_mode){
                    string salt = TextHashSaltingTextBox.Text;
                    switch (salt_locate_mode){
                        case 0:
                            original_text = salt + original_text;
                            break;
                        case 1:
                            original_text += salt;
                            break;
                        case 2:
                            original_text = salt + original_text + salt;
                            break;
                    }
                }
                TextHashResultTextBox.Text = TextComputeHash(hash_mode, original_text);
            }catch (Exception){ }
        }
        private string TextComputeHash(int hash_mode, string original_text){
            byte[] inputBytes = Encoding.UTF8.GetBytes(original_text);
            byte[] hashBytes;
            switch (hash_mode){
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
                    using (var ripemd160 = new RIPEMD160Managed()){
                        hashBytes = ripemd160.ComputeHash(inputBytes);
                        return HashStringRotate(hashBytes);
                    }
                case 5:
                    using (MD5 md5 = MD5.Create()){
                        hashBytes = md5.ComputeHash(inputBytes);
                        return HashStringRotate(hashBytes);
                    }
                case 6:
                    using (SHA1 sha1 = SHA1.Create()){
                        hashBytes = sha1.ComputeHash(inputBytes);
                        return HashStringRotate(hashBytes);
                    }
                case 7:
                    using (SHA256 sha256 = SHA256.Create()){
                        hashBytes = sha256.ComputeHash(inputBytes);
                        return HashStringRotate(hashBytes);
                    }
                case 8:
                    using (SHA384 sha384 = SHA384.Create()){
                        hashBytes = sha384.ComputeHash(inputBytes);
                        return HashStringRotate(hashBytes);
                    }
                case 9:
                    using (SHA512 sha512 = SHA512.Create()){
                        hashBytes = sha512.ComputeHash(inputBytes);
                        return HashStringRotate(hashBytes);
                    }
                default:
                    throw new NotSupportedException("Unsupported hash mode.");
            }
        }
        // BINARY CONVERTER
        // ======================================================================================================
        public static string ToBinary(byte[] hash_data){
            return string.Join(" ", hash_data.Select(hash_byte => Convert.ToString(hash_byte, 2).PadLeft(8, '0')));
        }
        // COPY TEXT HASH RESULT
        // ======================================================================================================
        private void TextHashResultCopyBtn_Click(object sender, EventArgs e){
            try{
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                if (Clipboard.GetText() != TextHashResultTextBox.Text){
                    Clipboard.SetText(TextHashResultTextBox.Text);
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("TextHashTool", "tht_hash_copy_notiftication"));
                }
            }catch (Exception){ }
        }
        // ======================================================================================================
        // TEXT HASH
        // ======================================================================================================
        // ======================================================================================================
        // HASH COMPARE
        // ======================================================================================================
        // HASH COMPARE FIRST HASH VALUE TEXT CHANGED
        // ======================================================================================================
        private void FirstHashValueTextBox_TextChanged(object sender, EventArgs e){
            if (!string.IsNullOrEmpty(FirstHashValueTextBox.Text)){
                SecondHashValueTextBox.Enabled = true;
                if (!string.IsNullOrEmpty(SecondHashValueTextBox.Text)){
                    Hash_compare_engine();
                }
            }else{
                SecondHashValueTextBox.Enabled = false;
                HashCompareResult.Visible = false;
            }
        }
        // HASH COMPARE SECOND HASH VALUE TEXT CHANGED
        // ======================================================================================================
        private void SecondHashValueTextBox_TextChanged(object sender, EventArgs e){
            if (!string.IsNullOrEmpty(FirstHashValueTextBox.Text)){
                if (!string.IsNullOrEmpty(SecondHashValueTextBox.Text)){
                    Hash_compare_engine();
                }else{
                    HashCompareResult.Visible = false;
                }
            }
        }
        // HASH COMPARE ENGINE
        // ======================================================================================================
        private void Hash_compare_engine(){
            try{
                HashCompareResult.Visible = true;
                string hash_1 = FirstHashValueTextBox.Text.Trim().ToLower();
                string hash_2 = SecondHashValueTextBox.Text.Trim().ToLower();
                bool hashesMatch = hash_1 == hash_2;
                UpdateHashCompareText(hashesMatch);
                Dynamic_hash_compare_ui(hashesMatch);
            }catch (Exception){ }
        }
        private void Dynamic_hash_compare_ui(bool hashesMatch){
            string accentColorKey = hashesMatch ? "AccentGreen" : "AccentRed";
            Image resultImage = Convert.ToBoolean(theme) ? (hashesMatch ? Properties.Resources.ct_compare_success_light : Properties.Resources.ct_compare_failed_light) : (hashesMatch ? Properties.Resources.ct_compare_success_dark : Properties.Resources.ct_compare_failed_dark);
            var accentColor = TS_ThemeEngine.ColorMode(theme, accentColorKey);
            HashCompareResult.BackColor = accentColor;
            HashCompareResult.ForeColor = TS_ThemeEngine.ColorMode(theme, "HashCompareResultFE");
            HashCompareResult.FlatAppearance.BorderColor = accentColor;
            HashCompareResult.FlatAppearance.MouseDownBackColor = accentColor;
            HashCompareResult.FlatAppearance.MouseOverBackColor = accentColor;
            TSImageRenderer(HashCompareResult, resultImage, 22, ContentAlignment.MiddleRight);
        }
        private void UpdateHashCompareText(bool hashesMatch){
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            HashCompareResult.Text = " " + software_lang.TSReadLangs("HashCompareTool", hashesMatch ? "hct_values_match" : "hct_values_not_match");
        }
        // ROTATE BTNS
        // ======================================================================================================
        private void Active_page(object btn_target){
            Button active_btn = null;
            Disabled_page();
            if (btn_target != null){
                if (active_btn != (Button)btn_target){
                    active_btn = (Button)btn_target;
                    active_btn.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                    active_btn.Cursor = Cursors.Default;
                }
            }
        }
        private void Disabled_page(){
            foreach (Control disabled_btn in LeftPanel.Controls){
                disabled_btn.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                disabled_btn.Cursor = Cursors.Hand;
            }
        }
        private void FileHashBtn_Click(object sender, EventArgs e){
            Left_menu_preloader(1, sender);
        }
        private void TextHashBtn_Click(object sender, EventArgs e){
            Left_menu_preloader(2, sender);
        }
        private void HashCompareBtn_Click(object sender, EventArgs e){
            Left_menu_preloader(3, sender);
        }
        // DYNAMIC ARROW KEYS ROTATE
        // ======================================================================================================
        private void MainContent_Selecting(object sender, TabControlCancelEventArgs e){
            try{
                var tabButtons = new Dictionary<int, Button>{
                    { 0, FileHashBtn },
                    { 1, TextHashBtn },
                    { 2, HashCompareBtn }
                };
                if (!e.TabPage.Enabled){
                    e.Cancel = true;
                }else if (tabButtons.TryGetValue(MainContent.SelectedIndex, out var button)){
                    button.PerformClick();
                }
            }catch (Exception) { }
        }
        private void MainContent_SelectedIndexChanged(object sender, EventArgs e){
            try{
                // Refresh the selected page's DPI/layout (it may have missed the DPI change while hidden)
                int pageDpi = this.DeviceDpi;
                if (pageDpi <= 0) pageDpi = TSDpiHelper.BaseDpi;
                ScaleMainTables(pageDpi);
                var selectedTab = MainContent.SelectedTab;
                if (selectedTab != null && !selectedTab.IsDisposed){
                    selectedTab.PerformLayout();
                    selectedTab.Invalidate(true);
                }
            }catch (Exception){ }
        }
        // DYNAMIC LEFT MENU PRELOADER
        // ======================================================================================================
        private void Left_menu_preloader(int target_menu, object sender){
            try{
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                var menuTargets = new Dictionary<int, (TabPage tab, Button button, string headerKey)>{
                    { 1, (FileHash, FileHashBtn, "header_file_hash") },
                    { 2, (TextHash, TextHashBtn, "header_text_hash") },
                    { 3, (HashCompare, HashCompareBtn, "header_hash_compare") }
                };
                if (menu_btns != target_menu && menuTargets.TryGetValue(target_menu, out var target)){
                    MainContent.SelectedTab = target.tab;
                    if (!btn_colors_active.Contains(target.button.BackColor)){
                        Active_page(sender);
                    }
                    HeaderText.Text = software_lang.TSReadLangs("Header", target.headerKey);
                }
                menu_btns = target_menu;
                menu_rp = target_menu;
                Header_image_reloader(menu_btns);
            }catch (Exception){ }
        }
        // INTERFACE NAVIGATION: Returns the innermost focused control (used to skip paste overcomes on text inputs)
        // ======================================================================================================
        private Control Get_focused_control(){
            Control focused = this;
            while (focused is ContainerControl container && container.ActiveControl != null){
                focused = container.ActiveControl;
            }
            return focused;
        }
        // INTERFACE NAVIGATION: Prevents focus traps and enables cyclic page switching with arrow keys
        // ======================================================================================================
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData){
            // FILE HASH PAGE: CTRL+V PASTES COPIED FILES LIKE DRAG & DROP
            if (keyData == (Keys.Control | Keys.V) && MainContent.SelectedTab == FileHash && FileHashPanel.AllowDrop && !(Get_focused_control() is TextBoxBase)){
                if (File_hash_paste_clipboard()){
                    return true;
                }
            }
            if (keyData == Keys.Up || keyData == Keys.Down || keyData == Keys.Left || keyData == Keys.Right){
                // Let text inputs handle caret movement instead of changing pages.
                if (Get_focused_control() is TextBoxBase){
                    return base.ProcessCmdKey(ref msg, keyData);
                }
                int currentIndex = MainContent.SelectedIndex;
                int totalTabs = MainContent.TabCount;
                if (keyData == Keys.Down || keyData == Keys.Right){
                    MainContent.SelectedIndex = (currentIndex + 1) % totalTabs;
                }else if (keyData == Keys.Up || keyData == Keys.Left){
                    MainContent.SelectedIndex = (currentIndex - 1 + totalTabs) % totalTabs;
                }
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        // LANGUAGES SETTINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_lang = null;
        private void Select_lang_active(object target_lang){
            if (target_lang == null)
                return;
            ToolStripMenuItem clicked_lang = (ToolStripMenuItem)target_lang;
            if (selected_lang == clicked_lang)
                return;
            Select_lang_deactive();
            selected_lang = clicked_lang;
            selected_lang.Checked = true;
        }
        private void Select_lang_deactive(){
            foreach (ToolStripMenuItem disabled_lang in languageToolStripMenuItem.DropDownItems){
                disabled_lang.Checked = false;
            }
        }
        private void LanguageToolStripMenuItem_Click(object sender, EventArgs e){
            if (sender is ToolStripMenuItem menuItem && menuItem.Tag is string langCode){
                if (lang != langCode && AllLanguageFiles.ContainsKey(langCode)){
                    Lang_preload(AllLanguageFiles[langCode], langCode);
                    Select_lang_active(sender);
                }
            }
        }
        private void Lang_preload(string lang_type, string lang_code){
            Lang_engine(lang_type, lang_code);
            try{
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "LanguageStatus", lang_code);
            }catch (Exception){ }
            // REFRESH CONTEXT MENU LABELS IN THE NEW UI LANGUAGE
            try{
                if (context_menu_status == 1)
                    TSContextMenuModule.Register(BuildCtxLabels());
            }catch (Exception){ }
            // LANG CHANGE NOTIFICATION
            // TSGetLangs software_lang = new TSGetLangs(lang_path);
            // DialogResult lang_change_message = TS_MessageBoxEngine.TS_MessageBox(this, 5, string.Format(software_lang.TSReadLangs("LangChange", "lang_change_notification"), "\n\n", "\n\n"));
            // if (lang_change_message == DialogResult.Yes){ Application.Restart(); }
        }
        private void Lang_engine(string lang_type, string lang_code){
            try{
                lang_path = lang_type;
                lang = lang_code;
                // GLOBAL ENGINE
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                var headers = new Dictionary<int, string>{
                    { 1, "header_file_hash" },
                    { 2, "header_text_hash" },
                    { 3, "header_hash_compare" }
                };
                if (headers.TryGetValue(menu_rp, out var headerKey)){
                    HeaderText.Text = software_lang.TSReadLangs("Header", headerKey);
                }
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
                UpdateHashCompareText(FirstHashValueTextBox.Text.Trim().ToLower() == SecondHashValueTextBox.Text.Trim().ToLower());
                // OTHER PAGE DYNAMIC UI
                Software_other_page_preloader();
            }catch (Exception){ }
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
        private void SystemThemeToolStripMenuItem_Click(object sender, EventArgs e){
            themeSystem = 2; Theme_engine(TSThemeModeHelper.GetSystemTheme(2)); SaveTheme(2); Select_theme_active(sender);
        }
        private void LightThemeToolStripMenuItem_Click(object sender, EventArgs e){
            themeSystem = 0; Theme_engine(1); SaveTheme(1); Select_theme_active(sender);
        }
        private void DarkThemeToolStripMenuItem_Click(object sender, EventArgs e){
            themeSystem = 0; Theme_engine(0); SaveTheme(0); Select_theme_active(sender);
        }
        private void SystemEvents_UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e){
            TSUseSystemTheme();
        }
        private void TSUseSystemTheme(){
            if (themeSystem != 2) return;
            if (IsDisposed || Disposing) return;
            if (InvokeRequired){
                try { BeginInvoke(new Action(() => TSUseSystemTheme())); } catch { }
                return;
            }
            Theme_engine(TSThemeModeHelper.GetSystemTheme(2));
        }
        private void SaveTheme(int ts){
            // SAVE CURRENT THEME
            try{
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "ThemeStatus", Convert.ToString(ts));
            }catch (Exception){ }
        }
        // THEME ENGINE
        // ======================================================================================================
        private void Theme_engine(int ts){
            try{
                try { TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi); } catch { }
                theme = ts;
                //
                TSThemeModeHelper.SetThemeMode(ts == 0);
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                if (theme == 1){
                    // SETTINGS
                    TSImageRenderer(settingsToolStripMenuItem, Properties.Resources.tm_settings_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(themeToolStripMenuItem, Properties.Resources.tm_theme_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(languageToolStripMenuItem, Properties.Resources.tm_language_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(startupToolStripMenuItem, Properties.Resources.tm_startup_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(contextMenuToolStripMenuItem, Properties.Resources.tm_context_menu_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(checkForUpdatesToolStripMenuItem, Properties.Resources.tm_update_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(donateToolStripMenuItem, Properties.Resources.tm_donate_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(aboutToolStripMenuItem, Properties.Resources.tm_about_light, 0, ContentAlignment.MiddleCenter);
                    // THEME LOGOS
                    TSImageRenderer(FileHashBtn, Properties.Resources.lm_file_hash_light, 15, ContentAlignment.MiddleLeft);
                    TSImageRenderer(TextHashBtn, Properties.Resources.lm_text_hash_light, 15, ContentAlignment.MiddleLeft);
                    TSImageRenderer(HashCompareBtn, Properties.Resources.lm_hash_compare_light, 15, ContentAlignment.MiddleLeft);
                    // UI
                    TSImageRenderer(FileHashExportHashsBtn, Properties.Resources.ct_export_light, 12, ContentAlignment.MiddleRight);
                    TSImageRenderer(FileHashSelectFileBtn, Properties.Resources.ct_file_select_light, 12, ContentAlignment.MiddleRight);
                    TSImageRenderer(FileHashCompareBtn, Properties.Resources.ct_compare_light, 12, ContentAlignment.MiddleRight);
                    TSImageRenderer(FileHashStartBtn, Properties.Resources.ct_start_light, 21, ContentAlignment.MiddleRight);
                    TSImageRenderer(FileHashStopBtn, Properties.Resources.ct_stop_light, 21, ContentAlignment.MiddleRight);
                    //
                    TSImageRenderer(TextHashResultCopyBtn, Properties.Resources.ct_copy_light, 22, ContentAlignment.MiddleRight);
                }else if (theme == 0){
                    // SETTINGS
                    TSImageRenderer(settingsToolStripMenuItem, Properties.Resources.tm_settings_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(themeToolStripMenuItem, Properties.Resources.tm_theme_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(languageToolStripMenuItem, Properties.Resources.tm_language_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(startupToolStripMenuItem, Properties.Resources.tm_startup_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(contextMenuToolStripMenuItem, Properties.Resources.tm_context_menu_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(checkForUpdatesToolStripMenuItem, Properties.Resources.tm_update_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(donateToolStripMenuItem, Properties.Resources.tm_donate_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(aboutToolStripMenuItem, Properties.Resources.tm_about_dark, 0, ContentAlignment.MiddleCenter);
                    // THEME LOGOS
                    TSImageRenderer(FileHashBtn, Properties.Resources.lm_file_hash_dark, 15, ContentAlignment.MiddleLeft);
                    TSImageRenderer(TextHashBtn, Properties.Resources.lm_text_hash_dark, 15, ContentAlignment.MiddleLeft);
                    TSImageRenderer(HashCompareBtn, Properties.Resources.lm_hash_compare_dark, 15, ContentAlignment.MiddleLeft);
                    // UI
                    TSImageRenderer(FileHashExportHashsBtn, Properties.Resources.ct_export_dark, 12, ContentAlignment.MiddleRight);
                    TSImageRenderer(FileHashSelectFileBtn, Properties.Resources.ct_file_select_dark, 12, ContentAlignment.MiddleRight);
                    TSImageRenderer(FileHashCompareBtn, Properties.Resources.ct_compare_dark, 12, ContentAlignment.MiddleRight);
                    TSImageRenderer(FileHashStartBtn, Properties.Resources.ct_start_dark, 21, ContentAlignment.MiddleRight);
                    TSImageRenderer(FileHashStopBtn, Properties.Resources.ct_stop_dark, 21, ContentAlignment.MiddleRight);
                    //
                    TSImageRenderer(TextHashResultCopyBtn, Properties.Resources.ct_copy_dark, 22, ContentAlignment.MiddleRight);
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
                if (buttonMapping.TryGetValue(menu_btns, out var button)){
                    button.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                }
            }catch (Exception){ }
        }
        private void SetMenuStripColors(MenuStrip menuStrip, Color bgColor, Color fgColor){
            if (menuStrip == null) return;
            foreach (ToolStripItem item in menuStrip.Items){
                if (item is ToolStripMenuItem menuItem){
                    SetMenuItemColors(menuItem, bgColor, fgColor);
                }
            }
        }
        private void SetMenuItemColors(ToolStripMenuItem menuItem, Color bgColor, Color fgColor){
            if (menuItem == null) return;
            menuItem.BackColor = bgColor;
            menuItem.ForeColor = fgColor;
            foreach (ToolStripItem item in menuItem.DropDownItems){
                if (item is ToolStripMenuItem subMenuItem){
                    SetMenuItemColors(subMenuItem, bgColor, fgColor);
                }
            }
        }
        private void SetContextMenuColors(ContextMenuStrip contextMenu, Color bgColor, Color fgColor){
            if (contextMenu == null) return;
            foreach (ToolStripItem item in contextMenu.Items){
                if (item is ToolStripMenuItem menuItem){
                    SetMenuItemColors(menuItem, bgColor, fgColor);
                }
            }
        }
        private void Header_image_reloader(int hi_value){
            try{
                var images = new Dictionary<(int theme, int value), Image>{
                    { (1, 1), Properties.Resources.lm_file_hash_light },
                    { (1, 2), Properties.Resources.lm_text_hash_light },
                    { (1, 3), Properties.Resources.lm_hash_compare_light },
                    { (0, 1), Properties.Resources.lm_file_hash_dark },
                    { (0, 2), Properties.Resources.lm_text_hash_dark },
                    { (0, 3), Properties.Resources.lm_hash_compare_dark }
                };
                if (images.TryGetValue((theme, hi_value), out var image)){
                    TSImageRenderer(HeaderImage, image, 0, ContentAlignment.MiddleCenter);
                }
            }catch (Exception){ }
        }
        // MODULES PAGE DYNAMIC UI
        // ======================================================================================================
        private void Software_other_page_preloader(){
            // SOFTWARE ABOUT
            try{
                VimeraAbout software_about = new VimeraAbout();
                string software_about_name = "vimera_about";
                software_about.Name = software_about_name;
                if (Application.OpenForms[software_about_name] != null){
                    software_about = (VimeraAbout)Application.OpenForms[software_about_name];
                    software_about.About_Preloader();
                }
            }catch (Exception){ }
        }
        // STARTUP SETINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_startup_mode = null;
        private void Select_startup_mode_active(object target_startup_mode){
            if (target_startup_mode == null)
                return;
            ToolStripMenuItem clicked_startup_mode = (ToolStripMenuItem)target_startup_mode;
            if (selected_startup_mode == clicked_startup_mode)
                return;
            Select_startup_mode_deactive();
            selected_startup_mode = clicked_startup_mode;
            selected_startup_mode.Checked = true;
        }
        private void Select_startup_mode_deactive(){
            foreach (ToolStripMenuItem disabled_startup in startupToolStripMenuItem.DropDownItems){
                disabled_startup.Checked = false;
            }
        }
        private void WindowedToolStripMenuItem_Click(object sender, EventArgs e){
            if (startup_status != 0){ startup_status = 0; Startup_mode_settings("0"); Select_startup_mode_active(sender); }
        }
        private void FullScreenToolStripMenuItem_Click(object sender, EventArgs e){
            if (startup_status != 1){ startup_status = 1; Startup_mode_settings("1"); Select_startup_mode_active(sender); }
        }
        private void Startup_mode_settings(string get_startup_value){
            try{
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "StartupStatus", get_startup_value);
            }catch (Exception){ }
        }
        // CONTEXT MENU SETTINGS (classic right-click, HKCU only)
        // ======================================================================================================
        private ToolStripMenuItem selected_context_menu_mode = null;
        private void Select_context_menu_mode_active(object target_context_menu_mode){
            if (target_context_menu_mode == null)
                return;
            ToolStripMenuItem clicked_context_menu_mode = (ToolStripMenuItem)target_context_menu_mode;
            if (selected_context_menu_mode == clicked_context_menu_mode)
                return;
            Select_context_menu_mode_deactive();
            selected_context_menu_mode = clicked_context_menu_mode;
            selected_context_menu_mode.Checked = true;
        }
        private void Select_context_menu_mode_deactive(){
            foreach (ToolStripMenuItem disabled_context_menu in contextMenuToolStripMenuItem.DropDownItems){
                disabled_context_menu.Checked = false;
            }
        }
        private void ContextMenuOnToolStripMenuItem_Click(object sender, EventArgs e){
            if (context_menu_status == 1)
                return;
            try{
                if (!TSContextMenuModule.Register(BuildCtxLabels())){
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, "Context menu could not be registered." + Environment.NewLine + "Registry write failed.");
                    return;
                }
            }catch (Exception ex){
                try{ TS_MessageBoxEngine.TS_MessageBox(this, 3, ex.Message); }catch{ }
                return;
            }
            context_menu_status = 1;
            Context_menu_mode_settings("1");
            Select_context_menu_mode_active(sender);
        }
        private void ContextMenuOffToolStripMenuItem_Click(object sender, EventArgs e){
            if (context_menu_status == 0)
                return;
            try{
                TSContextMenuModule.Unregister();
            }catch (Exception){ }
            context_menu_status = 0;
            Context_menu_mode_settings("0");
            Select_context_menu_mode_active(sender);
        }
        private void Context_menu_mode_settings(string get_context_menu_value){
            try{
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "ContextMenuStatus", get_context_menu_value);
            }catch (Exception){ }
        }
        // CONTEXT MENU LABELS FROM THE ACTIVE UI LANGUAGE
        // ======================================================================================================
        private TSContextMenuModule.CtxLabels BuildCtxLabels(){
            try{
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                return TSContextMenuModule.BuildLabels(software_lang, Application.ProductName);
            }catch (Exception){ }
            return TSContextMenuModule.DefaultLabels(Application.ProductName);
        }
        // CONTEXT MENU INTEGRATION ENGINE
        // ======================================================================================================
        private void InitContextMenuIntegration(){
            try{
                int cms = context_menu_status;
                try{
                    Task.Run(() => {
                        try{ TSContextMenuModule.RepairIfNeeded(cms == 1, BuildCtxLabels()); }catch{ }
                    });
                }catch{ }
                StartCtxPipeServer();
                try{
                    string[] startFiles = null;
                    int startHash = -1;
                    try{ startFiles = Program.StartupFiles; startHash = Program.StartupHashMode; }catch{ }
                    if (startFiles != null && startFiles.Length > 0)
                        EnqueueCtxFiles(startHash, startFiles);
                }catch{ }
            }catch{ }
        }
        private void StartCtxPipeServer(){
            try{
                if (ctx_pipe_running)
                    return;
                ctx_pipe_running = true;
                Task.Run(() => {
                    while (ctx_pipe_running){
                        try{
                            using (var server = new System.IO.Pipes.NamedPipeServerStream(TSContextMenuModule.PipeName, System.IO.Pipes.PipeDirection.In, 1, System.IO.Pipes.PipeTransmissionMode.Byte, System.IO.Pipes.PipeOptions.Asynchronous)){
                                server.WaitForConnection();
                                try{
                                    using (var reader = new System.IO.BinaryReader(server, System.Text.Encoding.UTF8)){
                                        int pipeHash = reader.ReadInt32();
                                        int pipeCount = reader.ReadInt32();
                                        if (pipeCount < 0 || pipeCount > 20000)
                                            continue;
                                        List<string> pipeFiles = new List<string>();
                                        for (int i = 0; i < pipeCount; i++){
                                            try{ pipeFiles.Add(reader.ReadString()); }
                                            catch{ break; }
                                        }
                                        int copyHash = pipeHash;
                                        List<string> copyFiles = new List<string>(pipeFiles);
                                        try{
                                            if (!IsDisposed && !Disposing){
                                                BeginInvoke(new Action(() => {
                                                    try{
                                                        if (copyFiles == null || copyFiles.Count == 0){
                                                            if (WindowState == FormWindowState.Minimized)
                                                                WindowState = FormWindowState.Normal;
                                                            BringToFront();
                                                            Activate();
                                                        }else{
                                                            EnqueueCtxFiles(copyHash, copyFiles);
                                                        }
                                                    }catch{ }
                                                }));
                                            }
                                        }catch{ }
                                    }
                                }catch{ }
                            }
                        }catch{
                            try{ Thread.Sleep(150); }catch{ }
                        }
                        try{
                            if (IsDisposed || Disposing){
                                ctx_pipe_running = false;
                                break;
                            }
                        }catch{ break; }
                    }
                });
            }catch{ }
        }
        private void EnqueueCtxFiles(int hashMode, IEnumerable<string> files){
            try{
                if (files == null)
                    return;
                lock (ctx_buffer_lock){
                    if (hashMode >= 0)
                        ctx_hash_buffer = hashMode;
                    foreach (string file in files){
                        if (!string.IsNullOrWhiteSpace(file))
                            ctx_file_buffer.Add(file);
                    }
                    if (ctx_file_buffer.Count == 0)
                        return;
                    try{
                        if (ctx_aggregator == null){
                            ctx_aggregator = new System.Windows.Forms.Timer{
                                Interval = 150
                            };
                            ctx_aggregator.Tick += (s, e) => {
                                try{ ctx_aggregator.Stop(); }catch{ }
                                FlushCtxBuffer();
                            };
                        }
                        ctx_aggregator.Stop();
                        ctx_aggregator.Start();
                    }catch{ }
                }
            }catch{ }
        }
        private void FlushCtxBuffer(){
            List<string> snapshot = null;
            int snapshotHash = -1;
            lock (ctx_buffer_lock){
                if (ctx_file_buffer.Count == 0)
                    return;
                snapshot = new List<string>(ctx_file_buffer);
                ctx_file_buffer.Clear();
                snapshotHash = ctx_hash_buffer;
            }
            LoadCtxFilesIntoTable(snapshotHash, snapshot);
        }
        private void LoadCtxFilesIntoTable(int hashMode, List<string> files){
            if (IsDisposed || Disposing)
                return;
            if (InvokeRequired){
                try{ BeginInvoke(new Action(() => LoadCtxFilesIntoTable(hashMode, files))); }catch{ }
                return;
            }
            try{
                if (files == null || files.Count == 0)
                    return;
                // expand directories, dedupe, keep natural order
                List<string> expanded = new List<string>();
                HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (string raw in files){
                    if (string.IsNullOrWhiteSpace(raw))
                        continue;
                    string target = raw.Trim().Trim('"');
                    if (target.Length == 0)
                        continue;
                    try{
                        if (Directory.Exists(target)){
                            string[] inner = Directory.GetFiles(target, "*.*", SearchOption.AllDirectories)
                                .Where(file => !Is_hidden_system_file(file))
                                .OrderBy(file => TSNaturalSortKey(file)).ToArray();
                            foreach (string innerFile in inner){
                                if (!seen.Contains(innerFile) && File.Exists(innerFile)){
                                    seen.Add(innerFile);
                                    expanded.Add(innerFile);
                                }
                            }
                        }else if (File.Exists(target)){
                            if (!seen.Contains(target)){
                                seen.Add(target);
                                expanded.Add(target);
                            }
                        }
                    }catch{ }
                }
                if (expanded.Count == 0)
                    return;
                // switch to FileHash tab
                try{
                    if (MainContent.SelectedTab != FileHash){
                        MainContent.SelectedTab = FileHash;
                        menu_btns = 1;
                        menu_rp = 1;
                        try{
                            TSGetLangs software_lang = new TSGetLangs(lang_path);
                            HeaderText.Text = software_lang.TSReadLangs("Header", "header_file_hash");
                        }catch{ }
                        Header_image_reloader(1);
                    }
                }catch{ }
                // select algorithm from context menu
                try{
                    if (hashMode >= 0 && hashMode < FileHashAlgorithmSelect.Items.Count){
                        if (FileHashAlgorithmSelect.SelectedIndex != hashMode)
                            FileHashAlgorithmSelect.SelectedIndex = hashMode;
                        else
                            file_hash_algorithm_mode = hashMode;
                    }
                }catch{ }
                bool isBusy = false;
                try{ isBusy = FileHash_BG_Worker.IsBusy; }catch{ }
                if (!isBusy){
                    try{ File_select_clear_function(); }catch{ }
                }
                foreach (string file in expanded){
                    try{ File_select_process_function(file); }catch{ }
                }
                try{ FileHashRowsTotalSize(); FileHashDGV.ClearSelection(); }catch{ }
                if (isBusy){
                    // arrived mid-run: rows are appended, completion handler chains a follow-up pass
                    try{ ctx_followup_needed = true; }catch{ }
                }
                else{
                    try{
                        if (FileHashDGV.Rows.Count > 0 && !FileHash_BG_Worker.IsBusy){
                            FileHashStartBtn.Enabled = true;
                            FileHashStartBtn.PerformClick();
                        }
                    }catch{ }
                }
                try{
                    if (WindowState == FormWindowState.Minimized)
                        WindowState = FormWindowState.Normal;
                    BringToFront();
                    Activate();
                }catch{ }
            }catch{ }
        }
        // UPDATE CHECK ENGINE
        // ======================================================================================================
        private void CheckForUpdatesToolStripMenuItem_Click(object sender, EventArgs e){
            try{
                _ = Software_update_check(1);
            }catch (Exception){ }
        }
        public async Task Software_update_check(int _check_update_ui){
            try{
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                SetUpdateMenuEnabled(false);
                if (!await IsNetworkAvailable()){
                    if (_check_update_ui == 1){
                        TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("SoftwareUpdate", "su_not_connection"), "\n\n"), string.Format(software_lang.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName));
                    }
                    return;
                }
                using (HttpClientHandler handler = new HttpClientHandler()){
                    handler.UseProxy = false;
                    using (HttpClient httpClient = new HttpClient(handler)){
                        httpClient.Timeout = TimeSpan.FromSeconds(15);
                        httpClient.DefaultRequestHeaders.CacheControl = new CacheControlHeaderValue { NoCache = true, NoStore = true, MustRevalidate = true };
                        httpClient.DefaultRequestHeaders.Pragma.ParseAdd("no-cache");
                        string versionUrl = TS_LinkSystem.github_link_lv;
                        versionUrl += (versionUrl.Contains("?") ? "&" : "?") + "_ts=" + DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                        string response = await httpClient.GetStringAsync(versionUrl);
                        string firstLine = response.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)[0];
                        string client_version_raw = TS_VersionParser.ParseUINormalize(Application.ProductVersion);
                        string last_version_raw = TS_VersionParser.ParseUINormalize(firstLine.Split(new[] { '=' }, 2)[1].Trim());
                        Version client_ver = Version.Parse(client_version_raw);
                        Version last_ver = Version.Parse(last_version_raw);
                        if (client_ver < last_ver){
                            DialogResult info_update = TS_MessageBoxEngine.TS_MessageBox(this, 5, string.Format(software_lang.TSReadLangs("SoftwareUpdate", "su_available"), Application.ProductName, "\n\n", client_version_raw, "\n", last_version_raw, "\n\n"), string.Format(software_lang.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName));
                            if (info_update == DialogResult.Yes){
                                try{
                                    string updaterPath = Path.Combine(Application.StartupPath, Program.updater_exe_name);
                                    if (File.Exists(updaterPath)){
                                        string procName = Path.GetFileNameWithoutExtension(updaterPath);
                                        bool isRunning = Process.GetProcessesByName(procName).Length > 0;
                                        if (!isRunning){
                                            Process.Start(new ProcessStartInfo(updaterPath) { UseShellExecute = true, Arguments = $"-app={Application.ProductName}" });
                                        }else{
                                            TS_MessageBoxEngine.TS_MessageBox(this, 1, software_lang.TSReadLangs("SoftwareUpdate", "su_ts_updater_c_running"), string.Format(software_lang.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName));
                                        }
                                        Application.Exit();
                                        return;
                                    }else{
                                        TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("SoftwareUpdate", "su_ts_updater_not_available"), Program.updater_exe_name), string.Format(software_lang.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName));
                                        Process.Start(new ProcessStartInfo(TS_LinkSystem.github_link_lr) { UseShellExecute = true });
                                        Application.Exit();
                                        return;
                                    }
                                }catch (Exception ex){
                                    Debug.WriteLine(ex, $"{Program.updater_exe_name} launch block.");
                                }
                            }
                        }else if (_check_update_ui == 1){
                            string update_msg = client_ver == last_ver ? string.Format(software_lang.TSReadLangs("SoftwareUpdate", "su_not_available"), Application.ProductName, "\n", client_version_raw) : string.Format(software_lang.TSReadLangs("SoftwareUpdate", "su_newer"), "\n\n", $"v{client_version_raw}");
                            TS_MessageBoxEngine.TS_MessageBox(this, 1, update_msg, string.Format(software_lang.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName));
                        }
                    }
                }
            }catch (Exception ex){
                Debug.WriteLine(ex, "Software_update_check()");
                if (_check_update_ui == 1 && !IsDisposed && !Disposing){
                    TSGetLangs software_lang = new TSGetLangs(lang_path);
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("SoftwareUpdate", "su_error"), "\n\n", ex.Message), string.Format(software_lang.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName));
                }
            }finally{
                SetUpdateMenuEnabled(true);
            }
        }
        private void SetUpdateMenuEnabled(bool enabled){
            try{
                if (IsDisposed || Disposing) return;
                if (InvokeRequired){
                    BeginInvoke(new Action(() => checkForUpdatesToolStripMenuItem.Enabled = enabled));
                }else{
                    checkForUpdatesToolStripMenuItem.Enabled = enabled;
                }
            }catch { }
        }
        // DONATE LINK
        // ======================================================================================================
        private void DonateToolStripMenuItem_Click(object sender, EventArgs e){
            try{
                Process.Start(new ProcessStartInfo(TS_LinkSystem.ts_donate){ UseShellExecute = true });
            }catch (Exception){ }
        }
        // TS TOOL LAUNCHER MODULE
        // ======================================================================================================
        private void TSToolLauncher<T>(string formName, string langKey) where T : Form, new(){
            try{
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                T tool = new T { Name = formName };
                if (Application.OpenForms[formName] == null){
                    tool.Show();
                }else{
                    if (Application.OpenForms[formName].WindowState == FormWindowState.Minimized){
                        Application.OpenForms[formName].WindowState = FormWindowState.Normal;
                    }
                    string public_message = string.Format(software_lang.TSReadLangs("HeaderHelp", "header_help_info_notification"), software_lang.TSReadLangs("HeaderMenu", langKey));
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, public_message);
                    Application.OpenForms[formName].Activate();
                }
            }catch (Exception){ }
        }
        // ABOUT
        // ======================================================================================================
        private void AboutToolStripMenuItem_Click(object sender, EventArgs e){
            TSToolLauncher<VimeraAbout>("vimera_about", "header_menu_about");
        }
        // EXIT
        // ======================================================================================================
        private void Vimera_FormClosing(object sender, FormClosingEventArgs e){
            try { ctx_pipe_running = false; } catch { }
            try { if (ctx_aggregator != null){ ctx_aggregator.Stop(); ctx_aggregator.Dispose(); } } catch { }
            try { SystemEvents.UserPreferenceChanged -= SystemEvents_UserPreferenceChanged; } catch { }
            Application.Exit();
        }
    }
}