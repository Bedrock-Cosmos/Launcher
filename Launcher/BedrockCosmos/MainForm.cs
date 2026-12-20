using AutoUpdaterDotNET;
using BedrockCosmos.App;
using BedrockCosmos.App.MenuEditor;
using BedrockCosmos.App.UI;
using BedrockCosmos.Proxy;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// =============================================================================
// Bedrock Cosmos - Copyright (c) 2026
//
// This file is part of Bedrock Cosmos, licensed under the MIT License.
// You must read and agree to the terms of the MIT License before using,
// copying, modifying, or distributing this code.
//
// MIT License - Full terms: https://opensource.org/licenses/MIT
// =============================================================================

namespace BedrockCosmos
{
    public partial class MainForm : Form
    {
        // Toggle button colors used by the editor settings buttons.
        private static readonly Color EditorToggleOn = Color.FromArgb(0, 188, 71);
        private static readonly Color EditorToggleOff = Color.FromArgb(75, 75, 75);
        private static readonly Version NoVersion = new Version(0, 0, 0, 0);

        private ImageDocument capesDocument;
        private SkinPackDocument skinPackDocument;
        private LaunchManager launchManager;
        private static ProxyController controller;
        private Image launcherBackground;
        private Bitmap scaledBackground; // Used to scale the background properly in Tile mode.
        private readonly ThemeManager themes = new ThemeManager();
        private NodeSyncState syncState = new NodeSyncState();
        private FormWindowState lastWindowState = FormWindowState.Normal;
        private string _previewRequestId;
        private bool capesDirty;
        private bool skinPacksDirty;
        private bool skinPacksLoaded;
        private Label skinCountLabel;
        private Rectangle? capePreviewBounds; // Where the designer put the preview button, restored when back on capes.
        private Point capeMultipleIconLocation;
        private string treeContext = EditorContexts.Cape; // Dataset currently in TreeView.
        private bool redownloadTried;
        private bool launchInProgress;
        private DateTime nextBackgroundRetry = DateTime.MinValue; // Background mode won't retry a failed launch before this time (UTC).
        private static readonly TimeSpan BackgroundRetryCooldown = TimeSpan.FromSeconds(60);
        public string editorContext = "Cape";

        // For window movement
        private bool drag;
        private Point startPoint = Point.Empty;

        public MainForm()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            InitializeComponent();
            CreateSkinCountLabel();
            //ApplyHalloweenTheme();

            syncState = NodeSyncState.Load(PathDefinitions.CapesSyncStateFile);
            CapeTreeView.NewItemsSeen += items => { syncState.MarkSeen(items, PathDefinitions.CapesSyncStateFile); UpdateNewBadges(); };
            CapeTreeView.DataChanged += (s, e) =>
            {
                if (treeContext == EditorContexts.SkinPack)
                    skinPacksDirty = true;
                else
                    capesDirty = true;
            };
            UpdateNewBadges();

            TabControl.MakeTransparent();
            StyledMessageBox.TitleBarImage = AppIcon.BackgroundImage;

            string backgroundPath = Path.Combine(PathDefinitions.AppDirectory, "Background.png");
            if (File.Exists(backgroundPath))
                GetLauncherBackground(backgroundPath);

            Directory.CreateDirectory(PathDefinitions.CosmosAppData);

            CosmosConsole.Initialize(DevConsole);
            launchManager = new LaunchManager();
            controller = new ProxyController();
            StatusLabel.Text = "";
            NodeStatusLabel.Text = "";
            NodeNameLabel.Text = "";
            NodeUuidLabel.Text = "";

            // Will also log messages to the main console if uncommented.
            //CosmosConsole.LogToMainConsole = true;
            launchManager.InitializeMgrLaunchButton(LaunchButton);
            launchManager.InitializeMgrVersionLabel(VersionLabel);
            launchManager.SetCurrentVersions();

            LanguageHandler.AddLangsToComboBox(LanguageComboBox);
            SettingsManager.LoadSettings();
            ApplySettings();
            ShowSplashMessage();
        }

        private void GetLauncherBackground(string imagePath)
        {
            // Copy into memory so the file isn't locked for the lifetime of the app.
            using (var img = Image.FromFile(imagePath))
                launcherBackground = new Bitmap(img);
        }

        private void RebuildScaledBackground()
        {
            scaledBackground?.Dispose();
            scaledBackground = null;

            if (launcherBackground == null || ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;

            scaledBackground = new Bitmap(ClientSize.Width, ClientSize.Height, PixelFormat.Format32bppPArgb); // PArgb is the fastest format to blit.

            using (var g = Graphics.FromImage(scaledBackground))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                using (var attributes = new ImageAttributes())
                {
                    attributes.SetWrapMode(WrapMode.TileFlipXY);
                    g.DrawImage(launcherBackground, new Rectangle(Point.Empty, ClientSize),
                        0, 0, launcherBackground.Width, launcherBackground.Height,
                        GraphicsUnit.Pixel, attributes);
                }
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (launcherBackground == null)
            {
                base.OnPaintBackground(e);
                return;
            }

            if (scaledBackground == null || scaledBackground.Size != ClientSize)
                RebuildScaledBackground();

            if (scaledBackground != null)
                e.Graphics.DrawImage(scaledBackground, e.ClipRectangle, e.ClipRectangle, GraphicsUnit.Pixel);
        }

        // Next two overrides keep the custom background in place if window size is changed or window is minimized.
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);

