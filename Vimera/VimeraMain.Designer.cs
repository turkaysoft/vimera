using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Vimera.Properties;
namespace Vimera
{
    partial class VimeraMain
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            this.LeftPanel = new Panel();
            this.HashCompareBtn = new Button();
            this.TextHashBtn = new Button();
            this.FileHashBtn = new Button();
            this.FileHashTimer = new TSCustomLabel();
            this.HeaderInPanel = new Panel();
            this.HeaderImage = new PictureBox();
            this.HeaderText = new Label();
            this.HeaderMenu = new MenuStrip();
            this.settingsToolStripMenuItem = new ToolStripMenuItem();
            this.themeToolStripMenuItem = new ToolStripMenuItem();
            this.lightThemeToolStripMenuItem = new ToolStripMenuItem();
            this.darkThemeToolStripMenuItem = new ToolStripMenuItem();
            this.systemThemeToolStripMenuItem = new ToolStripMenuItem();
            this.languageToolStripMenuItem = new ToolStripMenuItem();
            this.arabicToolStripMenuItem = new ToolStripMenuItem();
            this.chineseToolStripMenuItem = new ToolStripMenuItem();
            this.englishToolStripMenuItem = new ToolStripMenuItem();
            this.dutchToolStripMenuItem = new ToolStripMenuItem();
            this.frenchToolStripMenuItem = new ToolStripMenuItem();
            this.germanToolStripMenuItem = new ToolStripMenuItem();
            this.hindiToolStripMenuItem = new ToolStripMenuItem();
            this.italianToolStripMenuItem = new ToolStripMenuItem();
            this.japaneseToolStripMenuItem = new ToolStripMenuItem();
            this.koreanToolStripMenuItem = new ToolStripMenuItem();
            this.polishToolStripMenuItem = new ToolStripMenuItem();
            this.portugueseToolStripMenuItem = new ToolStripMenuItem();
            this.russianToolStripMenuItem = new ToolStripMenuItem();
            this.spanishToolStripMenuItem = new ToolStripMenuItem();
            this.turkishToolStripMenuItem = new ToolStripMenuItem();
            this.startupToolStripMenuItem = new ToolStripMenuItem();
            this.windowedToolStripMenuItem = new ToolStripMenuItem();
            this.fullScreenToolStripMenuItem = new ToolStripMenuItem();
            this.contextMenuToolStripMenuItem = new ToolStripMenuItem();
            this.contextMenuOnToolStripMenuItem = new ToolStripMenuItem();
            this.contextMenuOffToolStripMenuItem = new ToolStripMenuItem();
            this.checkForUpdatesToolStripMenuItem = new ToolStripMenuItem();
            this.donateToolStripMenuItem = new ToolStripMenuItem();
            this.aboutToolStripMenuItem = new ToolStripMenuItem();
            this.MainContent = new TSCustomTabControl();
            this.FileHash = new TabPage();
            this.FileHashPanel = new Panel();
            this.FileHashDGV = new DataGridView();
            this.FileHashSizer = new TSCustomLabel();
            this.FileHashStopBtn = new TSCustomButton();
            this.FileHashLoadBG_Panel = new Panel();
            this.FileHashLoadFE_Panel = new Panel();
            this.FileHashExportHashsBtn = new TSCustomButton();
            this.FileHashCompareBtn = new TSCustomButton();
            this.FileHashCompareTextBox = new TextBox();
            this.FileHashUpperHashMode = new TSCustomCheckBox();
            this.FileHashSelectFileBtn = new TSCustomButton();
            this.FileHashAlgorithmSelect = new TSCustomComboBox();
            this.FileHashStartBtn = new TSCustomButton();
            this.TextHash = new TabPage();
            this.TextHashPanel = new Panel();
            this.TextHashResultCopyBtn = new TSCustomButton();
            this.TextHashL3 = new Label();
            this.TextHashResultTextBox = new TextBox();
            this.TextHashSaltingTextBox = new TextBox();
            this.TextHashL2 = new Label();
            this.TextHashAlgorithmSelect = new TSCustomComboBox();
            this.TextHashSaltingLocateMode = new TSCustomComboBox();
            this.TextHashSaltingMode = new TSCustomCheckBox();
            this.TextHashL1 = new Label();
            this.TextHashOriginalTextBox = new TextBox();
            this.HashCompare = new TabPage();
            this.HashComparePanel = new Panel();
            this.HashCompareResult = new TSCustomButton();
            this.SecondHashValueLabel = new Label();
            this.SecondHashValueTextBox = new TextBox();
            this.FirstHashValueLabel = new Label();
            this.FirstHashValueTextBox = new TextBox();
            this.FileHash_BG_Worker = new BackgroundWorker();
            this.HeaderPanel = new TableLayoutPanel();
            this.MenuGapPanel = new Panel();
            this.LeftPanel.SuspendLayout();
            this.HeaderInPanel.SuspendLayout();
            ((ISupportInitialize)(this.HeaderImage)).BeginInit();
            this.HeaderMenu.SuspendLayout();
            this.MainContent.SuspendLayout();
            this.FileHash.SuspendLayout();
            this.FileHashPanel.SuspendLayout();
            ((ISupportInitialize)(this.FileHashDGV)).BeginInit();
            this.FileHashLoadBG_Panel.SuspendLayout();
            this.TextHash.SuspendLayout();
            this.TextHashPanel.SuspendLayout();
            this.HashCompare.SuspendLayout();
            this.HashComparePanel.SuspendLayout();
            this.HeaderPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // LeftPanel
            // 
            this.LeftPanel.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.LeftPanel.Controls.Add(this.HashCompareBtn);
            this.LeftPanel.Controls.Add(this.TextHashBtn);
            this.LeftPanel.Controls.Add(this.FileHashBtn);
            this.LeftPanel.Dock = DockStyle.Left;
            this.LeftPanel.Location = new Point(0, 0);
            this.LeftPanel.Name = "LeftPanel";
            this.LeftPanel.Size = new Size(225, 601);
            this.LeftPanel.TabIndex = 0;
            // 
            // HashCompareBtn
            // 
            this.HashCompareBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.HashCompareBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.HashCompareBtn.Cursor = Cursors.Hand;
            this.HashCompareBtn.Dock = DockStyle.Top;
            this.HashCompareBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.HashCompareBtn.FlatAppearance.BorderSize = 0;
            this.HashCompareBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.HashCompareBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.HashCompareBtn.FlatStyle = FlatStyle.Flat;
            this.HashCompareBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.HashCompareBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.HashCompareBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.HashCompareBtn.Location = new Point(0, 84);
            this.HashCompareBtn.Name = "HashCompareBtn";
            this.HashCompareBtn.Padding = new Padding(7, 0, 0, 0);
            this.HashCompareBtn.Size = new Size(225, 42);
            this.HashCompareBtn.TabIndex = 2;
            this.HashCompareBtn.Text = " Karma Karşılaştırma";
            this.HashCompareBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.HashCompareBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.HashCompareBtn.UseVisualStyleBackColor = false;
            this.HashCompareBtn.Click += new EventHandler(this.HashCompareBtn_Click);
            // 
            // TextHashBtn
            // 
            this.TextHashBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.TextHashBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.TextHashBtn.Cursor = Cursors.Hand;
            this.TextHashBtn.Dock = DockStyle.Top;
            this.TextHashBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.TextHashBtn.FlatAppearance.BorderSize = 0;
            this.TextHashBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.TextHashBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.TextHashBtn.FlatStyle = FlatStyle.Flat;
            this.TextHashBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.TextHashBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.TextHashBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.TextHashBtn.Location = new Point(0, 42);
            this.TextHashBtn.Name = "TextHashBtn";
            this.TextHashBtn.Padding = new Padding(7, 0, 0, 0);
            this.TextHashBtn.Size = new Size(225, 42);
            this.TextHashBtn.TabIndex = 1;
            this.TextHashBtn.Text = " Metin Ham Değeri";
            this.TextHashBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.TextHashBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.TextHashBtn.UseVisualStyleBackColor = false;
            this.TextHashBtn.Click += new EventHandler(this.TextHashBtn_Click);
            // 
            // FileHashBtn
            // 
            this.FileHashBtn.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.FileHashBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.FileHashBtn.Cursor = Cursors.Hand;
            this.FileHashBtn.Dock = DockStyle.Top;
            this.FileHashBtn.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.FileHashBtn.FlatAppearance.BorderSize = 0;
            this.FileHashBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.FileHashBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.FileHashBtn.FlatStyle = FlatStyle.Flat;
            this.FileHashBtn.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.FileHashBtn.ForeColor = Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.FileHashBtn.ImageAlign = ContentAlignment.MiddleLeft;
            this.FileHashBtn.Location = new Point(0, 0);
            this.FileHashBtn.Name = "FileHashBtn";
            this.FileHashBtn.Padding = new Padding(7, 0, 0, 0);
            this.FileHashBtn.Size = new Size(225, 42);
            this.FileHashBtn.TabIndex = 0;
            this.FileHashBtn.Text = " Dosya Ham Değeri";
            this.FileHashBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.FileHashBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.FileHashBtn.UseVisualStyleBackColor = false;
            this.FileHashBtn.Click += new EventHandler(this.FileHashBtn_Click);
            // 
            // FileHashTimer
            // 
            this.FileHashTimer.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Left)));
            this.FileHashTimer.BackColor = Color.WhiteSmoke;
            this.FileHashTimer.BorderRadius = 5;
            this.FileHashTimer.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.FileHashTimer.Location = new Point(91, 463);
            this.FileHashTimer.Margin = new Padding(3);
            this.FileHashTimer.Name = "FileHashTimer";
            this.FileHashTimer.Size = new Size(100, 27);
            this.FileHashTimer.TabIndex = 7;
            this.FileHashTimer.Text = "--:--:--";
            this.FileHashTimer.TextAlign = ContentAlignment.MiddleCenter;
            this.FileHashTimer.Visible = false;
            // 
            // HeaderInPanel
            // 
            this.HeaderInPanel.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.HeaderInPanel.Controls.Add(this.HeaderImage);
            this.HeaderInPanel.Controls.Add(this.HeaderText);
            this.HeaderInPanel.Controls.Add(this.HeaderMenu);
            this.HeaderInPanel.Dock = DockStyle.Fill;
            this.HeaderInPanel.Location = new Point(4, 0);
            this.HeaderInPanel.Margin = new Padding(0);
            this.HeaderInPanel.Name = "HeaderInPanel";
            this.HeaderInPanel.Padding = new Padding(5, 0, 5, 0);
            this.HeaderInPanel.Size = new Size(779, 42);
            this.HeaderInPanel.TabIndex = 0;
            // 
            // HeaderImage
            // 
            this.HeaderImage.BackColor = Color.Transparent;
            this.HeaderImage.BackgroundImageLayout = ImageLayout.Zoom;
            this.HeaderImage.Location = new Point(10, 9);
            this.HeaderImage.Name = "HeaderImage";
            this.HeaderImage.Size = new Size(25, 25);
            this.HeaderImage.SizeMode = PictureBoxSizeMode.CenterImage;
            this.HeaderImage.TabIndex = 8;
            this.HeaderImage.TabStop = false;
            // 
            // HeaderText
            // 
            this.HeaderText.AutoSize = true;
            this.HeaderText.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            this.HeaderText.Location = new Point(39, 11);
            this.HeaderText.Name = "HeaderText";
            this.HeaderText.Size = new Size(160, 21);
            this.HeaderText.TabIndex = 0;
            this.HeaderText.Text = "DOSYA HAM DEĞERİ";
            // 
            // HeaderMenu
            // 
            this.HeaderMenu.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.HeaderMenu.Dock = DockStyle.None;
            this.HeaderMenu.Items.AddRange(new ToolStripItem[] {
            this.settingsToolStripMenuItem,
            this.donateToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.HeaderMenu.Location = new Point(591, 9);
            this.HeaderMenu.Name = "HeaderMenu";
            this.HeaderMenu.Size = new Size(178, 24);
            this.HeaderMenu.TabIndex = 1;
            this.HeaderMenu.Text = "menuStrip1";
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.themeToolStripMenuItem,
            this.languageToolStripMenuItem,
            this.startupToolStripMenuItem,
            this.contextMenuToolStripMenuItem,
            this.checkForUpdatesToolStripMenuItem});
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new Size(61, 20);
            this.settingsToolStripMenuItem.Text = "Settings";
            // 
            // themeToolStripMenuItem
            // 
            this.themeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.lightThemeToolStripMenuItem,
            this.darkThemeToolStripMenuItem,
            this.systemThemeToolStripMenuItem});
            this.themeToolStripMenuItem.Name = "themeToolStripMenuItem";
            this.themeToolStripMenuItem.Size = new Size(173, 22);
            this.themeToolStripMenuItem.Text = "Theme";
            // 
            // lightThemeToolStripMenuItem
            // 
            this.lightThemeToolStripMenuItem.Name = "lightThemeToolStripMenuItem";
            this.lightThemeToolStripMenuItem.ShortcutKeys = Keys.F1;
            this.lightThemeToolStripMenuItem.Size = new Size(171, 22);
            this.lightThemeToolStripMenuItem.Text = "Light Theme";
            this.lightThemeToolStripMenuItem.Click += new EventHandler(this.LightThemeToolStripMenuItem_Click);
            // 
            // darkThemeToolStripMenuItem
            // 
            this.darkThemeToolStripMenuItem.Name = "darkThemeToolStripMenuItem";
            this.darkThemeToolStripMenuItem.ShortcutKeys = Keys.F2;
            this.darkThemeToolStripMenuItem.Size = new Size(171, 22);
            this.darkThemeToolStripMenuItem.Text = "Dark Theme";
            this.darkThemeToolStripMenuItem.Click += new EventHandler(this.DarkThemeToolStripMenuItem_Click);
            // 
            // systemThemeToolStripMenuItem
            // 
            this.systemThemeToolStripMenuItem.Name = "systemThemeToolStripMenuItem";
            this.systemThemeToolStripMenuItem.ShortcutKeys = Keys.F3;
            this.systemThemeToolStripMenuItem.Size = new Size(171, 22);
            this.systemThemeToolStripMenuItem.Text = "System Theme";
            this.systemThemeToolStripMenuItem.Click += new EventHandler(this.SystemThemeToolStripMenuItem_Click);
            // 
            // languageToolStripMenuItem
            // 
            this.languageToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.arabicToolStripMenuItem,
            this.chineseToolStripMenuItem,
            this.englishToolStripMenuItem,
            this.dutchToolStripMenuItem,
            this.frenchToolStripMenuItem,
            this.germanToolStripMenuItem,
            this.hindiToolStripMenuItem,
            this.italianToolStripMenuItem,
            this.japaneseToolStripMenuItem,
            this.koreanToolStripMenuItem,
            this.polishToolStripMenuItem,
            this.portugueseToolStripMenuItem,
            this.russianToolStripMenuItem,
            this.spanishToolStripMenuItem,
            this.turkishToolStripMenuItem});
            this.languageToolStripMenuItem.Name = "languageToolStripMenuItem";
            this.languageToolStripMenuItem.Size = new Size(173, 22);
            this.languageToolStripMenuItem.Text = "Language";
            // 
            // arabicToolStripMenuItem
            // 
            this.arabicToolStripMenuItem.Name = "arabicToolStripMenuItem";
            this.arabicToolStripMenuItem.Size = new Size(134, 22);
            this.arabicToolStripMenuItem.Text = "Arabic";
            // 
            // chineseToolStripMenuItem
            // 
            this.chineseToolStripMenuItem.Name = "chineseToolStripMenuItem";
            this.chineseToolStripMenuItem.Size = new Size(134, 22);
            this.chineseToolStripMenuItem.Text = "Chinese";
            // 
            // englishToolStripMenuItem
            // 
            this.englishToolStripMenuItem.Name = "englishToolStripMenuItem";
            this.englishToolStripMenuItem.Size = new Size(134, 22);
            this.englishToolStripMenuItem.Text = "English";
            // 
            // dutchToolStripMenuItem
            // 
            this.dutchToolStripMenuItem.Name = "dutchToolStripMenuItem";
            this.dutchToolStripMenuItem.Size = new Size(134, 22);
            this.dutchToolStripMenuItem.Text = "Dutch";
            // 
            // frenchToolStripMenuItem
            // 
            this.frenchToolStripMenuItem.Name = "frenchToolStripMenuItem";
            this.frenchToolStripMenuItem.Size = new Size(134, 22);
            this.frenchToolStripMenuItem.Text = "French";
            // 
            // germanToolStripMenuItem
            // 
            this.germanToolStripMenuItem.Name = "germanToolStripMenuItem";
            this.germanToolStripMenuItem.Size = new Size(134, 22);
            this.germanToolStripMenuItem.Text = "German";
            // 
            // hindiToolStripMenuItem
            // 
            this.hindiToolStripMenuItem.Name = "hindiToolStripMenuItem";
            this.hindiToolStripMenuItem.Size = new Size(134, 22);
            this.hindiToolStripMenuItem.Text = "Hindi";
            // 
            // italianToolStripMenuItem
            // 
            this.italianToolStripMenuItem.Name = "italianToolStripMenuItem";
            this.italianToolStripMenuItem.Size = new Size(134, 22);
            this.italianToolStripMenuItem.Text = "Italian";
            // 
            // japaneseToolStripMenuItem
            // 
            this.japaneseToolStripMenuItem.Name = "japaneseToolStripMenuItem";
            this.japaneseToolStripMenuItem.Size = new Size(134, 22);
            this.japaneseToolStripMenuItem.Text = "Japanese";
            // 
            // koreanToolStripMenuItem
            // 
            this.koreanToolStripMenuItem.Name = "koreanToolStripMenuItem";
            this.koreanToolStripMenuItem.Size = new Size(134, 22);
            this.koreanToolStripMenuItem.Text = "Korean";
            // 
            // polishToolStripMenuItem
            // 
            this.polishToolStripMenuItem.Name = "polishToolStripMenuItem";
            this.polishToolStripMenuItem.Size = new Size(134, 22);
            this.polishToolStripMenuItem.Text = "Polish";
            // 
            // portugueseToolStripMenuItem
            // 
            this.portugueseToolStripMenuItem.Name = "portugueseToolStripMenuItem";
            this.portugueseToolStripMenuItem.Size = new Size(134, 22);
            this.portugueseToolStripMenuItem.Text = "Portuguese";
            // 
            // russianToolStripMenuItem
            // 
            this.russianToolStripMenuItem.Name = "russianToolStripMenuItem";
            this.russianToolStripMenuItem.Size = new Size(134, 22);
            this.russianToolStripMenuItem.Text = "Russian";
            // 
            // spanishToolStripMenuItem
            // 
            this.spanishToolStripMenuItem.Name = "spanishToolStripMenuItem";
            this.spanishToolStripMenuItem.Size = new Size(134, 22);
            this.spanishToolStripMenuItem.Text = "Spanish";
            // 
            // turkishToolStripMenuItem
            // 
            this.turkishToolStripMenuItem.Name = "turkishToolStripMenuItem";
            this.turkishToolStripMenuItem.Size = new Size(134, 22);
            this.turkishToolStripMenuItem.Text = "Turkish";
            // 
            // startupToolStripMenuItem
            // 
            this.startupToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.windowedToolStripMenuItem,
            this.fullScreenToolStripMenuItem});
            this.startupToolStripMenuItem.Name = "startupToolStripMenuItem";
            this.startupToolStripMenuItem.Size = new Size(173, 22);
            this.startupToolStripMenuItem.Text = "Startup";
            // 
            // windowedToolStripMenuItem
            // 
            this.windowedToolStripMenuItem.Name = "windowedToolStripMenuItem";
            this.windowedToolStripMenuItem.ShortcutKeys = Keys.F4;
            this.windowedToolStripMenuItem.Size = new Size(150, 22);
            this.windowedToolStripMenuItem.Text = "Windowed";
            this.windowedToolStripMenuItem.Click += new EventHandler(this.WindowedToolStripMenuItem_Click);
            // 
            // fullScreenToolStripMenuItem
            // 
            this.fullScreenToolStripMenuItem.Name = "fullScreenToolStripMenuItem";
            this.fullScreenToolStripMenuItem.ShortcutKeys = Keys.F5;
            this.fullScreenToolStripMenuItem.Size = new Size(150, 22);
            this.fullScreenToolStripMenuItem.Text = "Full Screen";
            this.fullScreenToolStripMenuItem.Click += new EventHandler(this.FullScreenToolStripMenuItem_Click);
            // 
            // contextMenuToolStripMenuItem
            // 
            this.contextMenuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.contextMenuOnToolStripMenuItem,
            this.contextMenuOffToolStripMenuItem});
            this.contextMenuToolStripMenuItem.Name = "contextMenuToolStripMenuItem";
            this.contextMenuToolStripMenuItem.Size = new Size(173, 22);
            this.contextMenuToolStripMenuItem.Text = "Context Menu";
            // 
            // contextMenuOnToolStripMenuItem
            // 
            this.contextMenuOnToolStripMenuItem.Name = "contextMenuOnToolStripMenuItem";
            this.contextMenuOnToolStripMenuItem.ShortcutKeys = Keys.F6;
            this.contextMenuOnToolStripMenuItem.Size = new Size(188, 22);
            this.contextMenuOnToolStripMenuItem.Text = "Context Menu On";
            this.contextMenuOnToolStripMenuItem.Click += new EventHandler(this.ContextMenuOnToolStripMenuItem_Click);
            // 
            // contextMenuOffToolStripMenuItem
            // 
            this.contextMenuOffToolStripMenuItem.Name = "contextMenuOffToolStripMenuItem";
            this.contextMenuOffToolStripMenuItem.ShortcutKeys = Keys.F7;
            this.contextMenuOffToolStripMenuItem.Size = new Size(188, 22);
            this.contextMenuOffToolStripMenuItem.Text = "Context Menu Off";
            this.contextMenuOffToolStripMenuItem.Click += new EventHandler(this.ContextMenuOffToolStripMenuItem_Click);
            // 
            // checkForUpdatesToolStripMenuItem
            // 
            this.checkForUpdatesToolStripMenuItem.Name = "checkForUpdatesToolStripMenuItem";
            this.checkForUpdatesToolStripMenuItem.ShortcutKeys = Keys.F11;
            this.checkForUpdatesToolStripMenuItem.Size = new Size(173, 22);
            this.checkForUpdatesToolStripMenuItem.Text = "Check Update";
            this.checkForUpdatesToolStripMenuItem.Click += new EventHandler(this.CheckForUpdatesToolStripMenuItem_Click);
            // 
            // donateToolStripMenuItem
            // 
            this.donateToolStripMenuItem.Name = "donateToolStripMenuItem";
            this.donateToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Alt) 
            | Keys.D)));
            this.donateToolStripMenuItem.Size = new Size(57, 20);
            this.donateToolStripMenuItem.Text = "Donate";
            this.donateToolStripMenuItem.Click += new EventHandler(this.DonateToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.ShortcutKeys = Keys.F12;
            this.aboutToolStripMenuItem.Size = new Size(52, 20);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new EventHandler(this.AboutToolStripMenuItem_Click);
            // 
            // MainContent
            // 
            this.MainContent.Appearance = TabAppearance.FlatButtons;
            this.MainContent.Controls.Add(this.FileHash);
            this.MainContent.Controls.Add(this.TextHash);
            this.MainContent.Controls.Add(this.HashCompare);
            this.MainContent.Dock = DockStyle.Fill;
            this.MainContent.ItemSize = new Size(0, 1);
            this.MainContent.Location = new Point(225, 42);
            this.MainContent.Name = "MainContent";
            this.MainContent.SelectedIndex = 0;
            this.MainContent.Size = new Size(783, 559);
            this.MainContent.SizeMode = TabSizeMode.Fixed;
            this.MainContent.TabIndex = 0;
            this.MainContent.SelectedIndexChanged += new EventHandler(this.MainContent_SelectedIndexChanged);
            this.MainContent.Selecting += new TabControlCancelEventHandler(this.MainContent_Selecting);
            // 
            // FileHash
            // 
            this.FileHash.Controls.Add(this.FileHashPanel);
            this.FileHash.Location = new Point(4, 5);
            this.FileHash.Name = "FileHash";
            this.FileHash.Padding = new Padding(4);
            this.FileHash.Size = new Size(775, 550);
            this.FileHash.TabIndex = 0;
            this.FileHash.Text = "FileHash";
            this.FileHash.UseVisualStyleBackColor = true;
            // 
            // FileHashPanel
            // 
            this.FileHashPanel.AllowDrop = true;
            this.FileHashPanel.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.FileHashPanel.Controls.Add(this.FileHashDGV);
            this.FileHashPanel.Controls.Add(this.FileHashSizer);
            this.FileHashPanel.Controls.Add(this.FileHashStopBtn);
            this.FileHashPanel.Controls.Add(this.FileHashLoadBG_Panel);
            this.FileHashPanel.Controls.Add(this.FileHashTimer);
            this.FileHashPanel.Controls.Add(this.FileHashExportHashsBtn);
            this.FileHashPanel.Controls.Add(this.FileHashCompareBtn);
            this.FileHashPanel.Controls.Add(this.FileHashCompareTextBox);
            this.FileHashPanel.Controls.Add(this.FileHashUpperHashMode);
            this.FileHashPanel.Controls.Add(this.FileHashSelectFileBtn);
            this.FileHashPanel.Controls.Add(this.FileHashAlgorithmSelect);
            this.FileHashPanel.Controls.Add(this.FileHashStartBtn);
            this.FileHashPanel.Dock = DockStyle.Fill;
            this.FileHashPanel.Location = new Point(4, 4);
            this.FileHashPanel.Margin = new Padding(0);
            this.FileHashPanel.Name = "FileHashPanel";
            this.FileHashPanel.Padding = new Padding(5);
            this.FileHashPanel.Size = new Size(767, 542);
            this.FileHashPanel.TabIndex = 0;
            this.FileHashPanel.DragDrop += new DragEventHandler(this.FileHashPanel_DragDrop);
            this.FileHashPanel.DragEnter += new DragEventHandler(this.FileHashPanel_DragEnter);
            // 
            // FileHashDGV
            // 
            this.FileHashDGV.AllowUserToAddRows = false;
            this.FileHashDGV.AllowUserToDeleteRows = false;
            this.FileHashDGV.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.FileHashDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.FileHashDGV.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.FileHashDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.FileHashDGV.BackgroundColor = Color.White;
            this.FileHashDGV.BorderStyle = BorderStyle.None;
            this.FileHashDGV.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.SlateBlue;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle2.SelectionBackColor = Color.SlateBlue;
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            this.FileHashDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.FileHashDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.FileHashDGV.Cursor = Cursors.Hand;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.SlateBlue;
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            this.FileHashDGV.DefaultCellStyle = dataGridViewCellStyle3;
            this.FileHashDGV.EnableHeadersVisualStyles = false;
            this.FileHashDGV.GridColor = Color.Gray;
            this.FileHashDGV.Location = new Point(8, 54);
            this.FileHashDGV.MultiSelect = false;
            this.FileHashDGV.Name = "FileHashDGV";
            this.FileHashDGV.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.SlateBlue;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            this.FileHashDGV.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.FileHashDGV.RowHeadersVisible = false;
            this.FileHashDGV.ScrollBars = ScrollBars.Vertical;
            this.FileHashDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.FileHashDGV.Size = new Size(751, 404);
            this.FileHashDGV.TabIndex = 5;
            this.FileHashDGV.CellDoubleClick += new DataGridViewCellEventHandler(this.FileHashDGV_CellDoubleClick);
            // 
            // FileHashSizer
            // 
            this.FileHashSizer.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Left)));
            this.FileHashSizer.BackColor = Color.WhiteSmoke;
            this.FileHashSizer.BorderRadius = 5;
            this.FileHashSizer.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.FileHashSizer.Location = new Point(7, 463);
            this.FileHashSizer.Margin = new Padding(3);
            this.FileHashSizer.Name = "FileHashSizer";
            this.FileHashSizer.Size = new Size(78, 27);
            this.FileHashSizer.TabIndex = 6;
            this.FileHashSizer.Text = "00,00 XX";
            this.FileHashSizer.TextAlign = ContentAlignment.MiddleCenter;
            this.FileHashSizer.Visible = false;
            // 
            // FileHashStopBtn
            // 
            this.FileHashStopBtn.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.FileHashStopBtn.BackColor = Color.SlateBlue;
            this.FileHashStopBtn.BackgroundColor = Color.SlateBlue;
            this.FileHashStopBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.FileHashStopBtn.BorderColor = Color.SlateBlue;
            this.FileHashStopBtn.BorderRadius = 5;
            this.FileHashStopBtn.BorderSize = 0;
            this.FileHashStopBtn.Cursor = Cursors.Hand;
            this.FileHashStopBtn.Enabled = false;
            this.FileHashStopBtn.FlatAppearance.BorderSize = 0;
            this.FileHashStopBtn.FlatStyle = FlatStyle.Flat;
            this.FileHashStopBtn.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            this.FileHashStopBtn.ForeColor = Color.White;
            this.FileHashStopBtn.ImageAlign = ContentAlignment.MiddleRight;
            this.FileHashStopBtn.Location = new Point(534, 495);
            this.FileHashStopBtn.Margin = new Padding(1, 3, 3, 3);
            this.FileHashStopBtn.Name = "FileHashStopBtn";
            this.FileHashStopBtn.Padding = new Padding(5, 0, 5, 0);
            this.FileHashStopBtn.Size = new Size(225, 39);
            this.FileHashStopBtn.TabIndex = 11;
            this.FileHashStopBtn.Text = "DURDUR";
            this.FileHashStopBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.FileHashStopBtn.TextColor = Color.White;
            this.FileHashStopBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.FileHashStopBtn.UseVisualStyleBackColor = false;
            this.FileHashStopBtn.Click += new EventHandler(this.FileHashStopBtn_Click);
            // 
            // FileHashLoadBG_Panel
            // 
            this.FileHashLoadBG_Panel.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.FileHashLoadBG_Panel.Controls.Add(this.FileHashLoadFE_Panel);
            this.FileHashLoadBG_Panel.Location = new Point(8, 49);
            this.FileHashLoadBG_Panel.Name = "FileHashLoadBG_Panel";
            this.FileHashLoadBG_Panel.Size = new Size(751, 5);
            this.FileHashLoadBG_Panel.TabIndex = 4;
            this.FileHashLoadBG_Panel.Visible = false;
            // 
            // FileHashLoadFE_Panel
            // 
            this.FileHashLoadFE_Panel.BackColor = Color.SlateBlue;
            this.FileHashLoadFE_Panel.Dock = DockStyle.Left;
            this.FileHashLoadFE_Panel.Location = new Point(0, 0);
            this.FileHashLoadFE_Panel.Name = "FileHashLoadFE_Panel";
            this.FileHashLoadFE_Panel.Size = new Size(137, 5);
            this.FileHashLoadFE_Panel.TabIndex = 0;
            // 
            // FileHashExportHashsBtn
            // 
            this.FileHashExportHashsBtn.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.FileHashExportHashsBtn.BackColor = Color.SlateBlue;
            this.FileHashExportHashsBtn.BackgroundColor = Color.SlateBlue;
            this.FileHashExportHashsBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.FileHashExportHashsBtn.BorderColor = Color.SlateBlue;
            this.FileHashExportHashsBtn.BorderRadius = 5;
            this.FileHashExportHashsBtn.BorderSize = 0;
            this.FileHashExportHashsBtn.Cursor = Cursors.Hand;
            this.FileHashExportHashsBtn.FlatAppearance.BorderSize = 0;
            this.FileHashExportHashsBtn.FlatStyle = FlatStyle.Flat;
            this.FileHashExportHashsBtn.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.FileHashExportHashsBtn.ForeColor = Color.White;
            this.FileHashExportHashsBtn.ImageAlign = ContentAlignment.MiddleRight;
            this.FileHashExportHashsBtn.Location = new Point(408, 8);
            this.FileHashExportHashsBtn.Name = "FileHashExportHashsBtn";
            this.FileHashExportHashsBtn.Padding = new Padding(5, 0, 5, 0);
            this.FileHashExportHashsBtn.Size = new Size(185, 29);
            this.FileHashExportHashsBtn.TabIndex = 2;
            this.FileHashExportHashsBtn.Text = "DIŞA AKTAR";
            this.FileHashExportHashsBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.FileHashExportHashsBtn.TextColor = Color.White;
            this.FileHashExportHashsBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.FileHashExportHashsBtn.UseVisualStyleBackColor = false;
            this.FileHashExportHashsBtn.Visible = false;
            this.FileHashExportHashsBtn.Click += new EventHandler(this.FileHashExportHashsBtn_Click);
            // 
            // FileHashCompareBtn
            // 
            this.FileHashCompareBtn.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.FileHashCompareBtn.BackColor = Color.SlateBlue;
            this.FileHashCompareBtn.BackgroundColor = Color.SlateBlue;
            this.FileHashCompareBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.FileHashCompareBtn.BorderColor = Color.SlateBlue;
            this.FileHashCompareBtn.BorderRadius = 5;
            this.FileHashCompareBtn.BorderSize = 0;
            this.FileHashCompareBtn.Cursor = Cursors.Hand;
            this.FileHashCompareBtn.Enabled = false;
            this.FileHashCompareBtn.FlatAppearance.BorderSize = 0;
            this.FileHashCompareBtn.FlatStyle = FlatStyle.Flat;
            this.FileHashCompareBtn.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.FileHashCompareBtn.ForeColor = Color.White;
            this.FileHashCompareBtn.ImageAlign = ContentAlignment.MiddleRight;
            this.FileHashCompareBtn.Location = new Point(599, 463);
            this.FileHashCompareBtn.Name = "FileHashCompareBtn";
            this.FileHashCompareBtn.Padding = new Padding(5, 0, 5, 0);
            this.FileHashCompareBtn.Size = new Size(160, 27);
            this.FileHashCompareBtn.TabIndex = 9;
            this.FileHashCompareBtn.Text = "SINA";
            this.FileHashCompareBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.FileHashCompareBtn.TextColor = Color.White;
            this.FileHashCompareBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.FileHashCompareBtn.UseVisualStyleBackColor = false;
            this.FileHashCompareBtn.Visible = false;
            this.FileHashCompareBtn.Click += new EventHandler(this.FileHashCompareBtn_Click);
            // 
            // FileHashCompareTextBox
            // 
            this.FileHashCompareTextBox.Anchor = ((AnchorStyles)(((AnchorStyles.Bottom | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.FileHashCompareTextBox.BackColor = Color.WhiteSmoke;
            this.FileHashCompareTextBox.BorderStyle = BorderStyle.FixedSingle;
            this.FileHashCompareTextBox.Enabled = false;
            this.FileHashCompareTextBox.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.FileHashCompareTextBox.ForeColor = Color.Black;
            this.FileHashCompareTextBox.Location = new Point(197, 464);
            this.FileHashCompareTextBox.MaxLength = 256;
            this.FileHashCompareTextBox.Name = "FileHashCompareTextBox";
            this.FileHashCompareTextBox.Size = new Size(396, 25);
            this.FileHashCompareTextBox.TabIndex = 8;
            this.FileHashCompareTextBox.Visible = false;
            this.FileHashCompareTextBox.TextChanged += new EventHandler(this.FileHashCompareTextBox_TextChanged);
            // 
            // FileHashUpperHashMode
            // 
            this.FileHashUpperHashMode.AutoSize = true;
            this.FileHashUpperHashMode.BackColor = Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.FileHashUpperHashMode.BorderRadius = 2F;
            this.FileHashUpperHashMode.BorderThickness = 1F;
            this.FileHashUpperHashMode.CheckedColor = Color.DodgerBlue;
            this.FileHashUpperHashMode.CheckMarkColor = Color.White;
            this.FileHashUpperHashMode.Cursor = Cursors.Hand;
            this.FileHashUpperHashMode.DrawUncheckedFill = false;
            this.FileHashUpperHashMode.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            this.FileHashUpperHashMode.Location = new Point(139, 12);
            this.FileHashUpperHashMode.MaxBorderRadius = 8F;
            this.FileHashUpperHashMode.MaxBorderThickness = 4F;
            this.FileHashUpperHashMode.Name = "FileHashUpperHashMode";
            this.FileHashUpperHashMode.Padding = new Padding(5);
            this.FileHashUpperHashMode.Size = new Size(161, 20);
            this.FileHashUpperHashMode.TabIndex = 1;
            this.FileHashUpperHashMode.Text = "Büyük harf karma modu";
            this.FileHashUpperHashMode.UncheckedBackColor = Color.Transparent;
            this.FileHashUpperHashMode.UncheckedBorderColor = Color.Gray;
            this.FileHashUpperHashMode.UseVisualStyleBackColor = false;
            this.FileHashUpperHashMode.Visible = false;
            this.FileHashUpperHashMode.CheckedChanged += new EventHandler(this.FileHashUpperHashMode_CheckedChanged);
            // 
            // FileHashSelectFileBtn
            // 
            this.FileHashSelectFileBtn.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.FileHashSelectFileBtn.BackColor = Color.SlateBlue;
            this.FileHashSelectFileBtn.BackgroundColor = Color.SlateBlue;
            this.FileHashSelectFileBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.FileHashSelectFileBtn.BorderColor = Color.SlateBlue;
            this.FileHashSelectFileBtn.BorderRadius = 5;
            this.FileHashSelectFileBtn.BorderSize = 0;
            this.FileHashSelectFileBtn.Cursor = Cursors.Hand;
            this.FileHashSelectFileBtn.FlatAppearance.BorderSize = 0;
            this.FileHashSelectFileBtn.FlatStyle = FlatStyle.Flat;
            this.FileHashSelectFileBtn.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.FileHashSelectFileBtn.ForeColor = Color.White;
            this.FileHashSelectFileBtn.ImageAlign = ContentAlignment.MiddleRight;
            this.FileHashSelectFileBtn.Location = new Point(599, 8);
            this.FileHashSelectFileBtn.Name = "FileHashSelectFileBtn";
            this.FileHashSelectFileBtn.Padding = new Padding(5, 0, 5, 0);
            this.FileHashSelectFileBtn.Size = new Size(160, 29);
            this.FileHashSelectFileBtn.TabIndex = 3;
            this.FileHashSelectFileBtn.Text = "SEÇ";
            this.FileHashSelectFileBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.FileHashSelectFileBtn.TextColor = Color.White;
            this.FileHashSelectFileBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.FileHashSelectFileBtn.UseVisualStyleBackColor = false;
            this.FileHashSelectFileBtn.Click += new EventHandler(this.FileHashSelectFileBtn_Click);
            // 
            // FileHashAlgorithmSelect
            // 
            this.FileHashAlgorithmSelect.ArrowColor = Color.White;
            this.FileHashAlgorithmSelect.BackColor = Color.SlateBlue;
            this.FileHashAlgorithmSelect.ButtonColor = Color.SlateBlue;
            this.FileHashAlgorithmSelect.Cursor = Cursors.Hand;
            this.FileHashAlgorithmSelect.DrawMode = DrawMode.OwnerDrawFixed;
            this.FileHashAlgorithmSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            this.FileHashAlgorithmSelect.FlatStyle = FlatStyle.Flat;
            this.FileHashAlgorithmSelect.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.FileHashAlgorithmSelect.ForeColor = Color.White;
            this.FileHashAlgorithmSelect.FormattingEnabled = true;
            this.FileHashAlgorithmSelect.ItemHeight = 25;
            this.FileHashAlgorithmSelect.Location = new Point(8, 8);
            this.FileHashAlgorithmSelect.Margin = new Padding(3, 3, 3, 10);
            this.FileHashAlgorithmSelect.Name = "FileHashAlgorithmSelect";
            this.FileHashAlgorithmSelect.Size = new Size(125, 31);
            this.FileHashAlgorithmSelect.TabIndex = 0;
            this.FileHashAlgorithmSelect.SelectedIndexChanged += new EventHandler(this.FileHashAlgorithmSelect_SelectedIndexChanged);
            // 
            // FileHashStartBtn
            // 
            this.FileHashStartBtn.Anchor = ((AnchorStyles)(((AnchorStyles.Bottom | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.FileHashStartBtn.BackColor = Color.SlateBlue;
            this.FileHashStartBtn.BackgroundColor = Color.SlateBlue;
            this.FileHashStartBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.FileHashStartBtn.BorderColor = Color.SlateBlue;
            this.FileHashStartBtn.BorderRadius = 5;
            this.FileHashStartBtn.BorderSize = 0;
            this.FileHashStartBtn.Cursor = Cursors.Hand;
            this.FileHashStartBtn.Enabled = false;
            this.FileHashStartBtn.FlatAppearance.BorderSize = 0;
            this.FileHashStartBtn.FlatStyle = FlatStyle.Flat;
            this.FileHashStartBtn.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            this.FileHashStartBtn.ForeColor = Color.White;
            this.FileHashStartBtn.ImageAlign = ContentAlignment.MiddleRight;
            this.FileHashStartBtn.Location = new Point(7, 495);
            this.FileHashStartBtn.Margin = new Padding(3, 3, 1, 3);
            this.FileHashStartBtn.Name = "FileHashStartBtn";
            this.FileHashStartBtn.Padding = new Padding(5, 0, 5, 0);
            this.FileHashStartBtn.Size = new Size(525, 39);
            this.FileHashStartBtn.TabIndex = 10;
            this.FileHashStartBtn.Text = "BAŞLAT";
            this.FileHashStartBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.FileHashStartBtn.TextColor = Color.White;
            this.FileHashStartBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.FileHashStartBtn.UseVisualStyleBackColor = false;
            this.FileHashStartBtn.Click += new EventHandler(this.FileHashStartBtn_Click);
            // 
            // TextHash
            // 
            this.TextHash.Controls.Add(this.TextHashPanel);
            this.TextHash.Location = new Point(4, 5);
            this.TextHash.Name = "TextHash";
            this.TextHash.Padding = new Padding(4);
            this.TextHash.Size = new Size(775, 550);
            this.TextHash.TabIndex = 1;
            this.TextHash.Text = "TextHash";
            this.TextHash.UseVisualStyleBackColor = true;
            // 
            // TextHashPanel
            // 
            this.TextHashPanel.AllowDrop = true;
            this.TextHashPanel.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.TextHashPanel.Controls.Add(this.TextHashResultCopyBtn);
            this.TextHashPanel.Controls.Add(this.TextHashL3);
            this.TextHashPanel.Controls.Add(this.TextHashResultTextBox);
            this.TextHashPanel.Controls.Add(this.TextHashSaltingTextBox);
            this.TextHashPanel.Controls.Add(this.TextHashL2);
            this.TextHashPanel.Controls.Add(this.TextHashAlgorithmSelect);
            this.TextHashPanel.Controls.Add(this.TextHashSaltingLocateMode);
            this.TextHashPanel.Controls.Add(this.TextHashSaltingMode);
            this.TextHashPanel.Controls.Add(this.TextHashL1);
            this.TextHashPanel.Controls.Add(this.TextHashOriginalTextBox);
            this.TextHashPanel.Dock = DockStyle.Fill;
            this.TextHashPanel.Location = new Point(4, 4);
            this.TextHashPanel.Margin = new Padding(0);
            this.TextHashPanel.Name = "TextHashPanel";
            this.TextHashPanel.Padding = new Padding(5);
            this.TextHashPanel.Size = new Size(767, 542);
            this.TextHashPanel.TabIndex = 0;
            this.TextHashPanel.DragDrop += new DragEventHandler(this.TextHashPanel_DragDrop);
            this.TextHashPanel.DragEnter += new DragEventHandler(this.TextHashPanel_DragEnter);
            // 
            // TextHashResultCopyBtn
            // 
            this.TextHashResultCopyBtn.BackColor = Color.SlateBlue;
            this.TextHashResultCopyBtn.BackgroundColor = Color.SlateBlue;
            this.TextHashResultCopyBtn.BackgroundImageLayout = ImageLayout.Zoom;
            this.TextHashResultCopyBtn.BorderColor = Color.SlateBlue;
            this.TextHashResultCopyBtn.BorderRadius = 5;
            this.TextHashResultCopyBtn.BorderSize = 0;
            this.TextHashResultCopyBtn.Cursor = Cursors.Hand;
            this.TextHashResultCopyBtn.Dock = DockStyle.Bottom;
            this.TextHashResultCopyBtn.Enabled = false;
            this.TextHashResultCopyBtn.FlatAppearance.BorderSize = 0;
            this.TextHashResultCopyBtn.FlatStyle = FlatStyle.Flat;
            this.TextHashResultCopyBtn.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            this.TextHashResultCopyBtn.ForeColor = Color.White;
            this.TextHashResultCopyBtn.ImageAlign = ContentAlignment.MiddleRight;
            this.TextHashResultCopyBtn.Location = new Point(5, 498);
            this.TextHashResultCopyBtn.Margin = new Padding(7, 0, 8, 8);
            this.TextHashResultCopyBtn.Name = "TextHashResultCopyBtn";
            this.TextHashResultCopyBtn.Padding = new Padding(5, 0, 5, 0);
            this.TextHashResultCopyBtn.Size = new Size(757, 39);
            this.TextHashResultCopyBtn.TabIndex = 9;
            this.TextHashResultCopyBtn.Text = "KOPYALA";
            this.TextHashResultCopyBtn.TextAlign = ContentAlignment.MiddleLeft;
            this.TextHashResultCopyBtn.TextColor = Color.White;
            this.TextHashResultCopyBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.TextHashResultCopyBtn.UseVisualStyleBackColor = false;
            this.TextHashResultCopyBtn.Click += new EventHandler(this.TextHashResultCopyBtn_Click);
            // 
            // TextHashL3
            // 
            this.TextHashL3.AutoSize = true;
            this.TextHashL3.BackColor = Color.Transparent;
            this.TextHashL3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.TextHashL3.Location = new Point(4, 313);
            this.TextHashL3.Name = "TextHashL3";
            this.TextHashL3.Size = new Size(172, 19);
            this.TextHashL3.TabIndex = 7;
            this.TextHashL3.Text = "Oluşturulan Karma Değer:";
            this.TextHashL3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TextHashResultTextBox
            // 
            this.TextHashResultTextBox.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.TextHashResultTextBox.BackColor = Color.WhiteSmoke;
            this.TextHashResultTextBox.BorderStyle = BorderStyle.FixedSingle;
            this.TextHashResultTextBox.Enabled = false;
            this.TextHashResultTextBox.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TextHashResultTextBox.ForeColor = Color.Black;
            this.TextHashResultTextBox.Location = new Point(7, 337);
            this.TextHashResultTextBox.Margin = new Padding(3, 5, 0, 15);
            this.TextHashResultTextBox.MaxLength = 256;
            this.TextHashResultTextBox.Multiline = true;
            this.TextHashResultTextBox.Name = "TextHashResultTextBox";
            this.TextHashResultTextBox.Size = new Size(752, 149);
            this.TextHashResultTextBox.TabIndex = 8;
            // 
            // TextHashSaltingTextBox
            // 
            this.TextHashSaltingTextBox.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.TextHashSaltingTextBox.BackColor = Color.WhiteSmoke;
            this.TextHashSaltingTextBox.BorderStyle = BorderStyle.FixedSingle;
            this.TextHashSaltingTextBox.Enabled = false;
            this.TextHashSaltingTextBox.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TextHashSaltingTextBox.ForeColor = Color.Black;
            this.TextHashSaltingTextBox.Location = new Point(8, 246);
            this.TextHashSaltingTextBox.Margin = new Padding(3, 5, 5, 5);
            this.TextHashSaltingTextBox.MaxLength = 32;
            this.TextHashSaltingTextBox.Name = "TextHashSaltingTextBox";
            this.TextHashSaltingTextBox.Size = new Size(510, 25);
            this.TextHashSaltingTextBox.TabIndex = 4;
            this.TextHashSaltingTextBox.TextChanged += new EventHandler(this.TextHashSaltingTextBox_TextChanged);
            // 
            // TextHashL2
            // 
            this.TextHashL2.AutoSize = true;
            this.TextHashL2.BackColor = Color.Transparent;
            this.TextHashL2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.TextHashL2.Location = new Point(4, 222);
            this.TextHashL2.Margin = new Padding(0, 0, 3, 0);
            this.TextHashL2.Name = "TextHashL2";
            this.TextHashL2.Size = new Size(155, 19);
            this.TextHashL2.TabIndex = 3;
            this.TextHashL2.Text = "Tuzlama Değeri Giriniz:";
            this.TextHashL2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TextHashAlgorithmSelect
            // 
            this.TextHashAlgorithmSelect.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.TextHashAlgorithmSelect.ArrowColor = Color.White;
            this.TextHashAlgorithmSelect.BackColor = Color.SlateBlue;
            this.TextHashAlgorithmSelect.ButtonColor = Color.SlateBlue;
            this.TextHashAlgorithmSelect.Cursor = Cursors.Hand;
            this.TextHashAlgorithmSelect.DrawMode = DrawMode.OwnerDrawFixed;
            this.TextHashAlgorithmSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            this.TextHashAlgorithmSelect.FlatStyle = FlatStyle.Flat;
            this.TextHashAlgorithmSelect.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TextHashAlgorithmSelect.ForeColor = Color.White;
            this.TextHashAlgorithmSelect.FormattingEnabled = true;
            this.TextHashAlgorithmSelect.ItemHeight = 23;
            this.TextHashAlgorithmSelect.Location = new Point(624, 8);
            this.TextHashAlgorithmSelect.Name = "TextHashAlgorithmSelect";
            this.TextHashAlgorithmSelect.Size = new Size(135, 29);
            this.TextHashAlgorithmSelect.TabIndex = 1;
            this.TextHashAlgorithmSelect.SelectedIndexChanged += new EventHandler(this.TextHashAlgorithmSelect_SelectedIndexChanged);
            // 
            // TextHashSaltingLocateMode
            // 
            this.TextHashSaltingLocateMode.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.TextHashSaltingLocateMode.ArrowColor = Color.White;
            this.TextHashSaltingLocateMode.BackColor = Color.SlateBlue;
            this.TextHashSaltingLocateMode.ButtonColor = Color.SlateBlue;
            this.TextHashSaltingLocateMode.Cursor = Cursors.Hand;
            this.TextHashSaltingLocateMode.DrawMode = DrawMode.OwnerDrawFixed;
            this.TextHashSaltingLocateMode.DropDownStyle = ComboBoxStyle.DropDownList;
            this.TextHashSaltingLocateMode.FlatStyle = FlatStyle.Flat;
            this.TextHashSaltingLocateMode.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TextHashSaltingLocateMode.ForeColor = Color.White;
            this.TextHashSaltingLocateMode.FormattingEnabled = true;
            this.TextHashSaltingLocateMode.ItemHeight = 23;
            this.TextHashSaltingLocateMode.Location = new Point(526, 244);
            this.TextHashSaltingLocateMode.Margin = new Padding(3, 3, 3, 25);
            this.TextHashSaltingLocateMode.Name = "TextHashSaltingLocateMode";
            this.TextHashSaltingLocateMode.Size = new Size(233, 29);
            this.TextHashSaltingLocateMode.TabIndex = 5;
            this.TextHashSaltingLocateMode.Visible = false;
            this.TextHashSaltingLocateMode.SelectedIndexChanged += new EventHandler(this.TextHashSaltingLocateMode_SelectedIndexChanged);
            // 
            // TextHashSaltingMode
            // 
            this.TextHashSaltingMode.AutoSize = true;
            this.TextHashSaltingMode.BackColor = Color.Transparent;
            this.TextHashSaltingMode.BorderRadius = 2F;
            this.TextHashSaltingMode.BorderThickness = 1F;
            this.TextHashSaltingMode.CheckedColor = Color.DodgerBlue;
            this.TextHashSaltingMode.CheckMarkColor = Color.White;
            this.TextHashSaltingMode.Cursor = Cursors.Hand;
            this.TextHashSaltingMode.DrawUncheckedFill = false;
            this.TextHashSaltingMode.Enabled = false;
            this.TextHashSaltingMode.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            this.TextHashSaltingMode.Location = new Point(8, 279);
            this.TextHashSaltingMode.Margin = new Padding(3, 3, 3, 15);
            this.TextHashSaltingMode.MaxBorderRadius = 8F;
            this.TextHashSaltingMode.MaxBorderThickness = 4F;
            this.TextHashSaltingMode.Name = "TextHashSaltingMode";
            this.TextHashSaltingMode.Size = new Size(113, 20);
            this.TextHashSaltingMode.TabIndex = 6;
            this.TextHashSaltingMode.Text = "Tuzlama Modu";
            this.TextHashSaltingMode.UncheckedBackColor = Color.Transparent;
            this.TextHashSaltingMode.UncheckedBorderColor = Color.Gray;
            this.TextHashSaltingMode.UseVisualStyleBackColor = false;
            this.TextHashSaltingMode.CheckedChanged += new EventHandler(this.TextHashSaltingMode_CheckedChanged);
            // 
            // TextHashL1
            // 
            this.TextHashL1.AutoSize = true;
            this.TextHashL1.BackColor = Color.Transparent;
            this.TextHashL1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.TextHashL1.ForeColor = Color.Black;
            this.TextHashL1.Location = new Point(4, 12);
            this.TextHashL1.Margin = new Padding(3);
            this.TextHashL1.Name = "TextHashL1";
            this.TextHashL1.Size = new Size(150, 19);
            this.TextHashL1.TabIndex = 0;
            this.TextHashL1.Text = "Orijinal Değeri Giriniz:";
            this.TextHashL1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TextHashOriginalTextBox
            // 
            this.TextHashOriginalTextBox.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.TextHashOriginalTextBox.BackColor = Color.WhiteSmoke;
            this.TextHashOriginalTextBox.BorderStyle = BorderStyle.FixedSingle;
            this.TextHashOriginalTextBox.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TextHashOriginalTextBox.ForeColor = Color.Black;
            this.TextHashOriginalTextBox.Location = new Point(8, 48);
            this.TextHashOriginalTextBox.Margin = new Padding(3, 5, 0, 15);
            this.TextHashOriginalTextBox.MaxLength = 0;
            this.TextHashOriginalTextBox.Multiline = true;
            this.TextHashOriginalTextBox.Name = "TextHashOriginalTextBox";
            this.TextHashOriginalTextBox.ScrollBars = ScrollBars.Both;
            this.TextHashOriginalTextBox.Size = new Size(751, 162);
            this.TextHashOriginalTextBox.TabIndex = 2;
            this.TextHashOriginalTextBox.TextChanged += new EventHandler(this.TextHashOriginalTextBox_TextChanged);
            // 
            // HashCompare
            // 
            this.HashCompare.Controls.Add(this.HashComparePanel);
            this.HashCompare.Location = new Point(4, 5);
            this.HashCompare.Name = "HashCompare";
            this.HashCompare.Padding = new Padding(4);
            this.HashCompare.Size = new Size(775, 550);
            this.HashCompare.TabIndex = 2;
            this.HashCompare.Text = "HashCompare";
            this.HashCompare.UseVisualStyleBackColor = true;
            // 
            // HashComparePanel
            // 
            this.HashComparePanel.BackColor = Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            this.HashComparePanel.Controls.Add(this.HashCompareResult);
            this.HashComparePanel.Controls.Add(this.SecondHashValueLabel);
            this.HashComparePanel.Controls.Add(this.SecondHashValueTextBox);
            this.HashComparePanel.Controls.Add(this.FirstHashValueLabel);
            this.HashComparePanel.Controls.Add(this.FirstHashValueTextBox);
            this.HashComparePanel.Dock = DockStyle.Fill;
            this.HashComparePanel.Location = new Point(4, 4);
            this.HashComparePanel.Margin = new Padding(0);
            this.HashComparePanel.Name = "HashComparePanel";
            this.HashComparePanel.Padding = new Padding(5);
            this.HashComparePanel.Size = new Size(767, 542);
            this.HashComparePanel.TabIndex = 0;
            // 
            // HashCompareResult
            // 
            this.HashCompareResult.BackColor = Color.SlateBlue;
            this.HashCompareResult.BackgroundColor = Color.SlateBlue;
            this.HashCompareResult.BackgroundImageLayout = ImageLayout.Zoom;
            this.HashCompareResult.BorderColor = Color.SlateBlue;
            this.HashCompareResult.BorderRadius = 5;
            this.HashCompareResult.BorderSize = 0;
            this.HashCompareResult.Cursor = Cursors.Default;
            this.HashCompareResult.Dock = DockStyle.Bottom;
            this.HashCompareResult.FlatAppearance.BorderSize = 0;
            this.HashCompareResult.FlatStyle = FlatStyle.Flat;
            this.HashCompareResult.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            this.HashCompareResult.ForeColor = Color.White;
            this.HashCompareResult.ImageAlign = ContentAlignment.MiddleRight;
            this.HashCompareResult.Location = new Point(5, 498);
            this.HashCompareResult.Margin = new Padding(7, 0, 8, 8);
            this.HashCompareResult.Name = "HashCompareResult";
            this.HashCompareResult.Padding = new Padding(5, 0, 5, 0);
            this.HashCompareResult.Size = new Size(757, 39);
            this.HashCompareResult.TabIndex = 4;
            this.HashCompareResult.Text = "KOPYALA";
            this.HashCompareResult.TextAlign = ContentAlignment.MiddleLeft;
            this.HashCompareResult.TextColor = Color.White;
            this.HashCompareResult.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.HashCompareResult.UseVisualStyleBackColor = false;
            this.HashCompareResult.Visible = false;
            // 
            // SecondHashValueLabel
            // 
            this.SecondHashValueLabel.AutoSize = true;
            this.SecondHashValueLabel.BackColor = Color.Transparent;
            this.SecondHashValueLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.SecondHashValueLabel.ForeColor = Color.Black;
            this.SecondHashValueLabel.Location = new Point(4, 237);
            this.SecondHashValueLabel.Name = "SecondHashValueLabel";
            this.SecondHashValueLabel.Size = new Size(181, 19);
            this.SecondHashValueLabel.TabIndex = 2;
            this.SecondHashValueLabel.Text = "İkinci Karma Değeri Giriniz:";
            this.SecondHashValueLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SecondHashValueTextBox
            // 
            this.SecondHashValueTextBox.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.SecondHashValueTextBox.BackColor = Color.WhiteSmoke;
            this.SecondHashValueTextBox.BorderStyle = BorderStyle.FixedSingle;
            this.SecondHashValueTextBox.Enabled = false;
            this.SecondHashValueTextBox.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.SecondHashValueTextBox.ForeColor = Color.Black;
            this.SecondHashValueTextBox.Location = new Point(8, 261);
            this.SecondHashValueTextBox.Margin = new Padding(3, 5, 0, 15);
            this.SecondHashValueTextBox.MaxLength = 512;
            this.SecondHashValueTextBox.Multiline = true;
            this.SecondHashValueTextBox.Name = "SecondHashValueTextBox";
            this.SecondHashValueTextBox.Size = new Size(751, 157);
            this.SecondHashValueTextBox.TabIndex = 3;
            this.SecondHashValueTextBox.TextChanged += new EventHandler(this.SecondHashValueTextBox_TextChanged);
            // 
            // FirstHashValueLabel
            // 
            this.FirstHashValueLabel.AutoSize = true;
            this.FirstHashValueLabel.BackColor = Color.Transparent;
            this.FirstHashValueLabel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.FirstHashValueLabel.ForeColor = Color.Black;
            this.FirstHashValueLabel.Location = new Point(4, 12);
            this.FirstHashValueLabel.Margin = new Padding(3);
            this.FirstHashValueLabel.Name = "FirstHashValueLabel";
            this.FirstHashValueLabel.Size = new Size(187, 19);
            this.FirstHashValueLabel.TabIndex = 0;
            this.FirstHashValueLabel.Text = "Birinci Karma Değeri Giriniz:";
            this.FirstHashValueLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FirstHashValueTextBox
            // 
            this.FirstHashValueTextBox.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.FirstHashValueTextBox.BackColor = Color.WhiteSmoke;
            this.FirstHashValueTextBox.BorderStyle = BorderStyle.FixedSingle;
            this.FirstHashValueTextBox.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.FirstHashValueTextBox.ForeColor = Color.Black;
            this.FirstHashValueTextBox.Location = new Point(8, 42);
            this.FirstHashValueTextBox.Margin = new Padding(3, 5, 0, 30);
            this.FirstHashValueTextBox.MaxLength = 512;
            this.FirstHashValueTextBox.Multiline = true;
            this.FirstHashValueTextBox.Name = "FirstHashValueTextBox";
            this.FirstHashValueTextBox.Size = new Size(751, 168);
            this.FirstHashValueTextBox.TabIndex = 1;
            this.FirstHashValueTextBox.TextChanged += new EventHandler(this.FirstHashValueTextBox_TextChanged);
            // 
            // FileHash_BG_Worker
            // 
            this.FileHash_BG_Worker.WorkerReportsProgress = true;
            this.FileHash_BG_Worker.WorkerSupportsCancellation = true;
            this.FileHash_BG_Worker.DoWork += new DoWorkEventHandler(this.FileHash_BG_Worker_DoWork);
            this.FileHash_BG_Worker.ProgressChanged += new ProgressChangedEventHandler(this.FileHash_BG_Worker_ProgressChanged);
            this.FileHash_BG_Worker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(this.FileHash_BG_Worker_RunWorkerCompleted);
            // 
            // HeaderPanel
            // 
            this.HeaderPanel.BackColor = Color.Transparent;
            this.HeaderPanel.ColumnCount = 1;
            this.HeaderPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.HeaderPanel.Controls.Add(this.HeaderInPanel, 0, 0);
            this.HeaderPanel.Dock = DockStyle.Top;
            this.HeaderPanel.Location = new Point(225, 0);
            this.HeaderPanel.Margin = new Padding(4, 3, 3, 3);
            this.HeaderPanel.Name = "HeaderPanel";
            this.HeaderPanel.Padding = new Padding(4, 0, 0, 0);
            this.HeaderPanel.RowCount = 1;
            this.HeaderPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.HeaderPanel.Size = new Size(783, 42);
            this.HeaderPanel.TabIndex = 1;
            // 
            // MenuGapPanel
            // 
            this.MenuGapPanel.BackColor = Color.Transparent;
            this.MenuGapPanel.Location = new Point(225, 0);
            this.MenuGapPanel.Name = "MenuGapPanel";
            this.MenuGapPanel.Size = new Size(4, 42);
            this.MenuGapPanel.TabIndex = 2;
            // 
            // VimeraMain
            // 
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.WhiteSmoke;
            this.ClientSize = new Size(1008, 601);
            this.Controls.Add(this.MainContent);
            this.Controls.Add(this.HeaderPanel);
            this.Controls.Add(this.MenuGapPanel);
            this.Controls.Add(this.LeftPanel);
            this.DoubleBuffered = true;
            this.Icon = Resources.VimeraLogo;
            this.MinimumSize = new Size(1024, 640);
            this.Name = "VimeraMain";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Vimera";
            this.FormClosing += new FormClosingEventHandler(this.Vimera_FormClosing);
            this.Load += new EventHandler(this.Vimera_Load);
            this.LeftPanel.ResumeLayout(false);
            this.HeaderInPanel.ResumeLayout(false);
            this.HeaderInPanel.PerformLayout();
            ((ISupportInitialize)(this.HeaderImage)).EndInit();
            this.HeaderMenu.ResumeLayout(false);
            this.HeaderMenu.PerformLayout();
            this.MainContent.ResumeLayout(false);
            this.FileHash.ResumeLayout(false);
            this.FileHashPanel.ResumeLayout(false);
            this.FileHashPanel.PerformLayout();
            ((ISupportInitialize)(this.FileHashDGV)).EndInit();
            this.FileHashLoadBG_Panel.ResumeLayout(false);
            this.TextHash.ResumeLayout(false);
            this.TextHashPanel.ResumeLayout(false);
            this.TextHashPanel.PerformLayout();
            this.HashCompare.ResumeLayout(false);
            this.HashComparePanel.ResumeLayout(false);
            this.HashComparePanel.PerformLayout();
            this.HeaderPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Panel LeftPanel;
        private Panel MenuGapPanel;
        private Panel HeaderInPanel;
        private Button HashCompareBtn;
        private Button TextHashBtn;
        private Button FileHashBtn;
        private Label HeaderText;
        private TSCustomTabControl MainContent;
        private TabPage FileHash;
        private TabPage TextHash;
        private TabPage HashCompare;
        private Panel FileHashPanel;
        private Panel TextHashPanel;
        private Panel HashComparePanel;
        private TSCustomButton FileHashStartBtn;
        internal TSCustomComboBox FileHashAlgorithmSelect;
        private TSCustomButton FileHashSelectFileBtn;
        private DataGridView FileHashDGV;
        private TSCustomCheckBox FileHashUpperHashMode;
        private TSCustomButton FileHashCompareBtn;
        internal TextBox FileHashCompareTextBox;
        private BackgroundWorker FileHash_BG_Worker;
        private Panel FileHashLoadBG_Panel;
        private Panel FileHashLoadFE_Panel;
        private TSCustomButton FileHashExportHashsBtn;
        private TSCustomLabel FileHashTimer;
        internal TSCustomComboBox TextHashAlgorithmSelect;
        internal TextBox TextHashOriginalTextBox;
        internal TextBox TextHashResultTextBox;
        private TSCustomButton TextHashResultCopyBtn;
        internal TextBox TextHashSaltingTextBox;
        private TSCustomCheckBox TextHashSaltingMode;
        private Label TextHashL2;
        private Label TextHashL1;
        private Label TextHashL3;
        internal TSCustomComboBox TextHashSaltingLocateMode;
        private Label FirstHashValueLabel;
        internal TextBox FirstHashValueTextBox;
        private Label SecondHashValueLabel;
        internal TextBox SecondHashValueTextBox;
        private TableLayoutPanel HeaderPanel;
        private PictureBox HeaderImage;
        private MenuStrip HeaderMenu;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem languageToolStripMenuItem;
        private ToolStripMenuItem englishToolStripMenuItem;
        private ToolStripMenuItem turkishToolStripMenuItem;
        private ToolStripMenuItem themeToolStripMenuItem;
        private ToolStripMenuItem lightThemeToolStripMenuItem;
        private ToolStripMenuItem darkThemeToolStripMenuItem;
        private ToolStripMenuItem startupToolStripMenuItem;
        private ToolStripMenuItem checkForUpdatesToolStripMenuItem;
        private ToolStripMenuItem windowedToolStripMenuItem;
        private ToolStripMenuItem fullScreenToolStripMenuItem;
        private TSCustomButton FileHashStopBtn;
        private TSCustomLabel FileHashSizer;
        private ToolStripMenuItem donateToolStripMenuItem;
        private TSCustomButton HashCompareResult;
        private ToolStripMenuItem systemThemeToolStripMenuItem;
        private ToolStripMenuItem chineseToolStripMenuItem;
        private ToolStripMenuItem japaneseToolStripMenuItem;
        private ToolStripMenuItem koreanToolStripMenuItem;
        private ToolStripMenuItem arabicToolStripMenuItem;
        private ToolStripMenuItem frenchToolStripMenuItem;
        private ToolStripMenuItem germanToolStripMenuItem;
        private ToolStripMenuItem hindiToolStripMenuItem;
        private ToolStripMenuItem italianToolStripMenuItem;
        private ToolStripMenuItem polishToolStripMenuItem;
        private ToolStripMenuItem portugueseToolStripMenuItem;
        private ToolStripMenuItem russianToolStripMenuItem;
        private ToolStripMenuItem spanishToolStripMenuItem;
        private ToolStripMenuItem dutchToolStripMenuItem;
        private ToolStripMenuItem contextMenuToolStripMenuItem;
        private ToolStripMenuItem contextMenuOnToolStripMenuItem;
        private ToolStripMenuItem contextMenuOffToolStripMenuItem;
    }
}
