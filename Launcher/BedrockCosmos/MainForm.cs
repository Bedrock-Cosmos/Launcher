using AutoUpdaterDotNET;
using BedrockCosmos.App;
using BedrockCosmos.App.Launch;
using BedrockCosmos.App.MenuEditor;
using BedrockCosmos.App.UI;
using BedrockCosmos.Data;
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
// Bedrock Cosmos - Copyright (c) 2026 - 2027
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
        private static readonly Version NoVersion = new Version(0, 0, 0, 0);

        private CapeDocument capesDocument;
        private SkinPackDocument skinPackDocument;
        private LaunchManager launchManager;
        private static ProxyController controller;
        private Image launcherBackground;
        private Bitmap scaledBackground; // Used to scale the background properly in Tile mode.
        private readonly ThemeManager themes = new ThemeManager();
        private NodeSyncState capesSync = new NodeSyncState(); // Which capes / skin packs are new.
        private NodeSyncState skinPacksSync = new NodeSyncState();
        private string capesLoadedStamp = ""; // Stamp of the file each menu in memory was loaded from to tell when it changed on disk.
        private string skinPacksLoadedStamp = "";
        private FormWindowState lastWindowState = FormWindowState.Normal;
        private string _previewRequestId;
        private bool capesDirty;
        private bool skinPacksDirty;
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
            ApplyChristmasTheme();

            capesSync = NodeSyncState.Load(PathDefinitions.CapesSyncStateFile);
            skinPacksSync = NodeSyncState.Load(PathDefinitions.SkinPacksSyncStateFile);
            EditorTreeView.NewItemsSeen += items =>
            {
                SyncStateOf(treeContext).MarkSeen(items, MenuDataset.For(treeContext).SyncStateFile);
                UpdateNewBadges();
            };
            EditorTreeView.DataChanged += (s, e) =>
            {
                if (treeContext == EditorContexts.SkinPack)
                    skinPacksDirty = true;
                else
                    capesDirty = true;
            };
            EditorTreeView.OperationPerformed += message =>
                CosmosConsole.WriteLine($"{MenuDataset.For(treeContext).DisplayName} - {message}");
            UpdateNewBadges();

            TabControl.MakeTransparent();
            StyledDialogBox.TitleBarImage = AppIcon.BackgroundImage;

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
            t.AccentHover = Color.FromArgb(255, 170, 45);
            t.Border = slate;
            t.PanelInset = Color.FromArgb(8, 14, 26);
            t.InputBackground = slateDark;
            t.InputText = orange;
            t.DisabledText = Color.FromArgb(120, 85, 50);

            themes.ExcludeFromIconTint(AppIcon, LaunchButton, AboutButton);
            themes.Apply(this, t);
        }

        private void ApplyChristmasTheme()
        {
            var night = Color.FromArgb(22, 27, 41);
            var white = Color.FromArgb(255, 255, 255);
            var slate = Color.FromArgb(53, 61, 86);
            var slateDark = Color.FromArgb(36, 41, 56);
            var frost = Color.FromArgb(187, 205, 255);
            var blue = Color.FromArgb(77, 115, 183);

            var t = Theme.Dark.Clone();
            t.BackgroundDeep = t.Surface = t.ComboDivider = t.ComboDividerShadow = t.SwitchOff = night;
            t.Accent = t.ComboBorder = t.ComboArrow = t.DropdownHoverAccent = t.SwitchKnob = t.Text = t.ScrollThumb = (Color)(t.IconColor = white);
            t.AccentDark = frost;
            t.ButtonNormal = t.ButtonHover = t.DropdownHover = t.ButtonPressed = t.SwitchOn = slate;
            t.ScrollThumbHover = Color.FromArgb(200, 200, 200);
            t.Highlight = Theme.Dark.Accent;
            t.TextOnAccent = blue;
            t.TextOnSelection = night;
            t.TextOnWorking = white;
            t.DropdownHoverText = white;
            t.AccentHover = Color.FromArgb(222, 232, 255);
            t.Border = slate;
            t.Background = slateDark;
            t.PanelInset = slateDark;
            t.InputBackground = slateDark;
            t.InputText = white;
            t.DisabledText = Color.FromArgb(110, 122, 156);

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
            ApplyEditorSettingsUi();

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
                await SyncAndRefreshMenusAsync();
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

        private async void FixProxyHangButton_Click(object sender, EventArgs e)
        {
            if (SettingsManager.ProxyStarted)
                return;

            await Task.Run(() => controller.StartProxy());

            controller.Stop();
            CosmosConsole.WriteLine("Reset proxy.");
        }

        private void GetMissingTextsButton_Click(object sender, EventArgs e)
        {
            LanguageHandler.WriteMissingTranslationReport();
        }

        private void ResetResponseUpdatesButton_Click(object sender, EventArgs e)
        {
            File.WriteAllText(Path.Combine(PathDefinitions.MiscDirectory, "ResponsesVersion.txt"), "1");
            launchManager.SetCurrentVersions();
            CosmosConsole.WriteLine("Set responses version to 1.");
        }

        private void ResetNewsButton_Click(object sender, EventArgs e)
        {
            File.Delete(Path.Combine(PathDefinitions.MiscDirectory, "NewsHistory.json"));
            File.Delete(Path.Combine(PathDefinitions.CustomJsonsDirectory, "CurrentLoginAnnouncement.json"));
            File.Delete(Path.Combine(PathDefinitions.CustomJsonsDirectory, "News.json"));

            NewsManager.ResetNewsVariables();
            CosmosConsole.WriteLine("Reset news.");
        }

        private async void ClearSyncStatesButton_Click(object sender, EventArgs e)
        {
            try
            {
                File.Delete(PathDefinitions.CapesSyncStateFile);
                File.Delete(PathDefinitions.SkinPacksSyncStateFile);
            }
            catch (Exception ex)
            {
                CosmosConsole.WriteLine($"Could not clear editor sync states: {ex.Message}");
                return;
            }

            capesSync = new NodeSyncState();
            skinPacksSync = new NodeSyncState();
            EditorTreeView.ClearNewMarkers();
            UpdateNewBadges();
            await SyncAndRefreshMenusAsync();
            CosmosConsole.WriteLine($"Cleared editor sync states.");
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

            EditorTreeView.SetContextMenuText(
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
                (ShowWarningDialogsButton, "Editor.Setting.ShowWarningDialogs"),
                (HdThumbnailsButton, "Editor.Setting.HdThumbnails"),
                (PinSkinPacksToTopButton, "Editor.Setting.PinSkinPacks"),
                (ShowSkinPackAdsButton, "Editor.Setting.ShowSkinPackAds"),
                (ShowUnownedSkinPacksButton, "Editor.Setting.ShowUnownedSkinPacks"),
                (ShowMarketplacePassSkinPacksButton, "Editor.Setting.ShowMarketplaceSkinPacks"));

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

        // Settings of the dataset the editor is on.
        private EditorContextSettings Prefs => SettingsManager.EditorFor(editorContext);

        private NodeSyncState SyncStateOf(string context) => context == EditorContexts.SkinPack ? skinPacksSync : capesSync;

        private IMenuDocument DocumentOf(string context)
        {
            return context == EditorContexts.SkinPack ? (IMenuDocument)skinPackDocument : capesDocument;
        }

        private void SetDocument(string context, IMenuDocument document)
        {
            if (context == EditorContexts.SkinPack)
                skinPackDocument = (SkinPackDocument)document;
            else
                capesDocument = (CapeDocument)document;
        }

        private bool IsDirty(string context) => context == EditorContexts.SkinPack ? skinPacksDirty : capesDirty;

        private void SetDirty(string context, bool value)
        {
            if (context == EditorContexts.SkinPack)
                skinPacksDirty = value;
            else
                capesDirty = value;
        }

        private string LoadedStampOf(string context) => context == EditorContexts.SkinPack ? skinPacksLoadedStamp : capesLoadedStamp;

        private void SetLoadedStamp(string context, string stamp)
        {
            if (context == EditorContexts.SkinPack)
                skinPacksLoadedStamp = stamp;
            else
                capesLoadedStamp = stamp;
        }

        private static string FileStamp(string path)
        {
            var info = new FileInfo(path);
            return info.Exists ? info.LastWriteTimeUtc.Ticks + ":" + info.Length : ""; // "" if file doesn't exist.
        }

        private static string ActiveFileOf(MenuDataset dataset)
        {
            return File.Exists(dataset.CustomFile) ? dataset.CustomFile : dataset.DefaultFile; // Saved vs. default editor file.
        }

        private NodeSyncState ActiveSync => SyncStateOf(editorContext);

        private IMenuDocument ActiveDocument
        {
            get { return DocumentOf(editorContext); }
            set { SetDocument(editorContext, value); }
        }

        private bool ActiveDirty
        {
            get { return IsDirty(editorContext); }
            set { SetDirty(editorContext, value); }
        }

        private void ApplyEditorSettingsUi()
        {
            var prefs = Prefs;
            SetToggleColor(AutoAddNewNodesButton, prefs.AutoAddNew);
            SetToggleColor(ShowNodeCountButton, prefs.NodeCount);
            SetToggleColor(ShowWarningDialogsButton, prefs.WarningDialogs);
            SetToggleColor(HdThumbnailsButton, prefs.HdThumbnails);
            SetToggleColor(ShowNodeIdsButton, prefs.NodeIds);
            SetToggleColor(PinSkinPacksToTopButton, SettingsManager.PinSkinPacks);
            SetToggleColor(ShowSkinPackAdsButton, SettingsManager.ShowSkinPackAds);
            SetToggleColor(ShowUnownedSkinPacksButton, SettingsManager.ShowUnownedSkinPacks);
            SetToggleColor(ShowMarketplacePassSkinPacksButton, SettingsManager.ShowMarketplacePassSkinPacks);
            EditorTreeView.ShowItemCountInHeader = prefs.NodeCount;
            ImageCache.SetHighQuality(prefs.HdThumbnails);
        }

        // Shows the active dataset's nodes in the shared tree, set up the way that dataset needs.
        private void BindTree()
        {
            MenuDataset dataset = Dataset;
            IMenuDocument document = ActiveDocument;
            bool switching = treeContext != editorContext;

            ApplyEditorSettingsUi();
            dataset.ApplyTo(EditorTreeView);
            NodeRarityComboBox.Visible = dataset.UsesRarity;
            LayoutNodePreview(dataset);

            if (document != null)
            {
                dataset.PrepareForDisplay(document);
                EditorTreeView.LoadData(document.Categories);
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
                StyledDialogBox.Show(this,
                    LanguageHandler.Get("Editor.NoInternet.Text"),
                    LanguageHandler.Get("Editor.NoInternet.Title"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning,
                    showCloseButton: true);
                return false;
            }

            if (online && (!haveResponses || launchManager.CheckResponsesUpdate()))
                using (StyledDialogBox.ShowBusy(this, LanguageHandler.Get("Editor.Fetching.Message")))
                    await launchManager.UpdateResponses();

            return true;
        }

        private void ApplyEditorContextTooltips()
        {
            bool cape = editorContext == "Cape";
            SetTooltips(
                (AddNodeButton, cape ? "Editor.Operation.AddCape" : "Editor.Operation.AddSkinPack"),
                (AutoAddNewNodesButton, cape ? "Editor.Setting.AutoAddCapes" : "Editor.Setting.AutoAddSkinPacks"),
                (ShowNodeCountButton, cape ? "Editor.Setting.ShowTotalCapes" : "Editor.Setting.ShowTotalSkinPacks"),
                (ShowNodeIdsButton, cape ? "Editor.Setting.ShowCapeUUIDs" : "Editor.Setting.ShowSkinPackUUIDs"));
        }

        // Singular/plural name of the current editor type (cape(s)).
        private string NodeNoun(int count = 0, bool lower = true)
        {
            string noun = LanguageHandler.Get($"Editor.{editorContext}.Text", count == 1 ? 1 : 0);
            return lower ? noun.ToLower() : noun;
        }

        private void CapesEditorButton_Click(object sender, EventArgs e) => OpenEditor(sender, EditorContexts.Cape);

        private void SkinPacksEditorButton_Click(object sender, EventArgs e) => OpenEditor(sender, EditorContexts.SkinPack);

        private async void OpenEditor(object sender, string context)
        {
            var button = sender as Control;
            if (button != null) button.Enabled = false;
            bool isSkinPackContext = context == EditorContexts.SkinPack;

            try
            {
                SetEditorContext(context);

                if (!await PrepareResponsesAsync())
                    return;

                await SyncMenuWithRepairAsync(Dataset, force: false);
                TabControl.SelectedTab = MenuEditorPage;
                LoadEditorMenu(Dataset);
                UpdateNewBadges();

                PinSkinPacksToTopButton.Visible = isSkinPackContext;
                ShowSkinPackAdsButton.Visible = isSkinPackContext;
                ShowUnownedSkinPacksButton.Visible = isSkinPackContext;
                ShowMarketplacePassSkinPacksButton.Visible = isSkinPackContext;
            }
            finally
            {
                if (button != null) button.Enabled = true;
            }

            CosmosConsole.WriteLine("Opened Menu Editor. Updated editor context to " + (isSkinPackContext ? $"{EditorContexts.SkinPack}." : $"{EditorContexts.Cape}."));
        }

        // Updates dataset's saved menu from its default file (does nothing if unsaved edits).
        private async Task<NodeSync.Result> SyncMenuAsync(MenuDataset dataset, bool force)
        {
            if (DocumentOf(dataset.Context) != null && IsDirty(dataset.Context))
            {
                CosmosConsole.WriteLine($"{dataset.DisplayName} sync postponed: the editor has unsaved edits.");
                return new NodeSync.Result();
            }

            bool autoAdd = dataset.Settings.AutoAddNew;
            bool counts = dataset.Settings.NodeCount;
            var result = await Task.Run(() => NodeSync.Run(dataset, autoAdd, counts, force));

            foreach (var id in result.RefreshedThumbnailIds)
                ImageCache.Evict(id);

            if (result.Message != null)
                CosmosConsole.WriteLine(result.Message);

            if (dataset.Context == EditorContexts.SkinPack)
                skinPacksSync = NodeSyncState.Load(dataset.SyncStateFile);
            else
                capesSync = NodeSyncState.Load(dataset.SyncStateFile);

            return result;
        }

        private async Task SyncMenuWithRepairAsync(MenuDataset dataset, bool force)
        {
            var result = await SyncMenuAsync(dataset, force);

            // A forced (dev zip) update is deliberate, so a "damaged" default isn't replaced with the release version.
            if (result.DefaultsDamaged && !redownloadTried && !force)
            {
                redownloadTried = true;
                CosmosConsole.WriteLine($"Default {dataset.DisplayName} file looks damaged, re-downloading responses.");
                await launchManager.UpdateResponses();

                await SyncMenuAsync(dataset, force);
            }
        }

        // Syncs both menus (after responses updates) and reloads any menu in memory whose file changed.
        private async Task SyncAndRefreshMenusAsync(bool force = false)
        {
            foreach (var dataset in MenuDataset.All)
            {
                await SyncMenuWithRepairAsync(dataset, force);

                if (DocumentOf(dataset.Context) != null)
                    LoadEditorMenu(dataset);
            }

            UpdateNewBadges();
        }

        // Loads a dataset's menu into memory, and into the tree if its editor is the one open. Already loaded menu is kept unless changed on disk.
        private void LoadEditorMenu(MenuDataset dataset, bool force = false)
        {
            string context = dataset.Context;
            bool active = editorContext == context; // Can run from a background sync while other editor is open.
            string file = ActiveFileOf(dataset);

            bool reload = force
                || DocumentOf(context) == null
                || (!IsDirty(context) && FileStamp(file) != LoadedStampOf(context));

            if (!reload)
            {
                if (active && treeContext != editorContext)
                    BindTree(); // When coming back from the other editor, document is still in memory with its edits.

                return;
            }

            if (active)
                ResetEditorNodeInfoPanel();

            try
            {
                IMenuDocument document = dataset.ParseFile(file);
                bool? hasCounts = dataset.DetectItemCountInHeaders(document);
                dataset.PrepareForDisplay(document);
                SyncStateOf(context).ApplyNewFlags(document.Categories);

                SetDocument(context, document);
                SetDirty(context, false);
                SetLoadedStamp(context, FileStamp(file));

                // A saved file's header counts decide the "show count" setting.
                if (file == dataset.CustomFile && hasCounts.HasValue)
                    dataset.Settings.NodeCount = hasCounts.Value;

                if (active)
                    BindTree();
            }
            catch (Exception ex)
            {
                CosmosConsole.WriteLine($"Could not load {dataset.DisplayName}: {ex.Message}");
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
                await SyncAndRefreshMenusAsync(force: true);
            }
            finally
            {
                DownloadZipButton.Enabled = true;
            }
        }

        // For logs due to actions in menu editor (to separate contexts).
        private void LogEditor(string message) => CosmosConsole.WriteLine($"{Dataset.DisplayName} - {message}");

        private void LogEditorToggle(string setting, bool on) => CosmosConsole.WriteLine($"{setting} ({Dataset.DisplayName}) {(on ? "enabled" : "disabled")}.");

        private static void SetToggleColor(RoundButton button, bool on)
        {
            button.NormalBackColor = button.HoverBackColor = button.PressedBackColor = on ? ThemeManager.Active.HighlightColor : ThemeManager.Active.ButtonNormal;
        }

        private void AutoAddNewNodesButton_Click(object sender, EventArgs e)
        {
            bool on = !Prefs.AutoAddNew;
            Prefs.AutoAddNew = on;
            SetToggleColor(AutoAddNewNodesButton, on);
            LogEditorToggle("Auto Add New Nodes", on);
        }

        private void ShowNodeCountButton_Click(object sender, EventArgs e)
        {
            SetNodeCountSetting(!Prefs.NodeCount);
        }

        private void SetNodeCountSetting(bool enabled)
        {
            Prefs.NodeCount = enabled;
            EditorTreeView.ShowItemCountInHeader = enabled;
            SetToggleColor(ShowNodeCountButton, enabled);
            LogEditorToggle("Show Node Count", enabled);
        }

        private void ShowWarningDialogsButton_Click(object sender, EventArgs e)
        {
            bool on = !Prefs.WarningDialogs;
            Prefs.WarningDialogs = on;
            SetToggleColor(ShowWarningDialogsButton, on);
            LogEditorToggle("Show Warning Dialogs", on);
        }

        private void HDThumbnailsButton_Click(object sender, EventArgs e)
        {
            bool on = !Prefs.HdThumbnails;
            Prefs.HdThumbnails = on;
            SetToggleColor(HdThumbnailsButton, on);
            LogEditorToggle("HD Thumbnails", on);

            ImageCache.SetHighQuality(on);
            EditorTreeView.Invalidate();
            _previewRequestId = null;
            UpdateNodePreview();
        }

        private void ShowNodeIdsButton_Click(object sender, EventArgs e)
        {
            bool on = !Prefs.NodeIds;
            Prefs.NodeIds = on;
            SetToggleColor(ShowNodeIdsButton, on);
            LogEditorToggle("Show Node IDs", on);

            if (on) UpdateSelectedNodeUI();
            else NodeUuidLabel.Visible = false;
        }

        private void PinSkinPacksToTopButton_Click(object sender, EventArgs e)
        {
            bool on = !SettingsManager.PinSkinPacks;
            SettingsManager.PinSkinPacks = on;
            SetToggleColor(PinSkinPacksToTopButton, on);
            CosmosConsole.WriteLine(on ? "Pin Skin Packs To Top enabled." : "Pin Skin Packs To Top disabled.");
        }

        private void ShowSkinPackAdsButton_Click(object sender, EventArgs e)
        {
            bool on = !SettingsManager.ShowSkinPackAds;
            SettingsManager.ShowSkinPackAds = on;
            SetToggleColor(ShowSkinPackAdsButton, on);
            CosmosConsole.WriteLine(on ? "Show Skin Pack Ads enabled." : "Show Skin Pack Ads disabled.");
        }

        private void ShowUnownedSkinPacksButton_Click(object sender, EventArgs e)
        {
            bool on = !SettingsManager.ShowUnownedSkinPacks;
            SettingsManager.ShowUnownedSkinPacks = on;
            SetToggleColor(ShowUnownedSkinPacksButton, on);
            CosmosConsole.WriteLine(on ? "Show Unowned Skin Packs enabled." : "Show Unowned Skin Packs disabled.");
        }

        private void ShowMarketplacePassSkinPacksButton_Click(object sender, EventArgs e)
        {
            bool on = !SettingsManager.ShowMarketplacePassSkinPacks;
            SettingsManager.ShowMarketplacePassSkinPacks = on;
            SetToggleColor(ShowMarketplacePassSkinPacksButton, on);
            CosmosConsole.WriteLine(on ? "Show Marketplace Pass Skin Packs enabled." : "Show Marketplace Pass Skin Packs disabled.");
        }

        private void CapeTreeView_SelectionChanged(object sender, EventArgs e)
        {
            UpdateEditorButtonStates();
            EnableMenuItemToggle.Checked = false;
            UpdateSelectedNodeUI();
        }

        private void UpdateEditorButtonStates()
        {
            bool hasSelection = EditorTreeView.SelectedNodes.Count > 0;
            NodeToTopButton.Enabled = hasSelection;
            NodeUpButton.Enabled = hasSelection;
            NodeDownButton.Enabled = hasSelection;
            NodeToBottomButton.Enabled = hasSelection;

            CopyNodeButton.Enabled = EditorTreeView.CanCopy;
            CutNodeButton.Enabled = EditorTreeView.CanCut;
            PasteNodeButton.Enabled = EditorTreeView.CanPaste;
            RenameNodeButton.Enabled = EditorTreeView.CanRename;
            RemoveNodeButton.Enabled = EditorTreeView.CanDelete;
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
            if (EditorTreeView.SelectedNodes.Count <= 1)
            {
                switch (EditorTreeView.SelectedNodes.FirstOrDefault())
                {
                    case EditorNode item:
                        NodeNameLabel.Text = item.Title;
                        NodeUuidLabel.Text = item.Id;
                        NodeUuidLabel.Visible = Prefs.NodeIds;
                        NodeRarityComboBox.Text = item.Rarity.ToString();
                        ShowSkinCount(skinPackDocument?.GetSkinCount(item));
                        break;

                    case EditorCategory category:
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
                NodeNameLabel.Text = LanguageHandler.Format("Editor.Status.Multiselect", EditorTreeView.GetSelectedNodeCount(), NodeNoun());
                NodeRarityComboBox.Text = "-";
                ShowSkinCount(null);
                MultipleNodesIcon.Visible = true;
                NodeUuidLabel.Visible = false;
            }
        }

        private void UpdateNodePreview()
        {
            var item = EditorTreeView.SelectedItems.FirstOrDefault();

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
            EditorTreeView.SetSelectedEnabled(EnableMenuItemToggle.Checked);
        }

        private void MarkAllAsSeenButton_Click(object sender, EventArgs e)
        {
            ActiveSync.MarkAllSeen(Dataset.SyncStateFile);
            EditorTreeView.ClearNewMarkers();
            LogEditor("Marked all nodes as read.");
            UpdateNewBadges();
        }

        private void UpdateNewBadges()
        {
            bool capesNew = capesSync.HasUnseen;
            bool skinPacksNew = skinPacksSync.HasUnseen;

            SettingsButton.ShowNewMarker = capesNew || skinPacksNew;
            CapeMenuEditorButton.ShowNewMarker = capesNew;
            SkinPackMenuEditorButton.ShowNewMarker = skinPacksNew;

            var document = ActiveDocument;
            AddNodeButton.ShowNewMarker = document != null && ActiveSync.HasUnseenMissingFrom(document.Categories);
            MarkAllAsSeenButton.Visible = ActiveSync.HasUnseen;
        }

        private void NodeToTopButton_Click(object sender, EventArgs e) => EditorTreeView.MoveSelectedToTop();

        private void NodeUpButton_Click(object sender, EventArgs e) => EditorTreeView.MoveSelectedUp();

        private void NodeDownButton_Click(object sender, EventArgs e) => EditorTreeView.MoveSelectedDown();

        private void NodeToBottomButton_Click(object sender, EventArgs e) => EditorTreeView.MoveSelectedToBottom();

        private void AddCategoryButton_Click(object sender, EventArgs e)
        {
            if (!Dataset.AllowsMultipleCategories)
                return;

            EditorTreeView.AddCategory(name: "New Category");
        }

        private void AddNodeButton_Click(object sender, EventArgs e)
        {
            MenuDataset dataset = Dataset;
            IMenuDocument document = ActiveDocument;
            if (document == null)
                return;

            IMenuDocument catalog;

            try
            {
                catalog = dataset.LoadCatalog();
            }
            catch (Exception ex)
            {
                CosmosConsole.WriteLine($"Could not load the {dataset.DisplayName} list: {ex.Message}");
                return;
            }

            bool allowDuplicates = !EditorTreeView.GenerateNewIdOnCopy && EditorTreeView.AllowCopying;
            var available = document.GetMissingCategories(catalog, includeExisting: allowDuplicates);
            if (available.Count == 0)
            {
                NodeStatusLabel.Text = LanguageHandler.Format("Editor.Status.AddFull", LanguageHandler.Get($"Editor.{editorContext}.Text").ToLower());
                return;
            }

            NodeSyncState sync = ActiveSync;
            sync.ApplyNewFlags(available);

            using (var dialog = new AddItemsDialogBox(available, document.Categories, dataset))
            {
                dialog.NewMarker = NewMarkerMode.UntilClicked;
                dialog.NewItemsSeen += items =>
                {
                    sync.MarkSeen(items, dataset.SyncStateFile);
                    UpdateNewBadges();
                };

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                var existing = new HashSet<EditorCategory>(document.Categories);
                var added = document.AddItemsFrom(catalog, dialog.Placements);
                LogAddedNodes(document, existing, added);
                foreach (var item in added) item.IsNew = false;

                sync.MarkSeen(added, dataset.SyncStateFile);

                if (added.Count > 0)
                    ActiveDirty = true; // Not a tree edit, but is an unsaved change.

                BindTree();
                EditorTreeView.SelectNodes(added.Cast<object>());
                NodeStatusLabel.Text = LanguageHandler.Format("Editor.Status.AddedNodes", added.Count, NodeNoun(added.Count));
            }
        }

        private void LogAddedNodes(IMenuDocument document, HashSet<EditorCategory> existing, IEnumerable<EditorNode> added)
        {
            var categories = document.Categories.ToList();

            for (int c = 0; c < categories.Count; c++)
                if (!existing.Contains(categories[c]))
                    LogEditor($"Added category '{categories[c].Name}' at position {c + 1} of {categories.Count}.");

            foreach (var item in added)
            {
                var category = categories.FirstOrDefault(c => c.Items.Contains(item));
                if (category != null)
                    LogEditor($"Added node '{item.Title}' to category '{category.Name}' at position {category.Items.IndexOf(item) + 1} of {category.Items.Count}.");
            }
        }

        private void RemoveNodeButton_Click(object sender, EventArgs e)
        {
            EditorTreeView.RemoveSelectedNodes();
        }

        private void CapeTreeView_BeforeDelete(object sender, NodesCancelEventArgs e)
        {
            if (!Prefs.WarningDialogs)
                return;

            int count = EditorTreeView.GetSelectedNodeCount();
            e.Cancel = !Confirm(
                LanguageHandler.Format("Editor.Delete.Text", count, NodeNoun(count)),
                LanguageHandler.Get("Editor.Operation.Delete"));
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

            var result = StyledDialogBox.Show(this, text, title, new[] { yes, no },
                MessageBoxIcon.Warning, showCloseButton: true);

            return result == yes;
        }

        private void ResetNodesButton_Click(object sender, EventArgs e)
        {
            var resetUi = new StyledMessageBoxButton(LanguageHandler.Get("Editor.ResetMenuUi.Title"));
            var resetJson = new StyledMessageBoxButton(LanguageHandler.Get("Editor.ResetJson.Title"));

            var result = StyledDialogBox.Show(this,
                LanguageHandler.Get("Editor.Reset.Text"),
                LanguageHandler.Get("Editor.Operation.Reset"),
                new[] { resetUi, resetJson },
                MessageBoxIcon.Question,
                showCloseButton: true);

            if (result == resetUi)
            {
                if (Prefs.WarningDialogs &&
                    !Confirm(LanguageHandler.Get("Editor.ResetMenuUi.Text"), LanguageHandler.Get("Editor.ResetMenuUi.Title")))
                    return;

                try
                {
                    ActiveDocument = Dataset.LoadDefaultMenu();
                }
                catch (Exception ex)
                {
                    CosmosConsole.WriteLine($"Could not reset the {Dataset.DisplayName} menu: {ex.Message}");
                    return;
                }

                ActiveDirty = true; // Differs from what is saved until saved.
                ActiveSync.ApplyNewFlags(ActiveDocument.Categories);
                BindTree();
                LogEditor("Reset the menu UI to default (not saved yet).");
                NodeStatusLabel.Text = LanguageHandler.Format("Editor.Status.ResetNodes", NodeNoun(0, lower: false));
            }
            else if (result == resetJson)
            {
                if (Prefs.WarningDialogs &&
                    !Confirm(LanguageHandler.Get("Editor.ResetJson.Text"), LanguageHandler.Get("Editor.ResetJson.Title")))
                    return;

                File.Delete(Dataset.CustomFile);
                LogEditor($"Reset the JSON: removed the custom file at {Dataset.CustomFile}.");
                SetLoadedStamp(editorContext, FileStamp(ActiveFileOf(Dataset))); // Menu in memory stays as is, it isn't a "changed file" to reload.
                NodeStatusLabel.Text = LanguageHandler.Get("Editor.Status.ResetJson");
            }

            UpdateSelectedNodeUI();
        }

        private void RenameNodeButton_Click(object sender, EventArgs e)
        {
            EditorTreeView.BeginRename();
        }

        private void CapeTreeView_AfterRename(object sender, RenameEventArgs e)
        {
            UpdateSelectedNodeUI();
        }

        private void CopyNodeButton_Click(object sender, EventArgs e)
        {
            EditorTreeView.CopySelection();
            PasteNodeButton.Enabled = EditorTreeView.CanPaste;
        }

        private void CutNodeButton_Click(object sender, EventArgs e)
        {
            EditorTreeView.CutSelection();
            PasteNodeButton.Enabled = EditorTreeView.CanPaste;
        }

        private void PasteNodeButton_Click(object sender, EventArgs e)
        {
            EditorTreeView.Paste();
        }

        private void NodeRarityComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ItemRarity rarity = (ItemRarity)NodeRarityComboBox.SelectedIndex;

            if (rarity != 0) // Does not alter if set to nothing.
                EditorTreeView.SetSelectedRarity(rarity);
        }

        private string MenuJson()
        {
            return ActiveDocument.ToJson(EditorTreeView.ShowItemCountInHeader);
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
            SetLoadedStamp(editorContext, FileStamp(Dataset.CustomFile));
            ActiveDirty = false;
            LogEditor($"Saved menu to {Dataset.CustomFile}.");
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
                LogEditor($"Exported menu to {dialog.FileName}.");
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

            var clicked = StyledDialogBox.Show(this,
                LanguageHandler.Get("Editor.Import.Text"),
                LanguageHandler.Get("Editor.Import.Title"),
                new[] { merge, overwrite },
                MessageBoxIcon.Question,
                showCloseButton: true);

            if (clicked == null)
                return;

            string jsonContent = File.ReadAllText(filePath);

            if (!JsonParser.LooksLikeJson(jsonContent))
            {
                LogEditor($"Could not import {filePath}, does not look like JSON.");
                return;
            }

            bool merged = clicked == merge && ActiveDocument != null;

            try
            {
                if (merged)
                {
                    CapeDocument.MergeResult result = ActiveDocument.MergeFromJson(jsonContent, !EditorTreeView.GenerateNewIdOnCopy);
                    RefreshFromCatalog(ActiveDocument);
                    ActiveSync.ApplyNewFlags(ActiveDocument.Categories);
                    ActiveDirty = true;
                    BindTree();

                    if (Prefs.WarningDialogs && result.HadDuplicates)
                    {
                        StyledDialogBox.Show(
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
                    RefreshFromCatalog(ActiveDocument);
                    ActiveDirty = true;
                    BindTree();
                }
            }
            catch (Exception ex)
            {
                CosmosConsole.WriteLine($"Could not import {Path.GetFileName(filePath)}: {ex.Message}");
                NodeStatusLabel.Text = LanguageHandler.Get("Editor.Status.ImportFailed");
                return;
            }

            LogEditor($"Imported {filePath} ({(merged ? "merged into" : "overwrote")} the current menu).");
            NodeStatusLabel.Text = LanguageHandler.Get("Editor.Status.ImportedNodes");
        }

        // Updates nodes to their current data (e.x. importing json with old data).
        private void RefreshFromCatalog(IMenuDocument document)
        {
            try
            {
                var changedThumbnails = new List<string>();
                int refreshed = document.RefreshItemsFrom(Dataset.LoadCatalog(), changedThumbnails);

                foreach (string id in changedThumbnails)
                    ImageCache.Evict(id);

                if (refreshed > 0)
                    CosmosConsole.WriteLine($"Import: updated {refreshed} {NodeNoun(refreshed)} to their current data.");
            }
            catch (Exception ex)
            {
                CosmosConsole.WriteLine($"Import: couldn't update imported nodes to current data: {ex.Message}");
            }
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