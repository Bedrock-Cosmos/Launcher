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
        private ImageDocument capesDocument;
        private LaunchManager launchManager;
        private static ProxyController controller;
        private Image launcherBackground;
        private readonly ThemeManager themes = new ThemeManager();
        private NodeSyncState syncState = new NodeSyncState();
        private bool capesDirty;
        private bool redownloadTried;
        public string editorContext = "Cape";

        private static string DefaultCapesPath => Path.Combine(PathDefinitions.ResponsesDirectory, @"MainPages\Capes.json");
        private static string CustomCapesPath => Path.Combine(PathDefinitions.CustomJsonsDirectory, "Capes.json");
        private static string CapesSyncStatePath => PathDefinitions.MiscDirectory + "CapesSyncState.json";

        // For window movement
        bool drag = false;
        Point startPoint = new Point(0, 0);

        public MainForm()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            InitializeComponent();
            //ApplyHalloweenTheme();

            syncState = NodeSyncState.Load(CapesSyncStatePath);
            CapeTreeView.NewItemsSeen += items => { syncState.MarkSeen(items, CapesSyncStatePath); UpdateNewBadges(); };
            CapeTreeView.DataChanged += (s, e) => capesDirty = true;
            UpdateNewBadges();

            TabControl.MakeTransparent();
            StyledMessageBox.TitleBarImage = AppIcon.BackgroundImage;

            if (File.Exists(PathDefinitions.AppDirectory + @"Background.png"))
                GetLauncherBackground(PathDefinitions.AppDirectory + @"Background.png");

            if (!Directory.Exists(PathDefinitions.CosmosAppData))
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

        private FormWindowState lastWindowState = FormWindowState.Normal;

        private void GetLauncherBackground(string imagePath)
        {
            launcherBackground = Image.FromFile(imagePath);
        }

        // Used to scale the background properly in Tile mode
        private Bitmap scaledBackground;

        private void RebuildScaledBackground()
        {
            scaledBackground?.Dispose();
            scaledBackground = null;

            if (launcherBackground == null || ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;

            scaledBackground = new Bitmap(ClientSize.Width, ClientSize.Height,
                System.Drawing.Imaging.PixelFormat.Format32bppPArgb); // PArgb is the fastest format to blit.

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
            DateTime todaysDate = DateTime.Today;
            if (todaysDate.Month == 10 && todaysDate.Day == 31)
                StatusLabel.Text = "Happy Halloween!";
            else if (todaysDate.Month == 12 && todaysDate.Day == 25)
                StatusLabel.Text = "Merry Christmas!";
        }

        private void ApplyHalloweenTheme()
        {
            var t = Theme.Dark.Clone();
            t.Background = Color.FromArgb(0, 6, 16);
            t.BackgroundDeep = Color.FromArgb(0, 6, 16);
            t.Surface = Color.FromArgb(0, 6, 16);
            t.Accent = Color.FromArgb(244, 148, 15);
            t.AccentDark = Color.FromArgb(224, 79, 0);
            t.ComboBorder = Color.FromArgb(244, 148, 15);
            t.ComboArrow = Color.FromArgb(244, 148, 15);
            t.ComboDivider = Color.FromArgb(0, 6, 16);
            t.ComboDividerShadow = Color.FromArgb(0, 6, 16);
            t.ButtonNormal = Color.FromArgb(50, 56, 66);
            t.ButtonHover = Color.FromArgb(50, 56, 66);
            t.ButtonPressed = Color.FromArgb(50, 56, 66);
            t.DropdownHover = Color.FromArgb(50, 56, 66);
            t.DropdownHoverText = Color.FromArgb(245, 190, 120);
            t.DropdownHoverAccent = Color.FromArgb(244, 148, 15);
            t.ButtonPressed = Color.FromArgb(50, 56, 66);
            t.SwitchOff = Color.FromArgb(30, 36, 46);
            t.SwitchOn = Color.FromArgb(50, 56, 66);
            t.SwitchKnob = Color.FromArgb(244, 148, 15);
            t.ScrollThumb = Color.FromArgb(30, 36, 46);
            t.ScrollThumbHover = Color.FromArgb(50, 56, 66);
            t.Text = Color.FromArgb(244, 148, 15);
            t.IconColor = Color.FromArgb(244, 148, 15);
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
                    HandleBcPackFile(arg);
                else if (arg.EndsWith(".bcpersona", StringComparison.OrdinalIgnoreCase))
                    HandleBcPersonaFile(arg);
            }
        }

        private void HandleUri(string uri)
        {
            // For bedrockcosmos:// URIs
            string handledUri = UriHandler.Handle(uri);
            if (!SettingsManager.ProxyStarted && !SettingsManager.BackgroundMode)
            {
                LaunchButton.Enabled = false;
                BackgroundModeSwitch.Enabled = false;
                StatusLabel.Text = "";

                CosmosConsole.WriteLine("Starting proxy...");
                LaunchButton.Text = LanguageHandler.Get("Home.LaunchButton.Entering");
                launchManager.UpdateLaunchButtonColor("purple");
                StartLaunch(false, handledUri);
            }
            else
            {
                launchManager.OpenMinecraft(handledUri);
            }
        }

        private void HandleBcPackFile(string filePath)
        {
            // For .bcpack files
            MessageBox.Show(
                "Support for BCPack files is coming soon!",
                Path.GetFileName(filePath),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void HandleBcPersonaFile(string filePath)
        {
            // For .bcpersona files
            MessageBox.Show(
                "Support for BCPersona files is coming soon!",
                Path.GetFileName(filePath),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ApplySettings()
        {
            // Language
            LanguageComboBox.SelectedItem = LanguageHandler.GetLanguageName(SettingsManager.Language);

            // Background Mode
            BackgroundModeSwitch.Checked = SettingsManager.BackgroundMode;

            // Discord RPC
            DiscordRichPresenceSwitch.Checked = SettingsManager.DiscordRpc;

            // Dev Menu
            if (SettingsManager.DevMenuEnabled)
            {
                SettingsManager.DevMenuClicks = 7;
                AppIcon.Cursor = Cursors.Hand;
                CosmosConsole.WriteLine("Developer mode enabled.");
            }

            // News
            NewsSwitch.Checked = SettingsManager.News;

            // Menu Editor - Auto Add New Nodes
            if (SettingsManager.EditorAutoAddNewNodes)
            {
                AutoAddNewNodesButton.NormalBackColor = Color.FromArgb(0, 188, 71);
                AutoAddNewNodesButton.HoverBackColor = Color.FromArgb(0, 188, 71);
                AutoAddNewNodesButton.PressedBackColor = Color.FromArgb(0, 188, 71);
            }

            // Menu Editor - Node Count
            CapeTreeView.ShowItemCountInHeader = SettingsManager.EditorNodeCount;
            if (SettingsManager.EditorNodeCount)
            {
                ShowNodeCountButton.NormalBackColor = Color.FromArgb(0, 188, 71);
                ShowNodeCountButton.HoverBackColor = Color.FromArgb(0, 188, 71);
                ShowNodeCountButton.PressedBackColor = Color.FromArgb(0, 188, 71);
            }

            // Menu Editor - Show Warning Dialogs
            if (SettingsManager.EditorWarningDialogs)
            {
                ShowWarningDialogsButton.NormalBackColor = Color.FromArgb(0, 188, 71);
                ShowWarningDialogsButton.HoverBackColor = Color.FromArgb(0, 188, 71);
                ShowWarningDialogsButton.PressedBackColor = Color.FromArgb(0, 188, 71);
            }

            // Menu Editor - HD Thumbnails
            ImageCache.SetHighQuality(SettingsManager.EditorHdThumbnails);
            if (SettingsManager.EditorHdThumbnails)
            {
                HdThumbnailsButton.NormalBackColor = Color.FromArgb(0, 188, 71);
                HdThumbnailsButton.HoverBackColor = Color.FromArgb(0, 188, 71);
                HdThumbnailsButton.PressedBackColor = Color.FromArgb(0, 188, 71);
            }

            // Menu Editor - Show Node IDs
            if (SettingsManager.EditorNodeIds)
            {
                ShowNodeIdsButton.NormalBackColor = Color.FromArgb(0, 188, 71);
                ShowNodeIdsButton.HoverBackColor = Color.FromArgb(0, 188, 71);
                ShowNodeIdsButton.PressedBackColor = Color.FromArgb(0, 188, 71);
            }

            // Port Number
            PortNumberUpDown.Value = SettingsManager.PortNumber;

            // Logging
            EnableLoggingSwitch.Checked = SettingsManager.EnableLogging;

            // Detailed Logs
            DetailedLoggingSwitch.Checked = SettingsManager.DetailedLogging;
        }

        private void MinimizeButton_Click(object sender, EventArgs e)
        {
            if (!SettingsManager.BackgroundMode)
            {
                WindowState = FormWindowState.Minimized;
            }
            else
            {
                Hide();
                TrayIcon.Visible = true;
            }
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (SettingsManager.ProxyStarted)
            {
                try { controller.Stop(); } catch { }
                try { controller.Dispose(); } catch { }
                try { controller = null; } catch { }
            }

            try { DiscordRichPresence.DisposeRpc(); } catch { }
            try { AsyncHttpOperations.Dispose(); } catch { }
        }

        private void TrayIcon_Click(object sender, EventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
            TrayIcon.Visible = false;
        }

        private void TopPanel_MouseDown(object sender, MouseEventArgs e)
        {
            drag = true;
            startPoint = new Point(e.X, e.Y);
        }

        private void TopPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (drag)
            {
                Point p = PointToScreen(e.Location);
                Location = new Point(p.X - startPoint.X, p.Y - startPoint.Y);
            }
        }

        private void TopPanel_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }

        private void LaunchButton_Click(object sender, EventArgs e)
        {
            if (!SettingsManager.ProxyStarted)
            {
                LaunchButton.Enabled = false;
                BackgroundModeSwitch.Enabled = false;
                StatusLabel.Text = "";

                CosmosConsole.WriteLine("Starting proxy...");
                LaunchButton.Text = LanguageHandler.Get("Home.LaunchButton.Entering");
                launchManager.UpdateLaunchButtonColor("purple");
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

        private async void StartLaunch(bool backgroundMode = false, string uri = "")
        {
            await launchManager.InternetCheck();
            await AsyncHttpOperations.TrackSessionStartAsync();

            if (launchManager.LatestLauncherVersion > new Version("0.0.0.0"))
            {
                bool updateLauncher = launchManager.CheckLauncherUpdate();

                if (updateLauncher && !SettingsManager.LauncherUpdatePrompted)
                {
                    SettingsManager.LauncherUpdatePrompted = true;
                    TabControl.SelectedTab = UpdatePage;
                    if (!backgroundMode)
                    {
                        launchManager.ResetLaunchStatus();
                    }
                    else
                    {
                        Show(); // Launcher pops back up if there is an update while in background mode.
                        WindowState = FormWindowState.Normal;
                        TrayIcon.Visible = false;
                    }
                }
                else if (!backgroundMode || (backgroundMode && TabControl.SelectedTab != UpdatePage))
                {
                    if (launchManager.CheckResponsesUpdate() && !updateLauncher ||
                        !Directory.Exists(PathDefinitions.ResponsesDirectory))
                    {
                        if (backgroundMode)
                            BackgroundModeTimer.Stop();

                        launchManager.UpdateLaunchButtonColor("purple");
                        LaunchButton.Text = LanguageHandler.Get("Home.LaunchButton.Updating");
                        await launchManager.UpdateResponses();

                        var syncResult = await SyncCapesAsync();
                        if (syncResult.CustomFileChanged && capesDocument != null)
                            LoadEditorMenuCapes(Path.Combine(PathDefinitions.ResponsesDirectory, @"MainPages\Capes.json"), Path.Combine(PathDefinitions.CustomJsonsDirectory, @"Capes.json"), true);

                        if (syncResult.DefaultsDamaged && !redownloadTried)
                        {
                            redownloadTried = true;
                            CosmosConsole.WriteLine("Default Capes.json looks damaged, re-downloading responses.");
                            await launchManager.UpdateResponses();

                            syncResult = await SyncCapesAsync();
                            if (syncResult.CustomFileChanged && capesDocument != null)
                                LoadEditorMenuCapes(Path.Combine(PathDefinitions.ResponsesDirectory, @"MainPages\Capes.json"), Path.Combine(PathDefinitions.CustomJsonsDirectory, @"Capes.json"), true);

                            UpdateNewBadges();
                        }
                    }

                    try
                    {
                        JsonData.InitializeJsons();
                    }
                    catch (Exception)
                    {
                        JsonData.ClearRequiredResponseFiles();

                        if (!backgroundMode)
                        {
                            launchManager.ResetLaunchStatus();
                            StatusLabel.Text = LanguageHandler.Get("Home.StatusLabel.JsonsFailed");
                        }
                        else
                        {
                            StatusLabel.Text = LanguageHandler.Get("Home.StatusLabel.JsonsFailedBackground");
                        }
                            
                        return;
                    }
                    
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
            }
            else
            {
                if (!backgroundMode)
                    launchManager.ResetLaunchStatus();

                StatusLabel.Text = LanguageHandler.Get("Home.StatusLabel.NoInternet");
            }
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
            bool isDevMenuEnabled = SettingsManager.DevMenuCheck();
            if (isDevMenuEnabled)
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

        private void OpenDiscordLink(object sender, EventArgs e)
        {
            Process.Start("https://discord.gg/HRG2NapegP");
        }

        private void OpenGitHubLink(object sender, EventArgs e)
        {
            Process.Start("https://github.com/Bedrock-Cosmos");
        }

        private void OpenWebsiteLink(object sender, EventArgs e)
        {
            Process.Start("https://bedrock-cosmos.app/");
        }

        private void BackgroundModeToggle_CheckedChanged(object sender, EventArgs e)
        {
            SettingsManager.BackgroundMode = BackgroundModeSwitch.Checked;

            if (SettingsManager.BackgroundMode)
            {
                LaunchButton.Enabled = false;
                LaunchButton.Text = LanguageHandler.Get("Home.LaunchButton.Listening");

                if (SettingsManager.ProxyStarted)
                    StatusLabel.Text = LanguageHandler.Get("Home.StatusLabel.ProxyEnabled");
                else
                    StatusLabel.Text = LanguageHandler.Get("Home.StatusLabel.ProxyDisabled");

                BackgroundModeTimer.Start();
                CosmosConsole.WriteLine("Background Mode enabled.");
            }
            else
            {
                LaunchButton.Enabled = true;

                if (SettingsManager.ProxyStarted)
                    LaunchButton.Text = LanguageHandler.Get("Home.LaunchButton.Running");
                else
                    LaunchButton.Text = LanguageHandler.Get("Home.LaunchButton.Launch");

                StatusLabel.Text = "";
                BackgroundModeTimer.Stop();
                CosmosConsole.WriteLine("Background Mode disabled.");
            }
        }

        private void DiscordRichPresenceSwitch_CheckedChanged(object sender, EventArgs e)
        {
            SettingsManager.DiscordRpc = DiscordRichPresenceSwitch.Checked;

            if (SettingsManager.DiscordRpc)
            {
                try
                {
                    DiscordRichPresence.InitializeRpc();
                    DiscordRichPresence.UpdatePresence();
                }
                catch
                {

                }
            }
            else
            {
                try { DiscordRichPresence.DisposeRpc(); } catch { }
            }
        }

        private void BackgroundModeTimer_Tick(object sender, EventArgs e)
        {
            Process[] pname = Process.GetProcessesByName("Minecraft.Windows");

            if (pname.Length != 0)
            {
                if (!SettingsManager.ProxyStarted)
                {
                    StartLaunch(true);
                }
                //CosmosConsole.WriteLine("Minecraft is open.");
            }
            else
            {
                if (SettingsManager.ProxyStarted)
                {
                    SettingsManager.ProxyStarted = false;
                    launchManager.UpdateLaunchButtonColor("green");
                    StatusLabel.Text = LanguageHandler.Get("Home.StatusLabel.ProxyDisabled");
                    controller.Stop();
                    CosmosConsole.WriteLine("Proxy stopped!");
                }
                //CosmosConsole.WriteLine("Minecraft is closed.");
            }
        }

        private void LanguageComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedLanguage = LanguageComboBox.SelectedItem.ToString();
            string langFile = LanguageHandler.GetLangFileName(selectedLanguage);
            SettingsManager.Language = langFile;

            LanguageHandler.Load(PathDefinitions.AppDirectory + @"Texts\" + langFile + ".lang");
            UpdateLauncherLanguage();
            CosmosConsole.WriteLine($"Language set to {selectedLanguage}.");
        }

        private void NewsSwitch_CheckedChanged(object sender, EventArgs e)
        {
            SettingsManager.News = NewsSwitch.Checked;
        }

        private void UpdateLauncherLanguage()
        {
            TopLabel.Text = LanguageHandler.Get("App.TopLabel.Name");
            AboutLabel.Text = LanguageHandler.Get("About.AboutLabel.Text");
            DiscordLabel.Text = LanguageHandler.Get("About.DiscordLabel.Text");
            GitHubLabel.Text = LanguageHandler.Get("About.GitHubLabel.Text");
            WebsiteLabel.Text = LanguageHandler.Get("About.WebsiteLabel.Text");
            CapeMenuEditorTitleLabel.Text = LanguageHandler.Get("Settings.CapeMenuEditor.Title");
            CapeMenuEditorDescriptionLabel.Text = LanguageHandler.Get("Settings.CapeMenuEditor.Text");
            CapeMenuEditorButton.Text = LanguageHandler.Get("Settings.Button.Open");
            SkinPackMenuEditorTitleLabel.Text = LanguageHandler.Get("Settings.SkinPackMenuEditor.Title");
            SkinPackMenuEditorDescriptionLabel.Text = LanguageHandler.Get("Settings.SkinPackMenuEditor.Text");
            SkinPackMenuEditorButton.Text = LanguageHandler.Get("Settings.Button.Open");
            BackgroundModeTitleLabel.Text = LanguageHandler.Get("Settings.BackgroundMode.Title");
            BackgroundModeDescriptionLabel.Text = LanguageHandler.Get("Settings.BackgroundMode.Description");
            DiscordRichPresenceLabel.Text = LanguageHandler.Get("Settings.DiscordRichPresence.Title");
            DiscordRichPresenceDescription.Text = LanguageHandler.Get("Settings.DiscordRichPresence.Description");
            LanguageTitleLabel.Text = LanguageHandler.Get("Settings.Language.Title");
            LanguageDescriptionLabel.Text = LanguageHandler.Get("Settings.Language.Description");
            NewsTitleLabel.Text = LanguageHandler.Get("Settings.News.Title");
            NewsDescriptionLabel.Text = LanguageHandler.Get("Settings.News.Description");
            UpdateLabel.Text = LanguageHandler.Get("Update.UpdateLabel.Text");
            ChangelogLabel.Text = LanguageHandler.Get("Update.ChangelogLabel.Text");
            UpdateButton.Text = LanguageHandler.Get("Update.UpdateButton.Text");
            CancelUpdateButton.Text = LanguageHandler.Get("Update.CancelUpdateButton.Text");

            if (!SettingsManager.ProxyStarted && !SettingsManager.BackgroundMode)
                LaunchButton.Text = LanguageHandler.Get("Home.LaunchButton.Launch");
            else if (SettingsManager.ProxyStarted && !SettingsManager.BackgroundMode)
                LaunchButton.Text = LanguageHandler.Get("Home.LaunchButton.Running");
            else
                LaunchButton.Text = LanguageHandler.Get("Home.LaunchButton.Listening");

            if (!SettingsManager.ProxyStarted && SettingsManager.BackgroundMode)
                StatusLabel.Text = LanguageHandler.Get("Home.StatusLabel.ProxyDisabled");
            else if (SettingsManager.ProxyStarted && SettingsManager.BackgroundMode)
                StatusLabel.Text = LanguageHandler.Get("Home.StatusLabel.ProxyEnabled");
            else
                StatusLabel.Text = "";

            CapeTreeView.SetContextMenuText(
                copy: LanguageHandler.Get("Editor.Operation.Copy"),
                cut: LanguageHandler.Get("Editor.Operation.Cut"),
                paste: LanguageHandler.Get("Editor.Operation.Paste"),
                rename: LanguageHandler.Get("Editor.Operation.Rename"),
                rarity: LanguageHandler.Get("Editor.Operation.Rarity"),
                delete: LanguageHandler.Get("Editor.Operation.Delete"),
                rarityNames: new Dictionary<ItemRarity, string>
                {
                    { ItemRarity.None,      LanguageHandler.Get("Editor.Rarity.None") },
                    { ItemRarity.Common,    LanguageHandler.Get("Editor.Rarity.Common") },
                    { ItemRarity.Uncommon,  LanguageHandler.Get("Editor.Rarity.Uncommon") },
                    { ItemRarity.Rare,      LanguageHandler.Get("Editor.Rarity.Rare") },
                    { ItemRarity.Epic,      LanguageHandler.Get("Editor.Rarity.Epic") },
                    { ItemRarity.Legendary, LanguageHandler.Get("Editor.Rarity.Legendary") },
                });

            NodeRarityComboBox.Items[1] = LanguageHandler.Get("Editor.Rarity.Common");
            NodeRarityComboBox.Items[2] = LanguageHandler.Get("Editor.Rarity.Uncommon");
            NodeRarityComboBox.Items[3] = LanguageHandler.Get("Editor.Rarity.Rare");
            NodeRarityComboBox.Items[4] = LanguageHandler.Get("Editor.Rarity.Epic");
            NodeRarityComboBox.Items[5] = LanguageHandler.Get("Editor.Rarity.Legendary");
            SaveMenuButton.TooltipText = LanguageHandler.Get("Editor.Operation.Save");
            ExportMenuButton.TooltipText = LanguageHandler.Get("Editor.Operation.Export");
            ImportMenuButton.TooltipText = LanguageHandler.Get("Editor.Operation.Import");
            AddNodeButton.TooltipText = LanguageHandler.Get("Editor.Operation.AddCape");
            AddCategoryButton.TooltipText = LanguageHandler.Get("Editor.Operation.AddCategory");
            CopyNodeButton.TooltipText = LanguageHandler.Get("Editor.Operation.Copy");
            CutNodeButton.TooltipText = LanguageHandler.Get("Editor.Operation.Cut");
            PasteNodeButton.TooltipText = LanguageHandler.Get("Editor.Operation.Paste");
            RenameNodeButton.TooltipText = LanguageHandler.Get("Editor.Operation.Rename");
            RemoveNodeButton.TooltipText = LanguageHandler.Get("Editor.Operation.Delete");
            ResetNodesButton.TooltipText = LanguageHandler.Get("Editor.Operation.Reset");
            MarkAllAsSeenButton.TooltipText = LanguageHandler.Get("Editor.Operation.MarkAsSeen");
            AutoAddNewNodesButton.TooltipText = LanguageHandler.Get("Editor.Setting.AutoAddCapes");
            ShowNodeCountButton.TooltipText = LanguageHandler.Get("Editor.Setting.ShowTotalCapes");
            ShowWarningDialogsButton.TooltipText = LanguageHandler.Get("Editor.Setting.ShowWarningDialogs");
            HdThumbnailsButton.TooltipText = LanguageHandler.Get("Editor.Setting.HdThumbnails");
            ShowNodeIdsButton.TooltipText = LanguageHandler.Get("Editor.Setting.ShowCapeUUIDs");

            if (DiscordRichPresence.IsInitialized())
                DiscordRichPresence.UpdatePresence();
        }

        private async void CapesEditorButton_Click(object sender, EventArgs e)
        {
            var button = sender as Control;
            if (button != null) button.Enabled = false;

            try
            {
                editorContext = "Cape";
                AddNodeButton.TooltipText = LanguageHandler.Get("Editor.Operation.AddCape");
                ShowNodeCountButton.TooltipText = LanguageHandler.Get("Editor.Setting.ShowTotalCapes");
                ShowNodeIdsButton.TooltipText = LanguageHandler.Get("Editor.Setting.ShowCapeUUIDs");

                await launchManager.InternetCheck();

                bool online = launchManager.LatestResponsesVersion > 0;
                bool haveResponses = File.Exists(Path.Combine(PathDefinitions.ResponsesDirectory, @"MainPages\Capes.json")) || File.Exists(Path.Combine(PathDefinitions.CustomJsonsDirectory, @"Capes.json"));

                if (!online && !haveResponses)
                {
                    StyledMessageBox.Show(this,
                        LanguageHandler.Get("Editor.NoInternet.Text"),
                        LanguageHandler.Get("Editor.NoInternet.Title"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning,
                        showCloseButton: true);
                    return;
                }

                if (online && (!haveResponses || launchManager.CheckResponsesUpdate()))
                    using (StyledMessageBox.ShowBusy(this, LanguageHandler.Get("Editor.Fetching.Message")))
                        await launchManager.UpdateResponses();

                bool customChanged = await SyncCapesWithRepairAsync();
                TabControl.SelectedTab = MenuEditorPage;
                LoadEditorMenuCapes(Path.Combine(PathDefinitions.ResponsesDirectory, @"MainPages\Capes.json"), Path.Combine(PathDefinitions.CustomJsonsDirectory, "Capes.json"), customChanged);
                UpdateNewBadges();
            }
            finally
            {
                if (button != null) button.Enabled = true;
            }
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

        private void SkinPacksEditorButton_Click(object sender, EventArgs e)
        {
            editorContext = "SkinPack";
            AddNodeButton.TooltipText = LanguageHandler.Get("Editor.Operation.AddSkinPack");
            ShowNodeCountButton.TooltipText = LanguageHandler.Get("Editor.Setting.ShowTotalSkinPacks");
            ShowNodeIdsButton.TooltipText = LanguageHandler.Get("Editor.Setting.ShowTotalSkinPacks");

            // Temp
            NodeNameLabel.Text = "";
            NodeUuidLabel.Text = "";
            NodeStatusLabel.Text = "";
            NodeRarityComboBox.Text = "-";
            ActiveNodePreview.ButtonImage = null;

            TabControl.SelectedTab = MenuEditorPage;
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
                NodeSync.Run(DefaultCapesPath, CustomCapesPath, CapesSyncStatePath, autoAdd, counts));

            foreach (var id in result.RefreshedThumbnailIds)
                ImageCache.Evict(id);

            if (result.Message != null)
                CosmosConsole.WriteLine(result.Message);

            syncState = NodeSyncState.Load(CapesSyncStatePath);
            return result;
        }

        private void LoadEditorMenuCapes(string defaultFile, string customFile, bool force = false)
        {
            if (SettingsManager.EditorCapesLoaded && !force)
                return;

            NodeNameLabel.Text = "";
            NodeUuidLabel.Text = "";
            NodeStatusLabel.Text = "";
            NodeRarityComboBox.Text = "-";
            ActiveNodePreview.ButtonImage = null;
            RemoveNodeButton.Enabled = false;
            NodeToTopButton.Enabled = false;
            NodeUpButton.Enabled = false;
            NodeDownButton.Enabled = false;
            NodeToBottomButton.Enabled = false;
            CopyNodeButton.Enabled = CapeTreeView.CanCopy;
            CutNodeButton.Enabled = CapeTreeView.CanCut;
            PasteNodeButton.Enabled = CapeTreeView.CanPaste;
            RenameNodeButton.Enabled = CapeTreeView.CanRename;
            RemoveNodeButton.Enabled = CapeTreeView.CanDelete;

            string activeCapesFile = File.Exists(CustomCapesPath) ? CustomCapesPath : DefaultCapesPath;

            try
            {
                string json = File.ReadAllText(activeCapesFile);
                capesDocument = ImageDocument.LoadFromMarketplaceJson(json);
                bool? hasCounts = CapeMenuEditor.DetectItemCountInHeaders(capesDocument.Categories);
                CapeMenuEditor.ApplyHeaderTitleOverrides(capesDocument.Categories);
                syncState.ApplyNewFlags(capesDocument.Categories);
                CapeTreeView.LoadData(capesDocument.Categories);
                capesDirty = false;

                if (activeCapesFile == customFile && hasCounts.HasValue)
                    SetNodeCountSetting(hasCounts.Value);

                SettingsManager.EditorCapesLoaded = true;
            }
            catch
            {

            }
        }

        private async void DownloadZipButton_Click(object sender, EventArgs e)
        {
            DownloadZipButton.Enabled = false;
            DownloadZipProgressLabel.Visible = true;
            var progress = new Progress<string>(status => DownloadZipProgressLabel.Text = status);
            await launchManager.UpdateResponses("https://github.com/Bedrock-Cosmos/Responses/archive/refs/heads/main.zip", true, progress);

            var syncResult = await SyncCapesAsync();
            if (syncResult.CustomFileChanged && capesDocument != null)
                LoadEditorMenuCapes(Path.Combine(PathDefinitions.ResponsesDirectory, @"MainPages\Capes.json"), Path.Combine(PathDefinitions.CustomJsonsDirectory, @"Capes.json"));

            if (syncResult.DefaultsDamaged && !redownloadTried)
            {
                redownloadTried = true;
                CosmosConsole.WriteLine("Default Capes.json looks damaged, re-downloading responses.");
                await launchManager.UpdateResponses();

                syncResult = await SyncCapesAsync();
                if (syncResult.CustomFileChanged && capesDocument != null)
                    LoadEditorMenuCapes(Path.Combine(PathDefinitions.ResponsesDirectory, @"MainPages\Capes.json"), Path.Combine(PathDefinitions.CustomJsonsDirectory, @"Capes.json"));

                UpdateNewBadges();
            }

            DownloadZipButton.Enabled = true;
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
            if (DetailedLoggingSwitch.Checked)
            {
                SettingsManager.DetailedLogging = true;
                CosmosConsole.WriteLine("Detailed logs enabled.");
            }
            else
            {
                SettingsManager.DetailedLogging = false;
                CosmosConsole.WriteLine("Detailed logs disabled.");
            }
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
            if (!SettingsManager.ProxyStarted)
            {
                await Task.Run(() =>
                {
                    controller.StartProxy();
                });

                controller.Stop();
                CosmosConsole.WriteLine("Reset proxy.");
            }
        }

        private void ResetNewsButton_Click(object sender, EventArgs e)
        {
            if (File.Exists(PathDefinitions.MiscDirectory + @"NewsHistory.json"))
                File.Delete(PathDefinitions.MiscDirectory + @"NewsHistory.json");
            if (File.Exists(PathDefinitions.CustomJsonsDirectory + @"CurrentLoginAnnouncement.json"))
                File.Delete(PathDefinitions.CustomJsonsDirectory + @"CurrentLoginAnnouncement.json");
            if (File.Exists(PathDefinitions.CustomJsonsDirectory + @"News.json"))
                File.Delete(PathDefinitions.CustomJsonsDirectory + @"News.json");

            NewsManager.ResetNewsVariables();
            CosmosConsole.WriteLine("Reset news.");
        }

        private void DisableDevMenuButton_Click(object sender, EventArgs e)
        {
            SettingsManager.DisableDevMenu();
            TabControl.SelectedTab = HomePage;
        }

        private void ChangelogLabel_Click(object sender, EventArgs e)
        {
            Process.Start("https://bedrock-cosmos.app/changelogs/");
        }

        private async void UpdateButton_Click(object sender, EventArgs e)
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

        private void CustomMenuToggle_CheckedChanged(object sender, EventArgs e)
        {
            //EnableMenuItemToggle.Visible = CustomMenuToggle.Checked;
            //EnableMenuItemLabel.Visible = CustomMenuToggle.Checked;
            //NodeStatus.Visible = CustomMenuToggle.Checked;
        }

        private void CapeTreeView_SelectionChanged(object sender, EventArgs e)
        {
            int currentNodes = CapeTreeView.SelectedNodes.Count;
            bool hasSelection = currentNodes > 0;
            RemoveNodeButton.Enabled = hasSelection;
            NodeToTopButton.Enabled = hasSelection;
            NodeUpButton.Enabled = hasSelection;
            NodeDownButton.Enabled = hasSelection;
            NodeToBottomButton.Enabled = hasSelection;
            CopyNodeButton.Enabled = CapeTreeView.CanCopy;
            CutNodeButton.Enabled = CapeTreeView.CanCut;
            PasteNodeButton.Enabled = CapeTreeView.CanPaste;
            RenameNodeButton.Enabled = CapeTreeView.CanRename;
            RemoveNodeButton.Enabled = CapeTreeView.CanDelete;
            EnableMenuItemToggle.Checked = false;
            UpdateSelectedNodeUI();
        }

        private void UpdateSelectedNodeUI()
        {
            if (CapeTreeView.SelectedNodes.Count <= 1)
            {
                var node = CapeTreeView.SelectedNodes.FirstOrDefault();

                switch (node)
                {
                    case ImageItem item:
                        NodeNameLabel.Text = $"{item.Title}";
                        NodeUuidLabel.Text = item.Id;
                        if (SettingsManager.EditorNodeIds) { NodeUuidLabel.Visible = true; }
                        NodeRarityComboBox.Text = item.Rarity.ToString();
                        break;

                    case ImageCategory category:
                        NodeNameLabel.Text = category.Name;
                        NodeUuidLabel.Visible = false;
                        NodeRarityComboBox.Text = "-";
                        break;

                    default:
                        NodeNameLabel.Text = string.Empty; // Nothing selected.
                        NodeUuidLabel.Visible = false;
                        NodeRarityComboBox.Text = "-";
                        break;
                }
                UpdateNodePreview();
                MultipleNodesIcon.Visible = false;
            }
            else
            {
                NodeNameLabel.Text = LanguageHandler.Format("Editor.Status.Multiselect", CapeTreeView.GetSelectedNodeCount(), LanguageHandler.Get($"Editor.{editorContext}.Text", 0).ToLower());
                NodeRarityComboBox.Text = "-";
                MultipleNodesIcon.Visible = true;
                NodeUuidLabel.Visible = false;
            }
        }

        private string _previewRequestId;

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
            ImageCache.RequestPreview(item.Id, item.ThumbnailUrl, OnPreviewLoaded);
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

        private void AutoAddNewNodesButton_Click(object sender, EventArgs e)
        {
            if (AutoAddNewNodesButton.NormalBackColor != Color.FromArgb(75, 75, 75))
            {
                SettingsManager.EditorAutoAddNewNodes = false;
                AutoAddNewNodesButton.NormalBackColor = Color.FromArgb(75, 75, 75);
                AutoAddNewNodesButton.HoverBackColor = Color.FromArgb(75, 75, 75);
                AutoAddNewNodesButton.PressedBackColor = Color.FromArgb(75, 75, 75);
            }
            else
            {
                SettingsManager.EditorAutoAddNewNodes = true;
                AutoAddNewNodesButton.NormalBackColor = Color.FromArgb(0, 188, 71);
                AutoAddNewNodesButton.HoverBackColor = Color.FromArgb(0, 188, 71);
                AutoAddNewNodesButton.PressedBackColor = Color.FromArgb(0, 188, 71);
            }
        }

        private void ShowNodeCountButton_Click(object sender, EventArgs e)
        {
            SetNodeCountSetting(!SettingsManager.EditorNodeCount);
        }

        private void SetNodeCountSetting(bool enabled)
        {
            SettingsManager.EditorNodeCount = enabled;
            CapeTreeView.ShowItemCountInHeader = enabled;

            Color color = enabled ? Color.FromArgb(0, 188, 71) : Color.FromArgb(75, 75, 75);
            ShowNodeCountButton.NormalBackColor = color;
            ShowNodeCountButton.HoverBackColor = color;
            ShowNodeCountButton.PressedBackColor = color;
        }

        private void ShowWarningDialogsButton_Click(object sender, EventArgs e)
        {
            if (ShowWarningDialogsButton.NormalBackColor != Color.FromArgb(75, 75, 75))
            {
                SettingsManager.EditorWarningDialogs = false;
                ShowWarningDialogsButton.NormalBackColor = Color.FromArgb(75, 75, 75);
                ShowWarningDialogsButton.HoverBackColor = Color.FromArgb(75, 75, 75);
                ShowWarningDialogsButton.PressedBackColor = Color.FromArgb(75, 75, 75);
            }
            else
            {
                SettingsManager.EditorWarningDialogs = true;
                ShowWarningDialogsButton.NormalBackColor = Color.FromArgb(0, 188, 71);
                ShowWarningDialogsButton.HoverBackColor = Color.FromArgb(0, 188, 71);
                ShowWarningDialogsButton.PressedBackColor = Color.FromArgb(0, 188, 71);
            }
        }

        private void HDThumbnailsButton_Click(object sender, EventArgs e)
        {
            if (HdThumbnailsButton.NormalBackColor != Color.FromArgb(75, 75, 75))
            {
                SettingsManager.EditorHdThumbnails = false;
                HdThumbnailsButton.NormalBackColor = Color.FromArgb(75, 75, 75);
                HdThumbnailsButton.HoverBackColor = Color.FromArgb(75, 75, 75);
                HdThumbnailsButton.PressedBackColor = Color.FromArgb(75, 75, 75);
            }
            else
            {
                SettingsManager.EditorHdThumbnails = true;
                HdThumbnailsButton.NormalBackColor = Color.FromArgb(0, 188, 71);
                HdThumbnailsButton.HoverBackColor = Color.FromArgb(0, 188, 71);
                HdThumbnailsButton.PressedBackColor = Color.FromArgb(0, 188, 71);
            }

            ImageCache.SetHighQuality(SettingsManager.EditorHdThumbnails);
            CapeTreeView.Invalidate();
            _previewRequestId = null;
            UpdateNodePreview();
        }

        private void ShowNodeIdsButton_Click(object sender, EventArgs e)
        {
            if (ShowNodeIdsButton.NormalBackColor != Color.FromArgb(75, 75, 75))
            {
                SettingsManager.EditorNodeIds = false;
                ShowNodeIdsButton.NormalBackColor = Color.FromArgb(75, 75, 75);
                ShowNodeIdsButton.HoverBackColor = Color.FromArgb(75, 75, 75);
                ShowNodeIdsButton.PressedBackColor = Color.FromArgb(75, 75, 75);
                NodeUuidLabel.Visible = false;
            }
            else
            {
                SettingsManager.EditorNodeIds = true;
                ShowNodeIdsButton.NormalBackColor = Color.FromArgb(0, 188, 71);
                ShowNodeIdsButton.HoverBackColor = Color.FromArgb(0, 188, 71);
                ShowNodeIdsButton.PressedBackColor = Color.FromArgb(0, 188, 71);
                UpdateSelectedNodeUI();
            }
        }

        private void MarkAllAsSeenButton_Click(object sender, EventArgs e)
        {
            syncState.MarkAllSeen(CapesSyncStatePath);
            CapeTreeView.ClearNewMarkers();
            UpdateNewBadges();
        }

        private void UpdateNewBadges()
        {
            bool hasNew = syncState.HasUnseen;
            SettingsButton.ShowNewMarker = hasNew;
            AddNodeButton.ShowNewMarker = capesDocument != null && syncState.HasUnseenMissingFrom(capesDocument.Categories);
            CapeMenuEditorButton.ShowNewMarker = hasNew;
            MarkAllAsSeenButton.Visible = hasNew;
        }

        private void NodeToTopButton_Click(object sender, EventArgs e)
        {
            CapeTreeView.MoveSelectedToTop();
        }

        private void NodeUpButton_Click(object sender, EventArgs e)
        {
            CapeTreeView.MoveSelectedUp();
        }

        private void NodeDownButton_Click(object sender, EventArgs e)
        {
            CapeTreeView.MoveSelectedDown();
        }

        private void NodeToBottomButton_Click(object sender, EventArgs e)
        {
            CapeTreeView.MoveSelectedToBottom();
        }

        private void AddCategoryButton_Click(object sender, EventArgs e)
        {
            CapeTreeView.AddCategory(name: "New Category");
        }

        private void AddNodeButton_Click(object sender, EventArgs e)
        {
            if (capesDocument == null)
                return;

            string json = File.ReadAllText(Path.Combine(PathDefinitions.ResponsesDirectory, @"MainPages\Capes.json"));
            ImageDocument defaults = ImageDocument.LoadFromMarketplaceJson(json);
            CapeMenuEditor.ApplyHeaderTitleOverrides(defaults.Categories);

            bool allowDuplicates = !CapeTreeView.GenerateNewIdOnCopy && CapeTreeView.AllowCopying;
            var available = capesDocument.GetMissingCategories(defaults, includeExisting: allowDuplicates);
            if (available.Count == 0)
            {
                NodeStatusLabel.Text = LanguageHandler.Format("Editor.Status.AddFull", LanguageHandler.Get($"Editor.{editorContext}.Text").ToLower());
                return;
            }

            syncState.ApplyNewFlags(available);

            using (var dialog = new AddItemsDialog(available, capesDocument.Categories, editorContext))
            {
                dialog.NewMarker = NewMarkerMode.UntilClicked;
                dialog.NewItemsSeen += items =>
                {
                    syncState.MarkSeen(items, CapesSyncStatePath);
                    UpdateNewBadges();
                };

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                var added = capesDocument.AddItemsFrom(defaults, dialog.Placements);
                foreach (var item in added) item.IsNew = false;
                syncState.MarkSeen(added, CapesSyncStatePath);
                CapeTreeView.LoadData(capesDocument.Categories);
                CapeTreeView.SelectNodes(added.Cast<object>());
                NodeStatusLabel.Text = LanguageHandler.Format("Editor.Status.AddedNodes", added.Count, added.Count == 1 ? LanguageHandler.Get($"Editor.{editorContext}.Text", 1).ToLower() : LanguageHandler.Get($"Editor.{editorContext}.Text", 0).ToLower());
            }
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
            var yes = new StyledMessageBoxButton(LanguageHandler.Get("Editor.Dialog.Yes"));
            var no = new StyledMessageBoxButton(LanguageHandler.Get("Editor.Dialog.No"));

            var result = StyledMessageBox.Show(this,
                LanguageHandler.Format("Editor.Delete.Text", count, count == 1 ? LanguageHandler.Get($"Editor.{editorContext}.Text", 1).ToLower() : LanguageHandler.Get($"Editor.{editorContext}.Text", 0).ToLower()),
                LanguageHandler.Get("Editor.Delete.Title"),
                new[] { yes, no },
                MessageBoxIcon.Warning,
                showCloseButton: true);

            e.Cancel = (result == no || result == null);
        }

        private void CapeTreeView_AfterDelete(object sender, NodesEventArgs e)
        {
            NodeStatusLabel.Text = LanguageHandler.Format("Editor.Status.RemovedNodes", LanguageHandler.Get($"Editor.{editorContext}.Text", 0));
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
                if (SettingsManager.EditorWarningDialogs)
                {
                    var yes = new StyledMessageBoxButton(LanguageHandler.Get("Editor.Dialog.Yes"));
                    var no = new StyledMessageBoxButton(LanguageHandler.Get("Editor.Dialog.No"));

                    var resultUi = StyledMessageBox.Show(this,
                    LanguageHandler.Get("Editor.ResetMenuUi.Text"),
                    LanguageHandler.Get("Editor.ResetMenuUi.Title"),
                    new[] { yes, no },
                    MessageBoxIcon.Warning,
                    showCloseButton: true);

                    if (resultUi == no || resultUi == null)
                        return;
                }

                string json = File.ReadAllText(Path.Combine(PathDefinitions.ResponsesDirectory, @"MainPages\Capes.json"));
                capesDocument = ImageDocument.LoadFromMarketplaceJson(json);
                CapeMenuEditor.ApplyHeaderTitleOverrides(capesDocument.Categories);
                CapeTreeView.LoadData(capesDocument.Categories);
                NodeStatusLabel.Text = LanguageHandler.Format("Editor.Status.ResetNodes", LanguageHandler.Get($"Editor.{editorContext}.Text", 0));
            }
            else if (result == resetJson)
            {
                if (SettingsManager.EditorWarningDialogs)
                {
                    var yes = new StyledMessageBoxButton(LanguageHandler.Get("Editor.Dialog.Yes"));
                    var no = new StyledMessageBoxButton(LanguageHandler.Get("Editor.Dialog.No"));

                    var resultJson = StyledMessageBox.Show(this,
                    LanguageHandler.Get("Editor.ResetJson.Text"),
                    LanguageHandler.Get("Editor.ResetJson.Title"),
                    new[] { yes, no },
                    MessageBoxIcon.Warning,
                    showCloseButton: true);

                    if (resultJson == no || resultJson == null)
                        return;
                }

                if (File.Exists(Path.Combine(PathDefinitions.CustomJsonsDirectory, "Capes.json")))
                    File.Delete(Path.Combine(PathDefinitions.CustomJsonsDirectory, "Capes.json"));

                NodeStatusLabel.Text = LanguageHandler.Get("Editor.Status.ResetJson");
            }

            return;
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

        private void SaveMenuButton_Click(object sender, EventArgs e)
        {
            if (capesDocument == null)
            {
                NodeStatusLabel.Text = LanguageHandler.Get("Editor.Status.EmptySave");
                return;
            }

            if (!Directory.Exists(PathDefinitions.CustomJsonsDirectory))
                Directory.CreateDirectory(PathDefinitions.CustomJsonsDirectory);

            string json = capesDocument.ToJson(indented: true, includeItemCountInCategoryName: CapeTreeView.ShowItemCountInHeader);
            File.WriteAllText(Path.Combine(PathDefinitions.CustomJsonsDirectory, @"Capes.json"), json, Encoding.UTF8);
            capesDirty = false;
            NodeStatusLabel.Text = LanguageHandler.Get("Editor.Status.SavedNodes");
        }

        private void ExportMenuButton_Click(object sender, EventArgs e)
        {
            if (capesDocument == null)
            {
                NodeStatusLabel.Text = LanguageHandler.Get("Editor.Status.EmptyExport");
                return;
            }

            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string defaultPath = Path.Combine(userProfile, @"Downloads\Capes.json");

            using (var dialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                FileName = defaultPath,
                Title = LanguageHandler.Get("Editor.Export.PopUpTitle")
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                string json = capesDocument.ToJson(indented: true, includeItemCountInCategoryName: CapeTreeView.ShowItemCountInHeader);
                File.WriteAllText(dialog.FileName, json, Encoding.UTF8);
                NodeStatusLabel.Text = LanguageHandler.Get("Editor.Status.ExportedNodes");
            }
        }

        private void ImportMenuButton_Click(object sender, EventArgs e)
        {
            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string filePath;

            using (var dialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                InitialDirectory = userProfile,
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

            if (clicked == merge)
            {
                ImageDocument.MergeResult result = capesDocument.MergeFromMarketplaceJson(jsonContent, !CapeTreeView.GenerateNewIdOnCopy);
                CapeMenuEditor.ApplyHeaderTitleOverrides(capesDocument.Categories);
                CapeTreeView.LoadData(capesDocument.Categories);

                if (SettingsManager.EditorWarningDialogs && result.HadDuplicates)
                {
                    DialogResult resultNote = StyledMessageBox.Show(
                    this,
                    LanguageHandler.Format("Editor.DuplicateFound.Text", LanguageHandler.Get($"Editor.{editorContext}.Text", 0).ToLower()),
                    LanguageHandler.Get("Editor.DuplicateFound.Title"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning,
                    showCloseButton: true);
                }
            }
            else if (clicked == overwrite)
            {
                capesDocument = ImageDocument.LoadFromMarketplaceJson(jsonContent);
                CapeMenuEditor.ApplyHeaderTitleOverrides(capesDocument.Categories);
                CapeTreeView.LoadData(capesDocument.Categories);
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