            if (WindowState != FormWindowState.Minimized && lastWindowState == FormWindowState.Minimized)
            {
                Invalidate(true);
                Update();
            }
            lastWindowState = WindowState;
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible)
            {
                Invalidate(true);
                Update();
            }
        }

        private void ShowSplashMessage()
        {
            DateTime today = DateTime.Today;
            if (today.Month == 10 && today.Day == 31)
                StatusLabel.Text = "Happy Halloween!";
            else if (today.Month == 12 && today.Day == 25)
                StatusLabel.Text = "Merry Christmas!";
        }

        private void ApplyHalloweenTheme()
        {
            var night = Color.FromArgb(0, 6, 16);
            var orange = Color.FromArgb(244, 148, 15);
            var slate = Color.FromArgb(50, 56, 66);
            var slateDark = Color.FromArgb(30, 36, 46);

            var t = Theme.Dark.Clone();
            t.Background = t.BackgroundDeep = t.Surface = t.ComboDivider = t.ComboDividerShadow = night;
            t.Accent = t.ComboBorder = t.ComboArrow = t.DropdownHoverAccent = t.SwitchKnob = t.Text = (Color)(t.IconColor = orange);
            t.AccentDark = Color.FromArgb(224, 79, 0);
            t.ButtonNormal = t.ButtonHover = t.ButtonPressed = t.DropdownHover = t.SwitchOn = t.ScrollThumbHover = slate;
            t.SwitchOff = t.ScrollThumb = slateDark;
            t.DropdownHoverText = Color.FromArgb(245, 190, 120);

            themes.ExcludeFromIconTint(AppIcon, LaunchButton, AboutButton);
            themes.Apply(this, t);
        }

        public void HandleIncomingArgs(string[] args)
        {
            foreach (var arg in args)
            {
                if (string.IsNullOrWhiteSpace(arg)) continue;

                if (arg.StartsWith("bedrockcosmos://", StringComparison.OrdinalIgnoreCase))
                    HandleUri(arg);
                else if (arg.EndsWith(".bcpack", StringComparison.OrdinalIgnoreCase))
                    ShowComingSoon("BCPack", arg);
                else if (arg.EndsWith(".bcpersona", StringComparison.OrdinalIgnoreCase))
                    ShowComingSoon("BCPersona", arg);
            }
        }

        private void HandleUri(string uri)
        {
            // For bedrockcosmos:// URIs
            string handledUri = UriHandler.Handle(uri);
            if (!SettingsManager.ProxyStarted && !SettingsManager.BackgroundMode)
            {
                BeginLaunchUi();
                StartLaunch(false, handledUri);
            }
            else
            {
                launchManager.OpenMinecraft(handledUri);
            }
        }

        private static void ShowComingSoon(string fileKind, string filePath)
        {
            MessageBox.Show(
                $"Support for {fileKind} files is coming soon!",
                Path.GetFileName(filePath),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ApplySettings()
        {
            LanguageComboBox.SelectedItem = LanguageHandler.GetLanguageName(SettingsManager.Language);
            BackgroundModeSwitch.Checked = SettingsManager.BackgroundMode;
            DiscordRichPresenceSwitch.Checked = SettingsManager.DiscordRpc;

            if (SettingsManager.DevMenuEnabled)
            {
                SettingsManager.DevMenuClicks = 7;
                AppIcon.Cursor = Cursors.Hand;
                CosmosConsole.WriteLine("Developer mode enabled.");
            }

            NewsSwitch.Checked = SettingsManager.News;

            // Menu Editor toggles
            SetToggleColor(AutoAddNewNodesButton, SettingsManager.EditorAutoAddNewNodes);
            SetToggleColor(ShowNodeCountButton, SettingsManager.EditorNodeCount);
            SetToggleColor(ShowWarningDialogsButton, SettingsManager.EditorWarningDialogs);
            SetToggleColor(HdThumbnailsButton, SettingsManager.EditorHdThumbnails);
            SetToggleColor(ShowNodeIdsButton, SettingsManager.EditorNodeIds);
            CapeTreeView.ShowItemCountInHeader = SettingsManager.EditorNodeCount;
            ImageCache.SetHighQuality(SettingsManager.EditorHdThumbnails);

            PortNumberUpDown.Value = SettingsManager.PortNumber;
            EnableLoggingSwitch.Checked = SettingsManager.EnableLogging;
            DetailedLoggingSwitch.Checked = SettingsManager.DetailedLogging;
        }

        private void MinimizeButton_Click(object sender, EventArgs e)
        {
            if (SettingsManager.BackgroundMode)
            {
                Hide();
                TrayIcon.Visible = true;
            }
            else
            {
                WindowState = FormWindowState.Minimized;
            }
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (SettingsManager.ProxyStarted && controller != null)
            {
                try { controller.Stop(); } catch { }
                try { controller.Dispose(); } catch { }
                controller = null;
            }

            try { DiscordRichPresence.DisposeRpc(); } catch { }
            try { AsyncHttpOperations.Dispose(); } catch { }

            scaledBackground?.Dispose();
            launcherBackground?.Dispose();
        }

        private void TrayIcon_Click(object sender, EventArgs e)
        {
            RestoreFromTray();
        }

        private void RestoreFromTray()
        {
            Show();
            WindowState = FormWindowState.Normal;
            TrayIcon.Visible = false;
        }

        private void TopPanel_MouseDown(object sender, MouseEventArgs e)
        {
            drag = true;
            startPoint = e.Location;
        }

        private void TopPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (!drag) return;

            Point p = PointToScreen(e.Location);
            Location = new Point(p.X - startPoint.X, p.Y - startPoint.Y);
        }

        private void TopPanel_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }

        private void LaunchButton_Click(object sender, EventArgs e)
        {
            if (!SettingsManager.ProxyStarted)
            {
                BeginLaunchUi();
                StartLaunch();
            }
            else
            {
                CosmosConsole.WriteLine("Stopping proxy...");
                SettingsManager.ProxyStarted = false;

                launchManager.ResetLaunchStatus();
                controller.Stop();

                CosmosConsole.WriteLine("Proxy stopped!");
            }
        }

        private void BeginLaunchUi()
        {
            LaunchButton.Enabled = false;
            BackgroundModeSwitch.Enabled = false;
            StatusLabel.Text = "";

            CosmosConsole.WriteLine("Starting proxy...");
            LaunchButton.Text = LanguageHandler.Get("Home.LaunchButton.Entering");
            launchManager.UpdateLaunchButtonColor("purple");
        }

        private async void StartLaunch(bool backgroundMode = false, string uri = "")
        {
            if (launchInProgress) return;

            launchInProgress = true;
            try { await StartLaunchAsync(backgroundMode, uri); }
            finally { launchInProgress = false; }
        }

        private async Task StartLaunchAsync(bool backgroundMode, string uri)
        {
            await launchManager.InternetCheck();
            await AsyncHttpOperations.TrackSessionStartAsync();

            if (!(launchManager.LatestLauncherVersion > NoVersion))
            {
                if (!backgroundMode)
                    launchManager.ResetLaunchStatus();

                StatusLabel.Text = LanguageHandler.Get("Home.StatusLabel.NoInternet");
                return;
            }

            bool updateLauncher = launchManager.CheckLauncherUpdate();

            if (updateLauncher && !SettingsManager.LauncherUpdatePrompted)
            {
                SettingsManager.LauncherUpdatePrompted = true;
                TabControl.SelectedTab = UpdatePage;

                if (!backgroundMode)
                    launchManager.ResetLaunchStatus();
                else
                    RestoreFromTray(); // Launcher pops back up if there is an update while in background mode.

                return;
            }

            if (backgroundMode && TabControl.SelectedTab == UpdatePage)
                return;

            if (launchManager.CheckResponsesUpdate() && !updateLauncher ||
                !Directory.Exists(PathDefinitions.ResponsesDirectory))
            {
                if (backgroundMode)
                    BackgroundModeTimer.Stop();

                launchManager.UpdateLaunchButtonColor("purple");
                LaunchButton.Text = LanguageHandler.Get("Home.LaunchButton.Updating");
                await launchManager.UpdateResponses();
                await SyncAndRefreshCapesAsync();
            }

            try
            {
                JsonData.InitializeJsons();
            }
            catch (Exception)
            {
                JsonData.ClearRequiredResponseFiles();

                if (!backgroundMode)
                    launchManager.ResetLaunchStatus();

                StatusLabel.Text = LanguageHandler.Get(backgroundMode
                    ? "Home.StatusLabel.JsonsFailedBackground"
                    : "Home.StatusLabel.JsonsFailed");

                if (backgroundMode && SettingsManager.BackgroundMode)
                {
                    // Try again after a cooldown instead of leaving the timer stopped.
                    nextBackgroundRetry = DateTime.UtcNow + BackgroundRetryCooldown;
                    BackgroundModeTimer.Start();
                }
                return;
            }

            nextBackgroundRetry = DateTime.MinValue;
            SettingsManager.ProxyStarted = true;

            await Task.Run(() =>
            {
                try { controller.StartProxy(); } catch { }
            });

            if (!backgroundMode) // Different button/label behaviors depending on current mode.
            {
                LaunchButton.Enabled = true;
                BackgroundModeSwitch.Enabled = true;
                LaunchButton.Text = LanguageHandler.Get("Home.LaunchButton.Running");
                launchManager.OpenMinecraft(uri);
            }
            else
            {
                BackgroundModeTimer.Start();
                launchManager.UpdateLaunchButtonColor("purple");
                LaunchButton.Text = LanguageHandler.Get("Home.LaunchButton.Listening");
                StatusLabel.Text = LanguageHandler.Get("Home.StatusLabel.ProxyEnabled");
            }
            CosmosConsole.WriteLine("Proxy started!");
        }

        private void BackgroundModeToggle_CheckedChanged(object sender, EventArgs e)
        {
            bool on = BackgroundModeSwitch.Checked;
            SettingsManager.BackgroundMode = on;

            if (on)
            {
                LaunchButton.Enabled = false;
                LaunchButton.Text = LanguageHandler.Get("Home.LaunchButton.Listening");
                StatusLabel.Text = LanguageHandler.Get(SettingsManager.ProxyStarted
                    ? "Home.StatusLabel.ProxyEnabled"
                    : "Home.StatusLabel.ProxyDisabled");
                nextBackgroundRetry = DateTime.MinValue; // Toggling on always allows an immediate attempt.
                BackgroundModeTimer.Start();
            }
            else
            {
                LaunchButton.Enabled = true;
                LaunchButton.Text = LanguageHandler.Get(SettingsManager.ProxyStarted
                    ? "Home.LaunchButton.Running"
                    : "Home.LaunchButton.Launch");
                StatusLabel.Text = "";
                BackgroundModeTimer.Stop();
            }

            CosmosConsole.WriteLine(on ? "Background Mode enabled." : "Background Mode disabled.");
        }

        private void BackgroundModeTimer_Tick(object sender, EventArgs e)
        {
            if (IsMinecraftRunning())
            {
                if (!SettingsManager.ProxyStarted && DateTime.UtcNow >= nextBackgroundRetry)
                    StartLaunch(true);
            }
            else if (SettingsManager.ProxyStarted)
            {
                SettingsManager.ProxyStarted = false;
                launchManager.UpdateLaunchButtonColor("green");
                StatusLabel.Text = LanguageHandler.Get("Home.StatusLabel.ProxyDisabled");
                controller.Stop();
                CosmosConsole.WriteLine("Proxy stopped!");
            }
        }

        private static bool IsMinecraftRunning()
        {
            Process[] processes = Process.GetProcessesByName("Minecraft.Windows");
            try { return processes.Length > 0; }
            finally { foreach (var p in processes) p.Dispose(); }
        }

        private async void FixProxyHangButton_Click(object sender, EventArgs e)
        {
            if (SettingsManager.ProxyStarted)
                return;

            await Task.Run(() => controller.StartProxy());

            controller.Stop();
            CosmosConsole.WriteLine("Reset proxy.");
        }

        private void AboutButton_Click(object sender, EventArgs e)
        {
            TabControl.SelectedTab = AboutPage;
        }

        private void SettingsButton_Click(object sender, EventArgs e)
        {
            TabControl.SelectedTab = SettingsPage;
        }

        private void AppIcon_Click(object sender, EventArgs e)
        {
            if (SettingsManager.DevMenuCheck())
            {
                AppIcon.Cursor = Cursors.Default;
                TabControl.SelectedTab = DevPage;
            }
        }

        private void ReturnToHomeScreen(object sender, EventArgs e)
        {
            if (sender == DevBackButton)
                AppIcon.Cursor = Cursors.Hand;

            TabControl.SelectedTab = HomePage;
        }

        private static void OpenUrl(string url)
        {
            Process.Start(url);
        }

        private void OpenDiscordLink(object sender, EventArgs e) => OpenUrl("https://discord.gg/HRG2NapegP");

        private void OpenGitHubLink(object sender, EventArgs e) => OpenUrl("https://github.com/Bedrock-Cosmos");

        private void OpenWebsiteLink(object sender, EventArgs e) => OpenUrl("https://bedrock-cosmos.app/");

        private void ChangelogLabel_Click(object sender, EventArgs e) => OpenUrl("https://bedrock-cosmos.app/changelogs/");

        private void DiscordRichPresenceSwitch_CheckedChanged(object sender, EventArgs e)
        {
            SettingsManager.DiscordRpc = DiscordRichPresenceSwitch.Checked;

            try
            {
                if (SettingsManager.DiscordRpc)
                {
                    DiscordRichPresence.InitializeRpc();
                    DiscordRichPresence.UpdatePresence();
                }
                else
                {
                    DiscordRichPresence.DisposeRpc();
                }
            }
            catch { }
        }

        private void NewsSwitch_CheckedChanged(object sender, EventArgs e)
        {
            SettingsManager.News = NewsSwitch.Checked;
        }

        private void PortNumberUpDown_Validated(object sender, EventArgs e)
        {
            if ((int)PortNumberUpDown.Value == SettingsManager.PortNumber)
                return;

            SettingsManager.PortNumber = (int)PortNumberUpDown.Value;
            CosmosConsole.WriteLine($"Updated port number to {SettingsManager.PortNumber}.");
        }

        private void PortNumberUpDown_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                Validate();
            }
        }

        private void EnableLoggingSwitch_CheckedChanged(object sender, EventArgs e)
        {
            if (EnableLoggingSwitch.Checked)
            {
                SettingsManager.EnableLogging = true;
                CosmosConsole.WriteLine("Logging enabled.");
            }
            else
            {
                CosmosConsole.WriteLine("Logging disabled.");
                SettingsManager.EnableLogging = false;
            }
        }

        private void DetailedLoggingSwitch_CheckedChanged(object sender, EventArgs e)
        {
            SettingsManager.DetailedLogging = DetailedLoggingSwitch.Checked;
            CosmosConsole.WriteLine(DetailedLoggingSwitch.Checked ? "Detailed logs enabled." : "Detailed logs disabled.");
        }

        private void ExportLogsButton_Click(object sender, EventArgs e)
        {
            CosmosConsole.ExportLogs();
        }

        private void ClearLogsButton_Click(object sender, EventArgs e)
        {
            DevConsole.Text = "";
        }

        private void ResetNewsButton_Click(object sender, EventArgs e)
        {
            File.Delete(Path.Combine(PathDefinitions.MiscDirectory, "NewsHistory.json"));
            File.Delete(Path.Combine(PathDefinitions.CustomJsonsDirectory, "CurrentLoginAnnouncement.json"));
            File.Delete(Path.Combine(PathDefinitions.CustomJsonsDirectory, "News.json"));

            NewsManager.ResetNewsVariables();
            CosmosConsole.WriteLine("Reset news.");
        }

        private void DisableDevMenuButton_Click(object sender, EventArgs e)
        {
            SettingsManager.DisableDevMenu();
            TabControl.SelectedTab = HomePage;
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            UpdateButton.Enabled = false;
            CancelUpdateButton.Enabled = false;
            if (SettingsManager.BackgroundMode)
                BackgroundModeTimer.Stop();

            try
            {
                //AutoUpdater.ReportErrors = true;
                AutoUpdater.Mandatory = true;
                AutoUpdater.UpdateMode = Mode.ForcedDownload;
                AutoUpdater.Start("https://raw.githubusercontent.com/Bedrock-Cosmos/Website/refs/heads/main/CurrentVersion.xml");
            }
            catch (Exception)
            {
                StatusLabel.Text = LanguageHandler.Get("Home.StatusLabel.NoInternet");
                TabControl.SelectedTab = HomePage;

                SettingsManager.LauncherUpdatePrompted = false;
                UpdateButton.Enabled = true;
                CancelUpdateButton.Enabled = true;
                CloseButton.Enabled = true;
                if (SettingsManager.BackgroundMode)
                    BackgroundModeTimer.Start();
            }
        }

        private void LanguageComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedLanguage = LanguageComboBox.SelectedItem?.ToString();
            if (selectedLanguage == null)
                return;

            string langFile = LanguageHandler.GetLangFileName(selectedLanguage);
            SettingsManager.Language = langFile;

            LanguageHandler.Load(Path.Combine(PathDefinitions.AppDirectory, "Texts", langFile + ".lang"));
            UpdateLauncherLanguage();
            CosmosConsole.WriteLine($"Language set to {selectedLanguage}.");
        }

        private static void SetTexts(params (Control control, string key)[] items)
        {
            foreach (var (control, key) in items)
                control.Text = LanguageHandler.Get(key);
        }

        private static void SetTooltips(params (RoundButton button, string key)[] items)
        {
            foreach (var (button, key) in items)
                button.TooltipText = LanguageHandler.Get(key);
        }

        private void UpdateLauncherLanguage()
        {
            SetTexts(
                (TopLabel, "App.TopLabel.Name"),
                (AboutLabel, "About.AboutLabel.Text"),
                (DiscordLabel, "About.DiscordLabel.Text"),
                (GitHubLabel, "About.GitHubLabel.Text"),
                (WebsiteLabel, "About.WebsiteLabel.Text"),
                (CapeMenuEditorTitleLabel, "Settings.CapeMenuEditor.Title"),
                (CapeMenuEditorDescriptionLabel, "Settings.CapeMenuEditor.Text"),
                (CapeMenuEditorButton, "Settings.Button.Open"),
                (SkinPackMenuEditorTitleLabel, "Settings.SkinPackMenuEditor.Title"),
                (SkinPackMenuEditorDescriptionLabel, "Settings.SkinPackMenuEditor.Text"),
                (SkinPackMenuEditorButton, "Settings.Button.Open"),
                (BackgroundModeTitleLabel, "Settings.BackgroundMode.Title"),
                (BackgroundModeDescriptionLabel, "Settings.BackgroundMode.Description"),
                (DiscordRichPresenceLabel, "Settings.DiscordRichPresence.Title"),
                (DiscordRichPresenceDescription, "Settings.DiscordRichPresence.Description"),
                (LanguageTitleLabel, "Settings.Language.Title"),
                (LanguageDescriptionLabel, "Settings.Language.Description"),
                (NewsTitleLabel, "Settings.News.Title"),
                (NewsDescriptionLabel, "Settings.News.Description"),
                (UpdateLabel, "Update.UpdateLabel.Text"),
                (ChangelogLabel, "Update.ChangelogLabel.Text"),
                (UpdateButton, "Update.UpdateButton.Text"),
                (CancelUpdateButton, "Update.CancelUpdateButton.Text"));

            LaunchButton.Text = LanguageHandler.Get(
                SettingsManager.BackgroundMode ? "Home.LaunchButton.Listening" :
                SettingsManager.ProxyStarted ? "Home.LaunchButton.Running" : "Home.LaunchButton.Launch");

            if (SettingsManager.BackgroundMode)
                StatusLabel.Text = LanguageHandler.Get(SettingsManager.ProxyStarted
                    ? "Home.StatusLabel.ProxyEnabled"
                    : "Home.StatusLabel.ProxyDisabled");
            else
                StatusLabel.Text = "";

            // Context menu & combo box.
            var rarityNames = new Dictionary<ItemRarity, string>();
            foreach (ItemRarity rarity in Enum.GetValues(typeof(ItemRarity)))
            {
                string name = LanguageHandler.Get("Editor.Rarity." + rarity);
                rarityNames[rarity] = name;
                if (rarity != ItemRarity.None)
                    NodeRarityComboBox.Items[(int)rarity] = name;
            }

            CapeTreeView.SetContextMenuText(
                copy: LanguageHandler.Get("Editor.Operation.Copy"),
                cut: LanguageHandler.Get("Editor.Operation.Cut"),
                paste: LanguageHandler.Get("Editor.Operation.Paste"),
                rename: LanguageHandler.Get("Editor.Operation.Rename"),
                rarity: LanguageHandler.Get("Editor.Operation.Rarity"),
                delete: LanguageHandler.Get("Editor.Operation.Delete"),
                rarityNames: rarityNames);

            SetTooltips(
                (SaveMenuButton, "Editor.Operation.Save"),
                (ExportMenuButton, "Editor.Operation.Export"),
                (ImportMenuButton, "Editor.Operation.Import"),
                (AddCategoryButton, "Editor.Operation.AddCategory"),
                (CopyNodeButton, "Editor.Operation.Copy"),
                (CutNodeButton, "Editor.Operation.Cut"),
                (PasteNodeButton, "Editor.Operation.Paste"),
                (RenameNodeButton, "Editor.Operation.Rename"),
                (RemoveNodeButton, "Editor.Operation.Delete"),
                (ResetNodesButton, "Editor.Operation.Reset"),
                (MarkAllAsSeenButton, "Editor.Operation.MarkAsSeen"),
                (AutoAddNewNodesButton, "Editor.Setting.AutoAddCapes"),
                (ShowWarningDialogsButton, "Editor.Setting.ShowWarningDialogs"),
                (HdThumbnailsButton, "Editor.Setting.HdThumbnails"));

            ApplyEditorContextTooltips();

            if (DiscordRichPresence.IsInitialized())
                DiscordRichPresence.UpdatePresence();
        }

        private void SetEditorContext(string context)
        {
            editorContext = context;
            ApplyEditorContextTooltips();
        }

        private void CreateSkinCountLabel()
        {
            skinCountLabel = new Label
            {
                Name = "NodeSkinCountLabel",
                AutoSize = false,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(153, 153, 153),
                Font = new Font("Segoe UI", 10F),
                TextAlign = ContentAlignment.MiddleLeft,
                Anchor = NodeRarityComboBox.Anchor,
                Bounds = NodeRarityComboBox.Bounds,
                Visible = false
            };

            NodeRarityComboBox.Parent.Controls.Add(skinCountLabel);
        }

        private void ShowSkinCount(int? count)
        {
            if (skinCountLabel == null)
                return;

            bool show = editorContext == EditorContexts.SkinPack && count.HasValue && count.Value > 0;
            skinCountLabel.Visible = show;

            if (show)
                skinCountLabel.Text = count.Value + " " + LanguageHandler.Get("Editor.Skin.Text", count == 1 ? 1 : 0);
        }

        private void LayoutNodePreview(MenuDataset dataset)
        {
            if (capePreviewBounds == null)
            {
                // First bind happens before anything here has changed (designer layout).
                capePreviewBounds = ActiveNodePreview.Bounds;
                capeMultipleIconLocation = MultipleNodesIcon.Location;
            }

            Rectangle design = capePreviewBounds.Value;
            int width = (int)Math.Round(design.Height * dataset.PreviewWidthRatio);
            int centerX = design.Left + design.Width / 2;

            ActiveNodePreview.Bounds = new Rectangle(centerX - width / 2, design.Top, width, design.Height);
            ActiveNodePreview.ButtonImageSize = dataset.PreviewImageSize;

            int gap = capeMultipleIconLocation.X - design.Right;
            MultipleNodesIcon.Location = new Point(ActiveNodePreview.Right + gap, capeMultipleIconLocation.Y);
        }

        // Dataset (capes / skin packs) the menu editor is currently on.
        private MenuDataset Dataset => MenuDataset.For(editorContext);

        private IMenuDocument ActiveDocument
        {
            get { return editorContext == EditorContexts.SkinPack ? (IMenuDocument)skinPackDocument : capesDocument; }
            set
            {
                if (editorContext == EditorContexts.SkinPack)
                    skinPackDocument = (SkinPackDocument)value;
                else
                    capesDocument = (ImageDocument)value;
            }
        }

        private bool ActiveDirty
        {
            get { return editorContext == EditorContexts.SkinPack ? skinPacksDirty : capesDirty; }
            set
            {
                if (editorContext == EditorContexts.SkinPack)
                    skinPacksDirty = value;
                else
                    capesDirty = value;
            }
        }

        // Shows the active dataset's nodes in the shared tree, set up the way that dataset needs
        private void BindTree()
        {
            MenuDataset dataset = Dataset;
            IMenuDocument document = ActiveDocument;
            bool switching = treeContext != editorContext;

            dataset.ApplyTo(CapeTreeView);
            NodeRarityComboBox.Visible = dataset.UsesRarity;
            LayoutNodePreview(dataset);

            if (document != null)
            {
                dataset.PrepareForDisplay(document);
                CapeTreeView.LoadData(document.Categories);
            }

            treeContext = editorContext;

            if (switching)
                ResetEditorNodeInfoPanel();

            UpdateEditorButtonStates();
            UpdateNewBadges();
        }

        // Makes sure the Responses folder is there and current.
        private async Task<bool> PrepareResponsesAsync()
        {
            await launchManager.InternetCheck();

            bool online = launchManager.LatestResponsesVersion > 0;
            bool haveResponses = Dataset.HasLocalData;

            if (!online && !haveResponses)
            {
                StyledMessageBox.Show(this,
                    LanguageHandler.Get("Editor.NoInternet.Text"),
                    LanguageHandler.Get("Editor.NoInternet.Title"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning,
                    showCloseButton: true);
                return false;
            }

            if (online && (!haveResponses || launchManager.CheckResponsesUpdate()))
                using (StyledMessageBox.ShowBusy(this, LanguageHandler.Get("Editor.Fetching.Message")))
                    await launchManager.UpdateResponses();

            return true;
        }

        private void ApplyEditorContextTooltips()
        {
            bool cape = editorContext == "Cape";
            SetTooltips(
                (AddNodeButton, cape ? "Editor.Operation.AddCape" : "Editor.Operation.AddSkinPack"),
                (ShowNodeCountButton, cape ? "Editor.Setting.ShowTotalCapes" : "Editor.Setting.ShowTotalSkinPacks"),
                (ShowNodeIdsButton, cape ? "Editor.Setting.ShowCapeUUIDs" : "Editor.Setting.ShowSkinPackUUIDs"));
        }

        // Singular/plural name of the current editor type (cape(s)).
        private string NodeNoun(int count = 0, bool lower = true)
        {
            string noun = LanguageHandler.Get($"Editor.{editorContext}.Text", count == 1 ? 1 : 0);
            return lower ? noun.ToLower() : noun;
        }

        private async void CapesEditorButton_Click(object sender, EventArgs e)
        {
            var button = sender as Control;
            if (button != null) button.Enabled = false;

            try
            {
                SetEditorContext(EditorContexts.Cape);

                if (!await PrepareResponsesAsync())
                    return;

                bool customChanged = await SyncCapesWithRepairAsync();
                TabControl.SelectedTab = MenuEditorPage;
                LoadEditorMenuCapes(customChanged);
                UpdateNewBadges();
            }
            finally
            {
                if (button != null) button.Enabled = true;
            }
        }

        private async void SkinPacksEditorButton_Click(object sender, EventArgs e)
        {
            var button = sender as Control;
            if (button != null) button.Enabled = false;

            try
            {
                SetEditorContext(EditorContexts.SkinPack);

                if (!await PrepareResponsesAsync())
                    return;

                TabControl.SelectedTab = MenuEditorPage;
                LoadEditorMenuSkinPacks();
            }
            finally
            {
                if (button != null) button.Enabled = true;
            }
        }

        private void LoadEditorMenuSkinPacks(bool force = false)
        {
            if (skinPacksLoaded && !force)
            {
                if (treeContext != editorContext)
                    BindTree();

                return;
            }

            ResetEditorNodeInfoPanel();

            try
            {
                skinPackDocument = (SkinPackDocument)Dataset.LoadMenu(out bool fromCustomFile);
                BindTree();
                skinPacksDirty = false;
                skinPacksLoaded = true;
            }
            catch (Exception ex)
            {
                CosmosConsole.WriteLine($"Could not load Skin Packs: {ex.Message}");
            }
            finally
            {
                UpdateEditorButtonStates();
            }
        }

        private async Task<NodeSync.Result> SyncCapesAsync()
        {
            if (capesDocument != null && capesDirty)
            {
                CosmosConsole.WriteLine("Capes sync postponed: the editor has unsaved edits.");
                return new NodeSync.Result();
            }

            bool autoAdd = SettingsManager.EditorAutoAddNewNodes;
            bool counts = SettingsManager.EditorNodeCount;
            var result = await Task.Run(() =>
                NodeSync.Run(PathDefinitions.DefaultCapesFile, PathDefinitions.CustomCapesFile, PathDefinitions.CapesSyncStateFile, autoAdd, counts));

            foreach (var id in result.RefreshedThumbnailIds)
                ImageCache.Evict(id);

            if (result.Message != null)
                CosmosConsole.WriteLine(result.Message);

            syncState = NodeSyncState.Load(PathDefinitions.CapesSyncStateFile);
            return result;
        }

        private async Task<bool> SyncCapesWithRepairAsync()
        {
            var result = await SyncCapesAsync();
            bool customChanged = result.CustomFileChanged;

            if (result.DefaultsDamaged && !redownloadTried)
            {
                redownloadTried = true;
                CosmosConsole.WriteLine("Default Capes.json looks damaged, re-downloading responses.");
                await launchManager.UpdateResponses();

                result = await SyncCapesAsync();
                customChanged |= result.CustomFileChanged;
            }

            return customChanged;
        }

        private async Task SyncAndRefreshCapesAsync()
        {
            bool customChanged = await SyncCapesWithRepairAsync();
            if (customChanged && capesDocument != null)
                LoadEditorMenuCapes(force: true);

            UpdateNewBadges();
        }

        private void LoadEditorMenuCapes(bool force = false)
        {
            bool capesActive = editorContext == EditorContexts.Cape; // Can also run from a background sync while skin packs are being edited.

            if (SettingsManager.EditorCapesLoaded && !force)
            {
                if (capesActive && treeContext != editorContext)
                    BindTree();

                return;
            }

            if (capesActive)
                ResetEditorNodeInfoPanel();

            string activeFile = File.Exists(PathDefinitions.CustomCapesFile) ? PathDefinitions.CustomCapesFile : PathDefinitions.DefaultCapesFile;

            try
            {
                capesDocument = ImageDocument.LoadFromMarketplaceJson(File.ReadAllText(activeFile));
                bool? hasCounts = CapeMenuEditor.DetectItemCountInHeaders(capesDocument.Categories);
                CapeMenuEditor.ApplyHeaderTitleOverrides(capesDocument.Categories);
                syncState.ApplyNewFlags(capesDocument.Categories);

                if (capesActive)
                    BindTree();

                capesDirty = false;

                if (activeFile == PathDefinitions.CustomCapesFile && hasCounts.HasValue)
                    SetNodeCountSetting(hasCounts.Value);

                SettingsManager.EditorCapesLoaded = true;
            }
            catch (Exception ex)
            {
                CosmosConsole.WriteLine($"Could not load Capes: {ex.Message}");
            }
            finally
            {
                UpdateEditorButtonStates();
            }
        }



        private async void DownloadZipButton_Click(object sender, EventArgs e)
        {
            DownloadZipButton.Enabled = false;
            DownloadZipProgressLabel.Visible = true;

            try
            {
                var progress = new Progress<string>(status => DownloadZipProgressLabel.Text = status);
                await launchManager.UpdateResponses("https://github.com/Bedrock-Cosmos/Responses/archive/refs/heads/main.zip", true, progress);
                await SyncAndRefreshCapesAsync();
            }
            finally
            {
                DownloadZipButton.Enabled = true;
            }
        }

        private static void SetToggleColor(RoundButton button, bool on)
        {
            button.NormalBackColor = button.HoverBackColor = button.PressedBackColor = on ? EditorToggleOn : EditorToggleOff;
        }

        private void AutoAddNewNodesButton_Click(object sender, EventArgs e)
        {
            bool on = !SettingsManager.EditorAutoAddNewNodes;
            SettingsManager.EditorAutoAddNewNodes = on;
            SetToggleColor(AutoAddNewNodesButton, on);
        }

        private void ShowNodeCountButton_Click(object sender, EventArgs e)
        {
            SetNodeCountSetting(!SettingsManager.EditorNodeCount);
        }

        private void SetNodeCountSetting(bool enabled)
        {
            SettingsManager.EditorNodeCount = enabled;
            CapeTreeView.ShowItemCountInHeader = enabled;
            SetToggleColor(ShowNodeCountButton, enabled);
        }

        private void ShowWarningDialogsButton_Click(object sender, EventArgs e)
        {
            bool on = !SettingsManager.EditorWarningDialogs;
            SettingsManager.EditorWarningDialogs = on;
            SetToggleColor(ShowWarningDialogsButton, on);
        }

        private void HDThumbnailsButton_Click(object sender, EventArgs e)
        {
            bool on = !SettingsManager.EditorHdThumbnails;
            SettingsManager.EditorHdThumbnails = on;
            SetToggleColor(HdThumbnailsButton, on);

            ImageCache.SetHighQuality(on);
            CapeTreeView.Invalidate();
            _previewRequestId = null;
            UpdateNodePreview();
        }

        private void ShowNodeIdsButton_Click(object sender, EventArgs e)
        {
            bool on = !SettingsManager.EditorNodeIds;
            SettingsManager.EditorNodeIds = on;
            SetToggleColor(ShowNodeIdsButton, on);

            if (on) UpdateSelectedNodeUI();
            else NodeUuidLabel.Visible = false;
        }

        private void CapeTreeView_SelectionChanged(object sender, EventArgs e)
        {
            UpdateEditorButtonStates();
            EnableMenuItemToggle.Checked = false;
            UpdateSelectedNodeUI();
        }

        private void UpdateEditorButtonStates()
        {
            bool hasSelection = CapeTreeView.SelectedNodes.Count > 0;
            NodeToTopButton.Enabled = hasSelection;
            NodeUpButton.Enabled = hasSelection;
            NodeDownButton.Enabled = hasSelection;
            NodeToBottomButton.Enabled = hasSelection;

            CopyNodeButton.Enabled = CapeTreeView.CanCopy;
            CutNodeButton.Enabled = CapeTreeView.CanCut;
            PasteNodeButton.Enabled = CapeTreeView.CanPaste;
            RenameNodeButton.Enabled = CapeTreeView.CanRename;
            RemoveNodeButton.Enabled = CapeTreeView.CanDelete;
            AddCategoryButton.Enabled = Dataset.AllowsMultipleCategories;
        }

        private void ResetEditorNodeInfoPanel()
        {
            NodeNameLabel.Text = "";
            NodeUuidLabel.Text = "";
            NodeStatusLabel.Text = "";
            NodeRarityComboBox.Text = "-";
            ShowSkinCount(null);
            _previewRequestId = null;
            SetPreviewImage(null);
        }

        private void UpdateSelectedNodeUI()
        {
            if (CapeTreeView.SelectedNodes.Count <= 1)
            {
                switch (CapeTreeView.SelectedNodes.FirstOrDefault())
                {
                    case ImageItem item:
                        NodeNameLabel.Text = item.Title;
                        NodeUuidLabel.Text = item.Id;
                        NodeUuidLabel.Visible = SettingsManager.EditorNodeIds;
                        NodeRarityComboBox.Text = item.Rarity.ToString();
                        ShowSkinCount(skinPackDocument?.GetSkinCount(item));
                        break;

                    case ImageCategory category:
                        NodeNameLabel.Text = category.Name;
                        NodeUuidLabel.Visible = false;
                        NodeRarityComboBox.Text = "-";
                        ShowSkinCount(null);
                        break;

                    default: // Nothing selected.
                        NodeNameLabel.Text = string.Empty;
                        NodeUuidLabel.Visible = false;
                        NodeRarityComboBox.Text = "-";
                        ShowSkinCount(null);
                        break;
                }
                UpdateNodePreview();
                MultipleNodesIcon.Visible = false;
            }
            else
            {
                NodeNameLabel.Text = LanguageHandler.Format("Editor.Status.Multiselect", CapeTreeView.GetSelectedNodeCount(), NodeNoun());
                NodeRarityComboBox.Text = "-";
                ShowSkinCount(null);
                MultipleNodesIcon.Visible = true;
                NodeUuidLabel.Visible = false;
            }
        }

        private void UpdateNodePreview()
        {
            var item = CapeTreeView.SelectedItems.FirstOrDefault();

            if (item == null)
            {
                _previewRequestId = null;
                SetPreviewImage(null);
                return;
            }

            if (item.Id == _previewRequestId)
                return;

            _previewRequestId = item.Id;

            SetPreviewImage(ImageCache.TryGetCopy(item.Id)); // 64x thumbnail is used first if cached.
            ImageCache.RequestPreview(item.Id, item.ThumbnailUrl, OnPreviewLoaded, Dataset.ThumbnailDecodeScale);
        }

        // Background thread.
        private void OnPreviewLoaded(string id, Bitmap bitmap)
        {
            if (IsDisposed || !IsHandleCreated)
            {
                bitmap.Dispose();
                return;
            }

            try
            {
                BeginInvoke((Action)(() => ApplyPreview(id, bitmap)));
            }
            catch (InvalidOperationException)
            {
                bitmap.Dispose();
            }
        }

        // UI thread.
        private void ApplyPreview(string id, Bitmap bitmap)
        {
            if (IsDisposed || id != _previewRequestId)
            {
                bitmap.Dispose();
                return;
            }

            SetPreviewImage(bitmap);
        }

        private void SetPreviewImage(Image image)
        {
            var old = ActiveNodePreview.ButtonImage;
            ActiveNodePreview.ButtonImage = image;
            old?.Dispose();
        }

        private void EnableMenuItemToggle_Click(object sender, EventArgs e)
        {
            CapeTreeView.SetSelectedEnabled(EnableMenuItemToggle.Checked);
        }

        private void MarkAllAsSeenButton_Click(object sender, EventArgs e)
        {
            syncState.MarkAllSeen(PathDefinitions.CapesSyncStateFile);
            CapeTreeView.ClearNewMarkers();
            UpdateNewBadges();
        }

        private void UpdateNewBadges()
        {
            bool hasNew = syncState.HasUnseen;
            SettingsButton.ShowNewMarker = hasNew;
            bool capes = editorContext == EditorContexts.Cape; // New markers come from the capes sync only at the moment, will be updated.
            AddNodeButton.ShowNewMarker = capes && capesDocument != null && syncState.HasUnseenMissingFrom(capesDocument.Categories);
            CapeMenuEditorButton.ShowNewMarker = hasNew;
            MarkAllAsSeenButton.Visible = capes && hasNew;
        }

        private void NodeToTopButton_Click(object sender, EventArgs e) => CapeTreeView.MoveSelectedToTop();

        private void NodeUpButton_Click(object sender, EventArgs e) => CapeTreeView.MoveSelectedUp();

        private void NodeDownButton_Click(object sender, EventArgs e) => CapeTreeView.MoveSelectedDown();

        private void NodeToBottomButton_Click(object sender, EventArgs e) => CapeTreeView.MoveSelectedToBottom();

        private void AddCategoryButton_Click(object sender, EventArgs e)
        {
            if (!Dataset.AllowsMultipleCategories)
                return;

            CapeTreeView.AddCategory(name: "New Category");
        }

        private async void AddNodeButton_Click(object sender, EventArgs e)
        {
            MenuDataset dataset = Dataset;
            IMenuDocument document = ActiveDocument;
            if (document == null)
                return;

            IMenuDocument catalog;
            AddNodeButton.Enabled = false;

            try
            {
                catalog = await LoadCatalogAsync(dataset);
            }
            catch (Exception ex)
            {
                CosmosConsole.WriteLine($"Could not load the {dataset.Context} list: {ex.Message}");
                return;
            }
            finally
            {
                AddNodeButton.Enabled = true;
            }

            if (editorContext != dataset.Context)
                return; // Switched datasets while the list was loading.

            bool allowDuplicates = !CapeTreeView.GenerateNewIdOnCopy && CapeTreeView.AllowCopying;
            var available = document.GetMissingCategories(catalog, includeExisting: allowDuplicates);
            if (available.Count == 0)
            {
                NodeStatusLabel.Text = LanguageHandler.Format("Editor.Status.AddFull", LanguageHandler.Get($"Editor.{editorContext}.Text").ToLower());
                return;
            }

            if (dataset.UsesNewMarkers)
                syncState.ApplyNewFlags(available);

            using (var dialog = new AddItemsDialog(available, document.Categories, dataset))
            {
                dialog.NewMarker = dataset.UsesNewMarkers ? NewMarkerMode.UntilClicked : NewMarkerMode.Off;

                if (dataset.UsesNewMarkers)
                {
                    dialog.NewItemsSeen += items =>
                    {
                        syncState.MarkSeen(items, PathDefinitions.CapesSyncStateFile);
                        UpdateNewBadges();
                    };
                }

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                var added = document.AddItemsFrom(catalog, dialog.Placements);
                foreach (var item in added) item.IsNew = false;

                if (dataset.UsesNewMarkers)
                    syncState.MarkSeen(added, PathDefinitions.CapesSyncStateFile);

                BindTree();
                CapeTreeView.SelectNodes(added.Cast<object>());
                NodeStatusLabel.Text = LanguageHandler.Format("Editor.Status.AddedNodes", added.Count, NodeNoun(added.Count));
            }
        }

        // Everything the active editor dataset can add.
        private async Task<IMenuDocument> LoadCatalogAsync(MenuDataset dataset)
        {
            if (!dataset.CatalogIsSlow)
                return dataset.LoadCatalog();

            using (StyledMessageBox.ShowBusy(this, LanguageHandler.Get("Editor.Loading.Message")))
                return await Task.Run(() => dataset.LoadCatalog());
        }

        private void RemoveNodeButton_Click(object sender, EventArgs e)
        {
            CapeTreeView.RemoveSelectedNodes();
        }

        private void CapeTreeView_BeforeDelete(object sender, NodesCancelEventArgs e)
        {
            if (!SettingsManager.EditorWarningDialogs)
                return;

            int count = CapeTreeView.GetSelectedNodeCount();
            e.Cancel = !Confirm(
                LanguageHandler.Format("Editor.Delete.Text", count, NodeNoun(count)),
                LanguageHandler.Get("Editor.Delete.Title"));
        }

        private void CapeTreeView_AfterDelete(object sender, NodesEventArgs e)
        {
            NodeStatusLabel.Text = LanguageHandler.Format("Editor.Status.RemovedNodes", NodeNoun(0, lower: false));
        }

        // Yes/No warning dialog.
        private bool Confirm(string text, string title)
        {
            var yes = new StyledMessageBoxButton(LanguageHandler.Get("Editor.Dialog.Yes"));
            var no = new StyledMessageBoxButton(LanguageHandler.Get("Editor.Dialog.No"));

            var result = StyledMessageBox.Show(this, text, title, new[] { yes, no },
                MessageBoxIcon.Warning, showCloseButton: true);

            return result == yes;
        }

        private void ResetNodesButton_Click(object sender, EventArgs e)
        {
            var resetUi = new StyledMessageBoxButton(LanguageHandler.Get("Editor.ResetMenuUi.Title"));
            var resetJson = new StyledMessageBoxButton(LanguageHandler.Get("Editor.ResetJson.Title"));

            var result = StyledMessageBox.Show(this,
                LanguageHandler.Get("Editor.Reset.Text"),
                LanguageHandler.Get("Editor.Operation.Reset"),
                new[] { resetUi, resetJson },
                MessageBoxIcon.Question,
                showCloseButton: true);

            if (result == resetUi)
            {
                if (SettingsManager.EditorWarningDialogs &&
                    !Confirm(LanguageHandler.Get("Editor.ResetMenuUi.Text"), LanguageHandler.Get("Editor.ResetMenuUi.Title")))
                    return;

                ActiveDocument = Dataset.LoadDefaultMenu();
                BindTree();
                NodeStatusLabel.Text = LanguageHandler.Format("Editor.Status.ResetNodes", NodeNoun(0, lower: false));
            }
            else if (result == resetJson)
            {
                if (SettingsManager.EditorWarningDialogs &&
                    !Confirm(LanguageHandler.Get("Editor.ResetJson.Text"), LanguageHandler.Get("Editor.ResetJson.Title")))
                    return;

                File.Delete(Dataset.CustomFile);
                NodeStatusLabel.Text = LanguageHandler.Get("Editor.Status.ResetJson");
            }
        }

        private void RenameNodeButton_Click(object sender, EventArgs e)
        {
            CapeTreeView.BeginRename();
        }

        private void CapeTreeView_AfterRename(object sender, RenameEventArgs e)
        {
            UpdateSelectedNodeUI();
        }

        private void CopyNodeButton_Click(object sender, EventArgs e)
        {
            CapeTreeView.CopySelection();
            PasteNodeButton.Enabled = CapeTreeView.CanPaste;
        }

        private void CutNodeButton_Click(object sender, EventArgs e)
        {
            CapeTreeView.CutSelection();
            PasteNodeButton.Enabled = CapeTreeView.CanPaste;
        }

        private void PasteNodeButton_Click(object sender, EventArgs e)
        {
            CapeTreeView.Paste();
        }

        private void NodeRarityComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ItemRarity rarity = (ItemRarity)NodeRarityComboBox.SelectedIndex;

            if (rarity != 0) // Does not alter if set to nothing.
                CapeTreeView.SetSelectedRarity(rarity);
        }

        private string MenuJson()
        {
            return ActiveDocument.ToJson(CapeTreeView.ShowItemCountInHeader);
        }

        private void SaveMenuButton_Click(object sender, EventArgs e)
        {
            if (ActiveDocument == null)
            {
                NodeStatusLabel.Text = LanguageHandler.Get("Editor.Status.EmptySave");
                return;
            }

            Directory.CreateDirectory(PathDefinitions.CustomJsonsDirectory);
            File.WriteAllText(Dataset.CustomFile, MenuJson(), Encoding.UTF8);
            ActiveDirty = false;
            NodeStatusLabel.Text = LanguageHandler.Get("Editor.Status.SavedNodes");
        }

        private void ExportMenuButton_Click(object sender, EventArgs e)
        {
            if (ActiveDocument == null)
            {
                NodeStatusLabel.Text = LanguageHandler.Get("Editor.Status.EmptyExport");
                return;
            }

            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            using (var dialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                FileName = Path.Combine(userProfile, "Downloads", Dataset.ExportFileName),
                Title = LanguageHandler.Get("Editor.Export.PopUpTitle")
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                File.WriteAllText(dialog.FileName, MenuJson(), Encoding.UTF8);
                NodeStatusLabel.Text = LanguageHandler.Get("Editor.Status.ExportedNodes");
            }
        }

        private void ImportMenuButton_Click(object sender, EventArgs e)
        {
            string filePath;

            using (var dialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                Title = LanguageHandler.Get("Editor.Import.PopUpTitle"),
                CheckFileExists = true
                //AutoUpgradeEnabled = false // Force legacy file dialogue.
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                filePath = dialog.FileName;
            }

            var merge = new StyledMessageBoxButton(LanguageHandler.Get("Editor.Import.MergeButton"));
            var overwrite = new StyledMessageBoxButton(LanguageHandler.Get("Editor.Import.OverwriteButton"));

            var clicked = StyledMessageBox.Show(this,
                LanguageHandler.Get("Editor.Import.Text"),
                LanguageHandler.Get("Editor.Import.Title"),
                new[] { merge, overwrite },
                MessageBoxIcon.Question,
                showCloseButton: true);

            if (clicked == null)
                return;

            string jsonContent = File.ReadAllText(filePath);

            if (!JsonParser.LooksLikeJson(jsonContent))
                return;

            try
            {
                if (clicked == merge && ActiveDocument != null)
                {
                    ImageDocument.MergeResult result = ActiveDocument.MergeFromJson(jsonContent, !CapeTreeView.GenerateNewIdOnCopy);
                    BindTree();

                    if (SettingsManager.EditorWarningDialogs && result.HadDuplicates)
                    {
                        StyledMessageBox.Show(
                            this,
                            LanguageHandler.Format("Editor.DuplicateFound.Text", NodeNoun()),
                            LanguageHandler.Get("Editor.DuplicateFound.Title"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning,
                            showCloseButton: true);
                    }
                }
                else
                {
                    ActiveDocument = Dataset.ParseImport(jsonContent);
                    BindTree();
                }
            }
            catch (Exception ex)
            {
                CosmosConsole.WriteLine($"Could not import {Path.GetFileName(filePath)}: {ex.Message}");
                NodeStatusLabel.Text = LanguageHandler.Get("Editor.Status.ImportFailed");
                return;
            }

            NodeStatusLabel.Text = LanguageHandler.Get("Editor.Status.ImportedNodes");
        }

        private void NodeStatusLabel_TextChanged(object sender, EventArgs e)
        {
            NodeStatusLabel.Visible = true;
            EditorNodeStatusTimer.Start();
        }

        private void EditorNodeStatusTimer_Tick(object sender, EventArgs e)
        {
            NodeStatusLabel.Text = "";
            NodeStatusLabel.Visible = false;
            EditorNodeStatusTimer.Stop();
        }
    }
}