namespace BedrockCosmos
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.TopPanel = new System.Windows.Forms.Panel();
            this.AppIcon = new System.Windows.Forms.PictureBox();
            this.TopLabel = new System.Windows.Forms.Label();
            this.MinimizeButton = new System.Windows.Forms.Button();
            this.CloseButton = new System.Windows.Forms.Button();
            this.TrayIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.BackgroundModeTimer = new System.Windows.Forms.Timer(this.components);
            this.TabControl = new BedrockCosmos.App.UI.TransparentTabControl();
            this.HomePage = new System.Windows.Forms.TabPage();
            this.SettingsButton = new BedrockCosmos.App.UI.NotificationButton();
            this.VersionLabel = new System.Windows.Forms.Label();
            this.AboutButton = new System.Windows.Forms.Button();
            this.LaunchButton = new BedrockCosmos.App.UI.RoundGradientButton();
            this.StatusLabel = new System.Windows.Forms.Label();
            this.AboutPage = new System.Windows.Forms.TabPage();
            this.WebsiteLabel = new System.Windows.Forms.LinkLabel();
            this.WebsiteIcon = new System.Windows.Forms.PictureBox();
            this.GitHubLabel = new System.Windows.Forms.LinkLabel();
            this.DiscordLabel = new System.Windows.Forms.LinkLabel();
            this.DiscordIcon = new System.Windows.Forms.PictureBox();
            this.GitHubIcon = new System.Windows.Forms.PictureBox();
            this.AboutLabel = new System.Windows.Forms.Label();
            this.AboutBackButton = new System.Windows.Forms.Button();
            this.SettingsPage = new System.Windows.Forms.TabPage();
            this.SettingsBackButton = new System.Windows.Forms.Button();
            this.SettingsPanel = new BedrockCosmos.App.UI.CustomScrollBarPanel();
            this.SkinPackMenuEditorDescriptionLabel = new System.Windows.Forms.Label();
            this.CapeMenuEditorDescriptionLabel = new System.Windows.Forms.Label();
            this.SkinPackMenuEditorTitleLabel = new System.Windows.Forms.Label();
            this.CapeMenuEditorTitleLabel = new System.Windows.Forms.Label();
            this.SkinPackMenuEditorButton = new BedrockCosmos.App.UI.RoundButton();
            this.NewsDescriptionLabel = new System.Windows.Forms.Label();
            this.CapeMenuEditorButton = new BedrockCosmos.App.UI.RoundButton();
            this.NewsSwitch = new BedrockCosmos.App.UI.Switch();
            this.BackgroundModeTitleLabel = new System.Windows.Forms.Label();
            this.NewsTitleLabel = new System.Windows.Forms.Label();
            this.BackgroundModeSwitch = new BedrockCosmos.App.UI.Switch();
            this.DiscordRichPresenceDescription = new System.Windows.Forms.Label();
            this.BackgroundModeDescriptionLabel = new System.Windows.Forms.Label();
            this.DiscordRichPresenceLabel = new System.Windows.Forms.Label();
            this.LanguageTitleLabel = new System.Windows.Forms.Label();
            this.DiscordRichPresenceSwitch = new BedrockCosmos.App.UI.Switch();
            this.LanguageDescriptionLabel = new System.Windows.Forms.Label();
            this.LanguageComboBox = new BedrockCosmos.App.UI.GradientComboBox();
            this.MenuEditorPage = new System.Windows.Forms.TabPage();
            this.ShowMarketplacePassSkinPacksButton = new BedrockCosmos.App.UI.RoundButton();
            this.ShowUnownedSkinPacksButton = new BedrockCosmos.App.UI.RoundButton();
            this.ShowSkinPackAdsButton = new BedrockCosmos.App.UI.RoundButton();
            this.PinSkinPacksToTopButton = new BedrockCosmos.App.UI.RoundButton();
            this.EditorDescriptionPanel = new System.Windows.Forms.Panel();
            this.NodeRarityComboBox = new BedrockCosmos.App.UI.GradientComboBox();
            this.NodeUuidLabel = new System.Windows.Forms.Label();
            this.EditorNamePanel = new System.Windows.Forms.Panel();
            this.NodeNameLabel = new System.Windows.Forms.Label();
            this.MarkAllAsSeenButton = new BedrockCosmos.App.UI.RoundButton();
            this.NodeStatusLabel = new System.Windows.Forms.Label();
            this.AutoAddNewNodesButton = new BedrockCosmos.App.UI.RoundButton();
            this.HdThumbnailsButton = new BedrockCosmos.App.UI.RoundButton();
            this.ShowWarningDialogsButton = new BedrockCosmos.App.UI.RoundButton();
            this.MultipleNodesIcon = new System.Windows.Forms.PictureBox();
            this.ActiveNodePreview = new BedrockCosmos.App.UI.RoundButton();
            this.ShowNodeIdsButton = new BedrockCosmos.App.UI.RoundButton();
            this.ShowNodeCountButton = new BedrockCosmos.App.UI.RoundButton();
            this.ImportMenuButton = new BedrockCosmos.App.UI.RoundButton();
            this.SaveMenuButton = new BedrockCosmos.App.UI.RoundButton();
            this.ExportMenuButton = new BedrockCosmos.App.UI.RoundButton();
            this.RenameNodeButton = new BedrockCosmos.App.UI.RoundButton();
            this.AddCategoryButton = new BedrockCosmos.App.UI.RoundButton();
            this.NodeToBottomButton = new System.Windows.Forms.Button();
            this.NodeToTopButton = new System.Windows.Forms.Button();
            this.PasteNodeButton = new BedrockCosmos.App.UI.RoundButton();
            this.CutNodeButton = new BedrockCosmos.App.UI.RoundButton();
            this.CopyNodeButton = new BedrockCosmos.App.UI.RoundButton();
            this.EditorTreeView = new BedrockCosmos.App.UI.ImageTreeView();
            this.ResetNodesButton = new BedrockCosmos.App.UI.RoundButton();
            this.RemoveNodeButton = new BedrockCosmos.App.UI.RoundButton();
            this.AddNodeButton = new BedrockCosmos.App.UI.RoundButton();
            this.NodeDownButton = new System.Windows.Forms.Button();
            this.NodeUpButton = new System.Windows.Forms.Button();
            this.EnableMenuItemToggle = new BedrockCosmos.App.UI.Switch();
            this.MenuEditorBackButton = new System.Windows.Forms.Button();
            this.UpdatePage = new System.Windows.Forms.TabPage();
            this.ChangelogLabel = new System.Windows.Forms.LinkLabel();
            this.UpdateLabel = new System.Windows.Forms.Label();
            this.CancelUpdateButton = new BedrockCosmos.App.UI.RoundButton();
            this.UpdateButton = new BedrockCosmos.App.UI.RoundButton();
            this.DevPage = new System.Windows.Forms.TabPage();
            this.GetMissingTextsButton = new BedrockCosmos.App.UI.RoundButton();
            this.ResetResponseUpdatesButton = new BedrockCosmos.App.UI.RoundButton();
            this.ClearSyncStatesButton = new BedrockCosmos.App.UI.RoundButton();
            this.PortNumberUpDown = new System.Windows.Forms.NumericUpDown();
            this.PortNumberLabel = new System.Windows.Forms.Label();
            this.DetailedLoggingLabel = new System.Windows.Forms.Label();
            this.DevBackButton = new System.Windows.Forms.Button();
            this.DevConsole = new System.Windows.Forms.RichTextBox();
            this.EnableLoggingLabel = new System.Windows.Forms.Label();
            this.DownloadZipProgressLabel = new System.Windows.Forms.Label();
            this.DetailedLoggingSwitch = new BedrockCosmos.App.UI.Switch();
            this.FixProxyHangButton = new BedrockCosmos.App.UI.RoundButton();
            this.ResetNewsButton = new BedrockCosmos.App.UI.RoundButton();
            this.DisableDevMenuButton = new BedrockCosmos.App.UI.RoundButton();
            this.ClearLogsButton = new BedrockCosmos.App.UI.RoundButton();
            this.EnableLoggingSwitch = new BedrockCosmos.App.UI.Switch();
            this.DownloadZipButton = new BedrockCosmos.App.UI.RoundButton();
            this.ExportLogsButton = new BedrockCosmos.App.UI.RoundButton();
            this.EditorNodeStatusTimer = new System.Windows.Forms.Timer(this.components);
            this.TopPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AppIcon)).BeginInit();
            this.TabControl.SuspendLayout();
            this.HomePage.SuspendLayout();
            this.AboutPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.WebsiteIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DiscordIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GitHubIcon)).BeginInit();
            this.SettingsPage.SuspendLayout();
            this.SettingsPanel.SuspendLayout();
            this.MenuEditorPage.SuspendLayout();
            this.EditorDescriptionPanel.SuspendLayout();
            this.EditorNamePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MultipleNodesIcon)).BeginInit();
            this.UpdatePage.SuspendLayout();
            this.DevPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PortNumberUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // TopPanel
            // 
            this.TopPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.TopPanel.Controls.Add(this.AppIcon);
            this.TopPanel.Controls.Add(this.TopLabel);
            this.TopPanel.Controls.Add(this.MinimizeButton);
            this.TopPanel.Controls.Add(this.CloseButton);
            this.TopPanel.Location = new System.Drawing.Point(-1, 0);
            this.TopPanel.Name = "TopPanel";
            this.TopPanel.Size = new System.Drawing.Size(803, 46);
            this.TopPanel.TabIndex = 0;
            this.TopPanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseDown);
            this.TopPanel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseMove);
            this.TopPanel.MouseUp += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseUp);
            // 
            // AppIcon
            // 
            this.AppIcon.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("AppIcon.BackgroundImage")));
            this.AppIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.AppIcon.Location = new System.Drawing.Point(8, 7);
            this.AppIcon.Name = "AppIcon";
            this.AppIcon.Size = new System.Drawing.Size(32, 32);
            this.AppIcon.TabIndex = 3;
            this.AppIcon.TabStop = false;
            this.AppIcon.Click += new System.EventHandler(this.AppIcon_Click);
            this.AppIcon.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseDown);
            this.AppIcon.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseMove);
            this.AppIcon.MouseUp += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseUp);
            // 
            // TopLabel
            // 
            this.TopLabel.AutoSize = true;
            this.TopLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TopLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.TopLabel.Location = new System.Drawing.Point(46, 12);
            this.TopLabel.Name = "TopLabel";
            this.TopLabel.Size = new System.Drawing.Size(126, 21);
            this.TopLabel.TabIndex = 3;
            this.TopLabel.Text = "Bedrock Cosmos";
            this.TopLabel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseDown);
            this.TopLabel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseMove);
            this.TopLabel.MouseUp += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseUp);
            // 
            // MinimizeButton
            // 
            this.MinimizeButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.MinimizeButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("MinimizeButton.BackgroundImage")));
            this.MinimizeButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.MinimizeButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.MinimizeButton.FlatAppearance.BorderSize = 0;
            this.MinimizeButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.MinimizeButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.MinimizeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MinimizeButton.Location = new System.Drawing.Point(732, 10);
            this.MinimizeButton.Name = "MinimizeButton";
            this.MinimizeButton.Size = new System.Drawing.Size(25, 25);
            this.MinimizeButton.TabIndex = 1;
            this.MinimizeButton.UseVisualStyleBackColor = true;
            this.MinimizeButton.Click += new System.EventHandler(this.MinimizeButton_Click);
            // 
            // CloseButton
            // 
            this.CloseButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.CloseButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("CloseButton.BackgroundImage")));
            this.CloseButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.CloseButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.CloseButton.FlatAppearance.BorderSize = 0;
            this.CloseButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.CloseButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(15)))), ((int)(((byte)(15)))));
            this.CloseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CloseButton.Location = new System.Drawing.Point(767, 10);
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(25, 25);
            this.CloseButton.TabIndex = 2;
            this.CloseButton.UseVisualStyleBackColor = true;
            this.CloseButton.Click += new System.EventHandler(this.CloseButton_Click);
            // 
            // TrayIcon
            // 
            this.TrayIcon.Icon = ((System.Drawing.Icon)(resources.GetObject("TrayIcon.Icon")));
            this.TrayIcon.Text = "Bedrock Cosmos";
            this.TrayIcon.Click += new System.EventHandler(this.TrayIcon_Click);
            // 
            // BackgroundModeTimer
            // 
            this.BackgroundModeTimer.Interval = 2500;
            this.BackgroundModeTimer.Tick += new System.EventHandler(this.BackgroundModeTimer_Tick);
            // 
            // TabControl
            // 
            this.TabControl.Controls.Add(this.HomePage);
            this.TabControl.Controls.Add(this.AboutPage);
            this.TabControl.Controls.Add(this.SettingsPage);
            this.TabControl.Controls.Add(this.MenuEditorPage);
            this.TabControl.Controls.Add(this.UpdatePage);
            this.TabControl.Controls.Add(this.DevPage);
            this.TabControl.Location = new System.Drawing.Point(-12, -5);
            this.TabControl.Name = "TabControl";
            this.TabControl.SelectedIndex = 0;
            this.TabControl.Size = new System.Drawing.Size(824, 466);
            this.TabControl.TabIndex = 5;
            // 
            // HomePage
            // 
            this.HomePage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.HomePage.Controls.Add(this.SettingsButton);
            this.HomePage.Controls.Add(this.VersionLabel);
            this.HomePage.Controls.Add(this.AboutButton);
            this.HomePage.Controls.Add(this.LaunchButton);
            this.HomePage.Controls.Add(this.StatusLabel);
            this.HomePage.Location = new System.Drawing.Point(4, 22);
            this.HomePage.Name = "HomePage";
            this.HomePage.Padding = new System.Windows.Forms.Padding(3);
            this.HomePage.Size = new System.Drawing.Size(816, 440);
            this.HomePage.TabIndex = 0;
            this.HomePage.Text = "Home";
            // 
            // SettingsButton
            // 
            this.SettingsButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.SettingsButton.BackColor = System.Drawing.Color.Transparent;
            this.SettingsButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("SettingsButton.BackgroundImage")));
            this.SettingsButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.SettingsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SettingsButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.SettingsButton.FlatAppearance.BorderSize = 0;
            this.SettingsButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.SettingsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.SettingsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SettingsButton.Location = new System.Drawing.Point(770, 395);
            this.SettingsButton.Name = "SettingsButton";
            this.SettingsButton.NewMarkerOffset = new System.Drawing.Point(8, -8);
            this.SettingsButton.Size = new System.Drawing.Size(25, 25);
            this.SettingsButton.TabIndex = 6;
            this.SettingsButton.UseVisualStyleBackColor = false;
            this.SettingsButton.Click += new System.EventHandler(this.SettingsButton_Click);
            // 
            // VersionLabel
            // 
            this.VersionLabel.BackColor = System.Drawing.Color.Transparent;
            this.VersionLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.VersionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.VersionLabel.Location = new System.Drawing.Point(240, 398);
            this.VersionLabel.Name = "VersionLabel";
            this.VersionLabel.Size = new System.Drawing.Size(336, 19);
            this.VersionLabel.TabIndex = 8;
            this.VersionLabel.Text = "v?.?.?";
            this.VersionLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // AboutButton
            // 
            this.AboutButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.AboutButton.BackColor = System.Drawing.Color.Transparent;
            this.AboutButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("AboutButton.BackgroundImage")));
            this.AboutButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.AboutButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AboutButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.AboutButton.FlatAppearance.BorderSize = 0;
            this.AboutButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.AboutButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.AboutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AboutButton.Location = new System.Drawing.Point(23, 393);
            this.AboutButton.Name = "AboutButton";
            this.AboutButton.Size = new System.Drawing.Size(25, 25);
            this.AboutButton.TabIndex = 5;
            this.AboutButton.UseVisualStyleBackColor = false;
            this.AboutButton.Click += new System.EventHandler(this.AboutButton_Click);
            // 
            // LaunchButton
            // 
            this.LaunchButton.BackColor = System.Drawing.Color.Transparent;
            this.LaunchButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("LaunchButton.ButtonImage")));
            this.LaunchButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.LaunchButton.ButtonImageSize = new System.Drawing.Size(0, 0);
            this.LaunchButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LaunchButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.LaunchButton.FilledBackColorBottom = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(114)))), ((int)(((byte)(47)))));
            this.LaunchButton.FilledBackColorTop = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.LaunchButton.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold);
            this.LaunchButton.ForeColor = System.Drawing.Color.White;
            this.LaunchButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.LaunchButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.LaunchButton.HoverForeColor = System.Drawing.Color.White;
            this.LaunchButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.LaunchButton.Location = new System.Drawing.Point(238, 175);
            this.LaunchButton.MinimumSize = new System.Drawing.Size(144, 47);
            this.LaunchButton.Name = "LaunchButton";
            this.LaunchButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.LaunchButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.LaunchButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.LaunchButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.LaunchButton.PressedForeColor = System.Drawing.Color.White;
            this.LaunchButton.Radius = 10;
            this.LaunchButton.ShowDisabledState = false;
            this.LaunchButton.Size = new System.Drawing.Size(340, 100);
            this.LaunchButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.LaunchButton.TabIndex = 4;
            this.LaunchButton.Text = "LAUNCH";
            this.LaunchButton.Click += new System.EventHandler(this.LaunchButton_Click);
            // 
            // StatusLabel
            // 
            this.StatusLabel.BackColor = System.Drawing.Color.Transparent;
            this.StatusLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.StatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.StatusLabel.Location = new System.Drawing.Point(238, 278);
            this.StatusLabel.Name = "StatusLabel";
            this.StatusLabel.Size = new System.Drawing.Size(340, 68);
            this.StatusLabel.TabIndex = 7;
            this.StatusLabel.Text = "Waiting...";
            this.StatusLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // AboutPage
            // 
            this.AboutPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.AboutPage.Controls.Add(this.WebsiteLabel);
            this.AboutPage.Controls.Add(this.WebsiteIcon);
            this.AboutPage.Controls.Add(this.GitHubLabel);
            this.AboutPage.Controls.Add(this.DiscordLabel);
            this.AboutPage.Controls.Add(this.DiscordIcon);
            this.AboutPage.Controls.Add(this.GitHubIcon);
            this.AboutPage.Controls.Add(this.AboutLabel);
            this.AboutPage.Controls.Add(this.AboutBackButton);
            this.AboutPage.Location = new System.Drawing.Point(4, 22);
            this.AboutPage.Name = "AboutPage";
            this.AboutPage.Size = new System.Drawing.Size(816, 440);
            this.AboutPage.TabIndex = 3;
            this.AboutPage.Text = "About";
            // 
            // WebsiteLabel
            // 
            this.WebsiteLabel.ActiveLinkColor = System.Drawing.Color.Cyan;
            this.WebsiteLabel.AutoSize = true;
            this.WebsiteLabel.BackColor = System.Drawing.Color.Transparent;
            this.WebsiteLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.WebsiteLabel.LinkColor = System.Drawing.Color.LightSkyBlue;
            this.WebsiteLabel.Location = new System.Drawing.Point(551, 298);
            this.WebsiteLabel.Name = "WebsiteLabel";
            this.WebsiteLabel.Size = new System.Drawing.Size(65, 21);
            this.WebsiteLabel.TabIndex = 14;
            this.WebsiteLabel.TabStop = true;
            this.WebsiteLabel.Text = "Website";
            this.WebsiteLabel.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.WebsiteLabel.Click += new System.EventHandler(this.OpenWebsiteLink);
            // 
            // WebsiteIcon
            // 
            this.WebsiteIcon.BackColor = System.Drawing.Color.Transparent;
            this.WebsiteIcon.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("WebsiteIcon.BackgroundImage")));
            this.WebsiteIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.WebsiteIcon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.WebsiteIcon.Location = new System.Drawing.Point(511, 293);
            this.WebsiteIcon.Name = "WebsiteIcon";
            this.WebsiteIcon.Size = new System.Drawing.Size(32, 32);
            this.WebsiteIcon.TabIndex = 13;
            this.WebsiteIcon.TabStop = false;
            this.WebsiteIcon.Click += new System.EventHandler(this.OpenWebsiteLink);
            // 
            // GitHubLabel
            // 
            this.GitHubLabel.ActiveLinkColor = System.Drawing.Color.Cyan;
            this.GitHubLabel.AutoSize = true;
            this.GitHubLabel.BackColor = System.Drawing.Color.Transparent;
            this.GitHubLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.GitHubLabel.LinkColor = System.Drawing.Color.LightSkyBlue;
            this.GitHubLabel.Location = new System.Drawing.Point(403, 298);
            this.GitHubLabel.Name = "GitHubLabel";
            this.GitHubLabel.Size = new System.Drawing.Size(59, 21);
            this.GitHubLabel.TabIndex = 12;
            this.GitHubLabel.TabStop = true;
            this.GitHubLabel.Text = "GitHub";
            this.GitHubLabel.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.GitHubLabel.Click += new System.EventHandler(this.OpenGitHubLink);
            // 
            // DiscordLabel
            // 
            this.DiscordLabel.ActiveLinkColor = System.Drawing.Color.Cyan;
            this.DiscordLabel.AutoSize = true;
            this.DiscordLabel.BackColor = System.Drawing.Color.Transparent;
            this.DiscordLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.DiscordLabel.LinkColor = System.Drawing.Color.LightSkyBlue;
            this.DiscordLabel.Location = new System.Drawing.Point(246, 298);
            this.DiscordLabel.Name = "DiscordLabel";
            this.DiscordLabel.Size = new System.Drawing.Size(63, 21);
            this.DiscordLabel.TabIndex = 11;
            this.DiscordLabel.TabStop = true;
            this.DiscordLabel.Text = "Discord";
            this.DiscordLabel.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.DiscordLabel.Click += new System.EventHandler(this.OpenDiscordLink);
            // 
            // DiscordIcon
            // 
            this.DiscordIcon.BackColor = System.Drawing.Color.Transparent;
            this.DiscordIcon.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("DiscordIcon.BackgroundImage")));
            this.DiscordIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.DiscordIcon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DiscordIcon.Location = new System.Drawing.Point(206, 293);
            this.DiscordIcon.Name = "DiscordIcon";
            this.DiscordIcon.Size = new System.Drawing.Size(32, 32);
            this.DiscordIcon.TabIndex = 9;
            this.DiscordIcon.TabStop = false;
            this.DiscordIcon.Click += new System.EventHandler(this.OpenDiscordLink);
            // 
            // GitHubIcon
            // 
            this.GitHubIcon.BackColor = System.Drawing.Color.Transparent;
            this.GitHubIcon.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("GitHubIcon.BackgroundImage")));
            this.GitHubIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.GitHubIcon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.GitHubIcon.Location = new System.Drawing.Point(363, 293);
            this.GitHubIcon.Name = "GitHubIcon";
            this.GitHubIcon.Size = new System.Drawing.Size(32, 32);
            this.GitHubIcon.TabIndex = 4;
            this.GitHubIcon.TabStop = false;
            // 
            // AboutLabel
            // 
            this.AboutLabel.BackColor = System.Drawing.Color.Transparent;
            this.AboutLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.AboutLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.AboutLabel.Location = new System.Drawing.Point(131, 86);
            this.AboutLabel.Name = "AboutLabel";
            this.AboutLabel.Size = new System.Drawing.Size(560, 185);
            this.AboutLabel.TabIndex = 6;
            this.AboutLabel.Text = resources.GetString("AboutLabel.Text");
            this.AboutLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // AboutBackButton
            // 
            this.AboutBackButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.AboutBackButton.BackColor = System.Drawing.Color.Transparent;
            this.AboutBackButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("AboutBackButton.BackgroundImage")));
            this.AboutBackButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.AboutBackButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AboutBackButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.AboutBackButton.FlatAppearance.BorderSize = 0;
            this.AboutBackButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.AboutBackButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.AboutBackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AboutBackButton.Location = new System.Drawing.Point(17, 394);
            this.AboutBackButton.Name = "AboutBackButton";
            this.AboutBackButton.Size = new System.Drawing.Size(25, 25);
            this.AboutBackButton.TabIndex = 5;
            this.AboutBackButton.UseVisualStyleBackColor = false;
            this.AboutBackButton.Click += new System.EventHandler(this.ReturnToHomeScreen);
            // 
            // SettingsPage
            // 
            this.SettingsPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.SettingsPage.Controls.Add(this.SettingsBackButton);
            this.SettingsPage.Controls.Add(this.SettingsPanel);
            this.SettingsPage.Location = new System.Drawing.Point(4, 22);
            this.SettingsPage.Name = "SettingsPage";
            this.SettingsPage.Padding = new System.Windows.Forms.Padding(3);
            this.SettingsPage.Size = new System.Drawing.Size(816, 440);
            this.SettingsPage.TabIndex = 1;
            this.SettingsPage.Text = "Settings";
            // 
            // SettingsBackButton
            // 
            this.SettingsBackButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.SettingsBackButton.BackColor = System.Drawing.Color.Transparent;
            this.SettingsBackButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("SettingsBackButton.BackgroundImage")));
            this.SettingsBackButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.SettingsBackButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SettingsBackButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.SettingsBackButton.FlatAppearance.BorderSize = 0;
            this.SettingsBackButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.SettingsBackButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.SettingsBackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SettingsBackButton.Location = new System.Drawing.Point(17, 394);
            this.SettingsBackButton.Name = "SettingsBackButton";
            this.SettingsBackButton.Size = new System.Drawing.Size(25, 25);
            this.SettingsBackButton.TabIndex = 15;
            this.SettingsBackButton.UseVisualStyleBackColor = false;
            this.SettingsBackButton.Click += new System.EventHandler(this.ReturnToHomeScreen);
            // 
            // SettingsPanel
            // 
            this.SettingsPanel.AutoScroll = true;
            this.SettingsPanel.AutoScrollMinSize = new System.Drawing.Size(0, 465);
            this.SettingsPanel.Controls.Add(this.SkinPackMenuEditorDescriptionLabel);
            this.SettingsPanel.Controls.Add(this.CapeMenuEditorDescriptionLabel);
            this.SettingsPanel.Controls.Add(this.SkinPackMenuEditorTitleLabel);
            this.SettingsPanel.Controls.Add(this.CapeMenuEditorTitleLabel);
            this.SettingsPanel.Controls.Add(this.SkinPackMenuEditorButton);
            this.SettingsPanel.Controls.Add(this.NewsDescriptionLabel);
            this.SettingsPanel.Controls.Add(this.CapeMenuEditorButton);
            this.SettingsPanel.Controls.Add(this.NewsSwitch);
            this.SettingsPanel.Controls.Add(this.BackgroundModeTitleLabel);
            this.SettingsPanel.Controls.Add(this.NewsTitleLabel);
            this.SettingsPanel.Controls.Add(this.BackgroundModeSwitch);
            this.SettingsPanel.Controls.Add(this.DiscordRichPresenceDescription);
            this.SettingsPanel.Controls.Add(this.BackgroundModeDescriptionLabel);
            this.SettingsPanel.Controls.Add(this.DiscordRichPresenceLabel);
            this.SettingsPanel.Controls.Add(this.LanguageTitleLabel);
            this.SettingsPanel.Controls.Add(this.DiscordRichPresenceSwitch);
            this.SettingsPanel.Controls.Add(this.LanguageDescriptionLabel);
            this.SettingsPanel.Controls.Add(this.LanguageComboBox);
            this.SettingsPanel.Location = new System.Drawing.Point(7, 30);
            this.SettingsPanel.Name = "SettingsPanel";
            this.SettingsPanel.Size = new System.Drawing.Size(800, 351);
            this.SettingsPanel.TabIndex = 32;
            this.SettingsPanel.ThumbColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.SettingsPanel.ThumbHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.SettingsPanel.TrackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            // 
            // SkinPackMenuEditorDescriptionLabel
            // 
            this.SkinPackMenuEditorDescriptionLabel.BackColor = System.Drawing.Color.Transparent;
            this.SkinPackMenuEditorDescriptionLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.SkinPackMenuEditorDescriptionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.SkinPackMenuEditorDescriptionLabel.Location = new System.Drawing.Point(113, 112);
            this.SkinPackMenuEditorDescriptionLabel.Name = "SkinPackMenuEditorDescriptionLabel";
            this.SkinPackMenuEditorDescriptionLabel.Size = new System.Drawing.Size(657, 41);
            this.SkinPackMenuEditorDescriptionLabel.TabIndex = 35;
            this.SkinPackMenuEditorDescriptionLabel.Text = "Customize which skin packs from Bedrock Cosmos are shown in Minecraft\'s classic s" +
    "kins menu.";
            this.SkinPackMenuEditorDescriptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CapeMenuEditorDescriptionLabel
            // 
            this.CapeMenuEditorDescriptionLabel.BackColor = System.Drawing.Color.Transparent;
            this.CapeMenuEditorDescriptionLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.CapeMenuEditorDescriptionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.CapeMenuEditorDescriptionLabel.Location = new System.Drawing.Point(113, 37);
            this.CapeMenuEditorDescriptionLabel.Name = "CapeMenuEditorDescriptionLabel";
            this.CapeMenuEditorDescriptionLabel.Size = new System.Drawing.Size(661, 41);
            this.CapeMenuEditorDescriptionLabel.TabIndex = 34;
            this.CapeMenuEditorDescriptionLabel.Text = "Customize which capes from Bedrock Cosmos are shown in Minecraft\'s cape menu.";
            this.CapeMenuEditorDescriptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // SkinPackMenuEditorTitleLabel
            // 
            this.SkinPackMenuEditorTitleLabel.AutoSize = true;
            this.SkinPackMenuEditorTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.SkinPackMenuEditorTitleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SkinPackMenuEditorTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.SkinPackMenuEditorTitleLabel.Location = new System.Drawing.Point(10, 85);
            this.SkinPackMenuEditorTitleLabel.Name = "SkinPackMenuEditorTitleLabel";
            this.SkinPackMenuEditorTitleLabel.Size = new System.Drawing.Size(181, 21);
            this.SkinPackMenuEditorTitleLabel.TabIndex = 33;
            this.SkinPackMenuEditorTitleLabel.Text = "Skin Pack Menu Editor";
            // 
            // CapeMenuEditorTitleLabel
            // 
            this.CapeMenuEditorTitleLabel.AutoSize = true;
            this.CapeMenuEditorTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.CapeMenuEditorTitleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CapeMenuEditorTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.CapeMenuEditorTitleLabel.Location = new System.Drawing.Point(10, 10);
            this.CapeMenuEditorTitleLabel.Name = "CapeMenuEditorTitleLabel";
            this.CapeMenuEditorTitleLabel.Size = new System.Drawing.Size(146, 21);
            this.CapeMenuEditorTitleLabel.TabIndex = 32;
            this.CapeMenuEditorTitleLabel.Text = "Cape Menu Editor";
            // 
            // SkinPackMenuEditorButton
            // 
            this.SkinPackMenuEditorButton.BackColor = System.Drawing.Color.Transparent;
            this.SkinPackMenuEditorButton.ButtonImage = null;
            this.SkinPackMenuEditorButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.SkinPackMenuEditorButton.ButtonImageSize = new System.Drawing.Size(0, 0);
            this.SkinPackMenuEditorButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SkinPackMenuEditorButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.SkinPackMenuEditorButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.SkinPackMenuEditorButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.SkinPackMenuEditorButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.SkinPackMenuEditorButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.SkinPackMenuEditorButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.SkinPackMenuEditorButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.SkinPackMenuEditorButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.SkinPackMenuEditorButton.Location = new System.Drawing.Point(13, 117);
            this.SkinPackMenuEditorButton.Name = "SkinPackMenuEditorButton";
            this.SkinPackMenuEditorButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.SkinPackMenuEditorButton.NewMarkerOffset = new System.Drawing.Point(8, -8);
            this.SkinPackMenuEditorButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.SkinPackMenuEditorButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.SkinPackMenuEditorButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.SkinPackMenuEditorButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.SkinPackMenuEditorButton.Radius = 5;
            this.SkinPackMenuEditorButton.ShowDisabledState = false;
            this.SkinPackMenuEditorButton.Size = new System.Drawing.Size(90, 32);
            this.SkinPackMenuEditorButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.SkinPackMenuEditorButton.TabIndex = 31;
            this.SkinPackMenuEditorButton.Text = "Open";
            this.SkinPackMenuEditorButton.Click += new System.EventHandler(this.SkinPacksEditorButton_Click);
            // 
            // NewsDescriptionLabel
            // 
            this.NewsDescriptionLabel.BackColor = System.Drawing.Color.Transparent;
            this.NewsDescriptionLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.NewsDescriptionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.NewsDescriptionLabel.Location = new System.Drawing.Point(69, 409);
            this.NewsDescriptionLabel.Name = "NewsDescriptionLabel";
            this.NewsDescriptionLabel.Size = new System.Drawing.Size(707, 41);
            this.NewsDescriptionLabel.TabIndex = 25;
            this.NewsDescriptionLabel.Text = "When enabled, announcements about Bedrock Cosmos will be displayed in game. A cus" +
    "tom inbox section will also be shown to view announcements you have previously r" +
    "eceived.";
            this.NewsDescriptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CapeMenuEditorButton
            // 
            this.CapeMenuEditorButton.BackColor = System.Drawing.Color.Transparent;
            this.CapeMenuEditorButton.ButtonImage = null;
            this.CapeMenuEditorButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CapeMenuEditorButton.ButtonImageSize = new System.Drawing.Size(0, 0);
            this.CapeMenuEditorButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CapeMenuEditorButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.CapeMenuEditorButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.CapeMenuEditorButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.CapeMenuEditorButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.CapeMenuEditorButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.CapeMenuEditorButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.CapeMenuEditorButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.CapeMenuEditorButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.CapeMenuEditorButton.Location = new System.Drawing.Point(13, 42);
            this.CapeMenuEditorButton.Name = "CapeMenuEditorButton";
            this.CapeMenuEditorButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.CapeMenuEditorButton.NewMarkerOffset = new System.Drawing.Point(8, -8);
            this.CapeMenuEditorButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.CapeMenuEditorButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.CapeMenuEditorButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.CapeMenuEditorButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.CapeMenuEditorButton.Radius = 5;
            this.CapeMenuEditorButton.ShowDisabledState = false;
            this.CapeMenuEditorButton.Size = new System.Drawing.Size(90, 32);
            this.CapeMenuEditorButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.CapeMenuEditorButton.TabIndex = 30;
            this.CapeMenuEditorButton.Text = "Open";
            this.CapeMenuEditorButton.Click += new System.EventHandler(this.CapesEditorButton_Click);
            // 
            // NewsSwitch
            // 
            this.NewsSwitch.AutoSize = true;
            this.NewsSwitch.BackColor = System.Drawing.Color.Transparent;
            this.NewsSwitch.BaseColor = System.Drawing.Color.White;
            this.NewsSwitch.BaseOffColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.NewsSwitch.BaseOnColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.NewsSwitch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.NewsSwitch.Location = new System.Drawing.Point(14, 419);
            this.NewsSwitch.Name = "NewsSwitch";
            this.NewsSwitch.Size = new System.Drawing.Size(40, 20);
            this.NewsSwitch.TabIndex = 24;
            this.NewsSwitch.UseVisualStyleBackColor = false;
            this.NewsSwitch.CheckedChanged += new System.EventHandler(this.NewsSwitch_CheckedChanged);
            // 
            // BackgroundModeTitleLabel
            // 
            this.BackgroundModeTitleLabel.AutoSize = true;
            this.BackgroundModeTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.BackgroundModeTitleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackgroundModeTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.BackgroundModeTitleLabel.Location = new System.Drawing.Point(10, 160);
            this.BackgroundModeTitleLabel.Name = "BackgroundModeTitleLabel";
            this.BackgroundModeTitleLabel.Size = new System.Drawing.Size(150, 21);
            this.BackgroundModeTitleLabel.TabIndex = 13;
            this.BackgroundModeTitleLabel.Text = "Background Mode";
            // 
            // NewsTitleLabel
            // 
            this.NewsTitleLabel.AutoSize = true;
            this.NewsTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.NewsTitleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NewsTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.NewsTitleLabel.Location = new System.Drawing.Point(10, 385);
            this.NewsTitleLabel.Name = "NewsTitleLabel";
            this.NewsTitleLabel.Size = new System.Drawing.Size(52, 21);
            this.NewsTitleLabel.TabIndex = 23;
            this.NewsTitleLabel.Text = "News";
            // 
            // BackgroundModeSwitch
            // 
            this.BackgroundModeSwitch.AutoSize = true;
            this.BackgroundModeSwitch.BackColor = System.Drawing.Color.Transparent;
            this.BackgroundModeSwitch.BaseColor = System.Drawing.Color.White;
            this.BackgroundModeSwitch.BaseOffColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.BackgroundModeSwitch.BaseOnColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.BackgroundModeSwitch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BackgroundModeSwitch.Location = new System.Drawing.Point(14, 194);
            this.BackgroundModeSwitch.Name = "BackgroundModeSwitch";
            this.BackgroundModeSwitch.Size = new System.Drawing.Size(40, 20);
            this.BackgroundModeSwitch.TabIndex = 12;
            this.BackgroundModeSwitch.UseVisualStyleBackColor = false;
            this.BackgroundModeSwitch.CheckedChanged += new System.EventHandler(this.BackgroundModeToggle_CheckedChanged);
            // 
            // DiscordRichPresenceDescription
            // 
            this.DiscordRichPresenceDescription.BackColor = System.Drawing.Color.Transparent;
            this.DiscordRichPresenceDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.DiscordRichPresenceDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.DiscordRichPresenceDescription.Location = new System.Drawing.Point(69, 259);
            this.DiscordRichPresenceDescription.Name = "DiscordRichPresenceDescription";
            this.DiscordRichPresenceDescription.Size = new System.Drawing.Size(707, 41);
            this.DiscordRichPresenceDescription.TabIndex = 22;
            this.DiscordRichPresenceDescription.Text = "When enabled, Bedrock Cosmos will display as an activity on your Discord profile " +
    "while the launcher is open.";
            this.DiscordRichPresenceDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BackgroundModeDescriptionLabel
            // 
            this.BackgroundModeDescriptionLabel.BackColor = System.Drawing.Color.Transparent;
            this.BackgroundModeDescriptionLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackgroundModeDescriptionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.BackgroundModeDescriptionLabel.Location = new System.Drawing.Point(69, 184);
            this.BackgroundModeDescriptionLabel.Name = "BackgroundModeDescriptionLabel";
            this.BackgroundModeDescriptionLabel.Size = new System.Drawing.Size(707, 41);
            this.BackgroundModeDescriptionLabel.TabIndex = 14;
            this.BackgroundModeDescriptionLabel.Text = "When enabled, Bedrock Cosmos will minimize to the system tray instead of the task" +
    "bar. The proxy service will also automatically start/stop when Minecraft is open" +
    "ed/closed, respectively.";
            this.BackgroundModeDescriptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // DiscordRichPresenceLabel
            // 
            this.DiscordRichPresenceLabel.AutoSize = true;
            this.DiscordRichPresenceLabel.BackColor = System.Drawing.Color.Transparent;
            this.DiscordRichPresenceLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DiscordRichPresenceLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.DiscordRichPresenceLabel.Location = new System.Drawing.Point(10, 235);
            this.DiscordRichPresenceLabel.Name = "DiscordRichPresenceLabel";
            this.DiscordRichPresenceLabel.Size = new System.Drawing.Size(177, 21);
            this.DiscordRichPresenceLabel.TabIndex = 20;
            this.DiscordRichPresenceLabel.Text = "Discord Rich Presence";
            // 
            // LanguageTitleLabel
            // 
            this.LanguageTitleLabel.AutoSize = true;
            this.LanguageTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.LanguageTitleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LanguageTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.LanguageTitleLabel.Location = new System.Drawing.Point(10, 310);
            this.LanguageTitleLabel.Name = "LanguageTitleLabel";
            this.LanguageTitleLabel.Size = new System.Drawing.Size(85, 21);
            this.LanguageTitleLabel.TabIndex = 17;
            this.LanguageTitleLabel.Text = "Language";
            // 
            // DiscordRichPresenceSwitch
            // 
            this.DiscordRichPresenceSwitch.AutoSize = true;
            this.DiscordRichPresenceSwitch.BackColor = System.Drawing.Color.Transparent;
            this.DiscordRichPresenceSwitch.BaseColor = System.Drawing.Color.White;
            this.DiscordRichPresenceSwitch.BaseOffColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.DiscordRichPresenceSwitch.BaseOnColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.DiscordRichPresenceSwitch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DiscordRichPresenceSwitch.Location = new System.Drawing.Point(14, 269);
            this.DiscordRichPresenceSwitch.Name = "DiscordRichPresenceSwitch";
            this.DiscordRichPresenceSwitch.Size = new System.Drawing.Size(40, 20);
            this.DiscordRichPresenceSwitch.TabIndex = 21;
            this.DiscordRichPresenceSwitch.UseVisualStyleBackColor = false;
            this.DiscordRichPresenceSwitch.CheckedChanged += new System.EventHandler(this.DiscordRichPresenceSwitch_CheckedChanged);
            // 
            // LanguageDescriptionLabel
            // 
            this.LanguageDescriptionLabel.BackColor = System.Drawing.Color.Transparent;
            this.LanguageDescriptionLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.LanguageDescriptionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.LanguageDescriptionLabel.Location = new System.Drawing.Point(160, 341);
            this.LanguageDescriptionLabel.Name = "LanguageDescriptionLabel";
            this.LanguageDescriptionLabel.Size = new System.Drawing.Size(611, 32);
            this.LanguageDescriptionLabel.TabIndex = 18;
            this.LanguageDescriptionLabel.Text = "Change the language used in the Bedrock Cosmos Launcher.";
            this.LanguageDescriptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LanguageComboBox
            // 
            this.LanguageComboBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.LanguageComboBox.ColorA = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.LanguageComboBox.ColorB = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.LanguageComboBox.ColorC = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.LanguageComboBox.ColorD = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.LanguageComboBox.ColorE = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.LanguageComboBox.ColorF = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.LanguageComboBox.ColorG = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.LanguageComboBox.ColorH = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.LanguageComboBox.ColorI = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.LanguageComboBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LanguageComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.LanguageComboBox.DropDownHeight = 28;
            this.LanguageComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.LanguageComboBox.DropDownWidth = 135;
            this.LanguageComboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.LanguageComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.LanguageComboBox.FormattingEnabled = true;
            this.LanguageComboBox.HoverAccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.LanguageComboBox.HoverSelectionColor = System.Drawing.Color.Empty;
            this.LanguageComboBox.HoverTextColor = System.Drawing.Color.WhiteSmoke;
            this.LanguageComboBox.IntegralHeight = false;
            this.LanguageComboBox.ItemHeight = 26;
            this.LanguageComboBox.Items.AddRange(new object[] {
            "English"});
            this.LanguageComboBox.Location = new System.Drawing.Point(14, 342);
            this.LanguageComboBox.Name = "LanguageComboBox";
            this.LanguageComboBox.ScrollBarWidth = 12;
            this.LanguageComboBox.ScrollThumbColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.LanguageComboBox.ScrollThumbHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.LanguageComboBox.ScrollTrackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.LanguageComboBox.Size = new System.Drawing.Size(135, 32);
            this.LanguageComboBox.StartIndex = 0;
            this.LanguageComboBox.TabIndex = 19;
            this.LanguageComboBox.SelectedIndexChanged += new System.EventHandler(this.LanguageComboBox_SelectedIndexChanged);
            // 
            // MenuEditorPage
            // 
            this.MenuEditorPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.MenuEditorPage.Controls.Add(this.ShowMarketplacePassSkinPacksButton);
            this.MenuEditorPage.Controls.Add(this.ShowUnownedSkinPacksButton);
            this.MenuEditorPage.Controls.Add(this.ShowSkinPackAdsButton);
            this.MenuEditorPage.Controls.Add(this.PinSkinPacksToTopButton);
            this.MenuEditorPage.Controls.Add(this.EditorDescriptionPanel);
            this.MenuEditorPage.Controls.Add(this.EditorNamePanel);
            this.MenuEditorPage.Controls.Add(this.MarkAllAsSeenButton);
            this.MenuEditorPage.Controls.Add(this.NodeStatusLabel);
            this.MenuEditorPage.Controls.Add(this.AutoAddNewNodesButton);
            this.MenuEditorPage.Controls.Add(this.HdThumbnailsButton);
            this.MenuEditorPage.Controls.Add(this.ShowWarningDialogsButton);
            this.MenuEditorPage.Controls.Add(this.MultipleNodesIcon);
            this.MenuEditorPage.Controls.Add(this.ActiveNodePreview);
            this.MenuEditorPage.Controls.Add(this.ShowNodeIdsButton);
            this.MenuEditorPage.Controls.Add(this.ShowNodeCountButton);
            this.MenuEditorPage.Controls.Add(this.ImportMenuButton);
            this.MenuEditorPage.Controls.Add(this.SaveMenuButton);
            this.MenuEditorPage.Controls.Add(this.ExportMenuButton);
            this.MenuEditorPage.Controls.Add(this.RenameNodeButton);
            this.MenuEditorPage.Controls.Add(this.AddCategoryButton);
            this.MenuEditorPage.Controls.Add(this.NodeToBottomButton);
            this.MenuEditorPage.Controls.Add(this.NodeToTopButton);
            this.MenuEditorPage.Controls.Add(this.PasteNodeButton);
            this.MenuEditorPage.Controls.Add(this.CutNodeButton);
            this.MenuEditorPage.Controls.Add(this.CopyNodeButton);
            this.MenuEditorPage.Controls.Add(this.EditorTreeView);
            this.MenuEditorPage.Controls.Add(this.ResetNodesButton);
            this.MenuEditorPage.Controls.Add(this.RemoveNodeButton);
            this.MenuEditorPage.Controls.Add(this.AddNodeButton);
            this.MenuEditorPage.Controls.Add(this.NodeDownButton);
            this.MenuEditorPage.Controls.Add(this.NodeUpButton);
            this.MenuEditorPage.Controls.Add(this.EnableMenuItemToggle);
            this.MenuEditorPage.Controls.Add(this.MenuEditorBackButton);
            this.MenuEditorPage.Location = new System.Drawing.Point(4, 22);
            this.MenuEditorPage.Name = "MenuEditorPage";
            this.MenuEditorPage.Size = new System.Drawing.Size(816, 440);
            this.MenuEditorPage.TabIndex = 6;
            this.MenuEditorPage.Text = "Menu Editor";
            // 
            // ShowMarketplacePassSkinPacksButton
            // 
            this.ShowMarketplacePassSkinPacksButton.BackColor = System.Drawing.Color.Transparent;
            this.ShowMarketplacePassSkinPacksButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("ShowMarketplacePassSkinPacksButton.ButtonImage")));
            this.ShowMarketplacePassSkinPacksButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ShowMarketplacePassSkinPacksButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.ShowMarketplacePassSkinPacksButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ShowMarketplacePassSkinPacksButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ShowMarketplacePassSkinPacksButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ShowMarketplacePassSkinPacksButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ShowMarketplacePassSkinPacksButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowMarketplacePassSkinPacksButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowMarketplacePassSkinPacksButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowMarketplacePassSkinPacksButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowMarketplacePassSkinPacksButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.ShowMarketplacePassSkinPacksButton.Location = new System.Drawing.Point(15, 328);
            this.ShowMarketplacePassSkinPacksButton.MinimumSize = new System.Drawing.Size(30, 30);
            this.ShowMarketplacePassSkinPacksButton.Name = "ShowMarketplacePassSkinPacksButton";
            this.ShowMarketplacePassSkinPacksButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.ShowMarketplacePassSkinPacksButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowMarketplacePassSkinPacksButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.ShowMarketplacePassSkinPacksButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowMarketplacePassSkinPacksButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowMarketplacePassSkinPacksButton.Radius = 5;
            this.ShowMarketplacePassSkinPacksButton.Size = new System.Drawing.Size(32, 32);
            this.ShowMarketplacePassSkinPacksButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.ShowMarketplacePassSkinPacksButton.TabIndex = 51;
            this.ShowMarketplacePassSkinPacksButton.TooltipText = "Show Marketplace Pass Skin Packs In Game";
            this.ShowMarketplacePassSkinPacksButton.Click += new System.EventHandler(this.ShowMarketplacePassSkinPacksButton_Click);
            // 
            // ShowUnownedSkinPacksButton
            // 
            this.ShowUnownedSkinPacksButton.BackColor = System.Drawing.Color.Transparent;
            this.ShowUnownedSkinPacksButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("ShowUnownedSkinPacksButton.ButtonImage")));
            this.ShowUnownedSkinPacksButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ShowUnownedSkinPacksButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.ShowUnownedSkinPacksButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ShowUnownedSkinPacksButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ShowUnownedSkinPacksButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ShowUnownedSkinPacksButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ShowUnownedSkinPacksButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowUnownedSkinPacksButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowUnownedSkinPacksButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowUnownedSkinPacksButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowUnownedSkinPacksButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.ShowUnownedSkinPacksButton.Location = new System.Drawing.Point(15, 297);
            this.ShowUnownedSkinPacksButton.MinimumSize = new System.Drawing.Size(30, 30);
            this.ShowUnownedSkinPacksButton.Name = "ShowUnownedSkinPacksButton";
            this.ShowUnownedSkinPacksButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.ShowUnownedSkinPacksButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowUnownedSkinPacksButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.ShowUnownedSkinPacksButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowUnownedSkinPacksButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowUnownedSkinPacksButton.Radius = 5;
            this.ShowUnownedSkinPacksButton.Size = new System.Drawing.Size(32, 32);
            this.ShowUnownedSkinPacksButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.ShowUnownedSkinPacksButton.TabIndex = 50;
            this.ShowUnownedSkinPacksButton.TooltipText = "Show Unowned Skin Packs In Game";
            this.ShowUnownedSkinPacksButton.Click += new System.EventHandler(this.ShowUnownedSkinPacksButton_Click);
            // 
            // ShowSkinPackAdsButton
            // 
            this.ShowSkinPackAdsButton.BackColor = System.Drawing.Color.Transparent;
            this.ShowSkinPackAdsButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("ShowSkinPackAdsButton.ButtonImage")));
            this.ShowSkinPackAdsButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ShowSkinPackAdsButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.ShowSkinPackAdsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ShowSkinPackAdsButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ShowSkinPackAdsButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ShowSkinPackAdsButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ShowSkinPackAdsButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowSkinPackAdsButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowSkinPackAdsButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowSkinPackAdsButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowSkinPackAdsButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.ShowSkinPackAdsButton.Location = new System.Drawing.Point(15, 266);
            this.ShowSkinPackAdsButton.MinimumSize = new System.Drawing.Size(30, 30);
            this.ShowSkinPackAdsButton.Name = "ShowSkinPackAdsButton";
            this.ShowSkinPackAdsButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.ShowSkinPackAdsButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowSkinPackAdsButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.ShowSkinPackAdsButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowSkinPackAdsButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowSkinPackAdsButton.Radius = 5;
            this.ShowSkinPackAdsButton.Size = new System.Drawing.Size(32, 32);
            this.ShowSkinPackAdsButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.ShowSkinPackAdsButton.TabIndex = 49;
            this.ShowSkinPackAdsButton.TooltipText = "Show Skin Pack Ads In Game";
            this.ShowSkinPackAdsButton.Click += new System.EventHandler(this.ShowSkinPackAdsButton_Click);
            // 
            // PinSkinPacksToTopButton
            // 
            this.PinSkinPacksToTopButton.BackColor = System.Drawing.Color.Transparent;
            this.PinSkinPacksToTopButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("PinSkinPacksToTopButton.ButtonImage")));
            this.PinSkinPacksToTopButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.PinSkinPacksToTopButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.PinSkinPacksToTopButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PinSkinPacksToTopButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.PinSkinPacksToTopButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.PinSkinPacksToTopButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.PinSkinPacksToTopButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.PinSkinPacksToTopButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.PinSkinPacksToTopButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.PinSkinPacksToTopButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.PinSkinPacksToTopButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.PinSkinPacksToTopButton.Location = new System.Drawing.Point(15, 235);
            this.PinSkinPacksToTopButton.MinimumSize = new System.Drawing.Size(30, 30);
            this.PinSkinPacksToTopButton.Name = "PinSkinPacksToTopButton";
            this.PinSkinPacksToTopButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.PinSkinPacksToTopButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.PinSkinPacksToTopButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.PinSkinPacksToTopButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.PinSkinPacksToTopButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.PinSkinPacksToTopButton.Radius = 5;
            this.PinSkinPacksToTopButton.Size = new System.Drawing.Size(32, 32);
            this.PinSkinPacksToTopButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.PinSkinPacksToTopButton.TabIndex = 48;
            this.PinSkinPacksToTopButton.TooltipText = "Pin Bedrock Cosmos Skin Packs to Top In Game";
            this.PinSkinPacksToTopButton.Visible = false;
            this.PinSkinPacksToTopButton.Click += new System.EventHandler(this.PinSkinPacksToTopButton_Click);
            // 
            // EditorDescriptionPanel
            // 
            this.EditorDescriptionPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(22)))));
            this.EditorDescriptionPanel.Controls.Add(this.NodeRarityComboBox);
            this.EditorDescriptionPanel.Controls.Add(this.NodeUuidLabel);
            this.EditorDescriptionPanel.Location = new System.Drawing.Point(529, 315);
            this.EditorDescriptionPanel.Name = "EditorDescriptionPanel";
            this.EditorDescriptionPanel.Size = new System.Drawing.Size(271, 62);
            this.EditorDescriptionPanel.TabIndex = 47;
            // 
            // NodeRarityComboBox
            // 
            this.NodeRarityComboBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.NodeRarityComboBox.ColorA = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.NodeRarityComboBox.ColorB = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.NodeRarityComboBox.ColorC = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.NodeRarityComboBox.ColorD = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.NodeRarityComboBox.ColorE = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.NodeRarityComboBox.ColorF = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.NodeRarityComboBox.ColorG = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.NodeRarityComboBox.ColorH = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.NodeRarityComboBox.ColorI = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.NodeRarityComboBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.NodeRarityComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.NodeRarityComboBox.DropDownHeight = 158;
            this.NodeRarityComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.NodeRarityComboBox.DropDownWidth = 253;
            this.NodeRarityComboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.NodeRarityComboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.NodeRarityComboBox.FormattingEnabled = true;
            this.NodeRarityComboBox.HoverAccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.NodeRarityComboBox.HoverSelectionColor = System.Drawing.Color.Empty;
            this.NodeRarityComboBox.HoverTextColor = System.Drawing.Color.WhiteSmoke;
            this.NodeRarityComboBox.IntegralHeight = false;
            this.NodeRarityComboBox.ItemHeight = 26;
            this.NodeRarityComboBox.Items.AddRange(new object[] {
            "-",
            "Common",
            "Uncommon",
            "Rare",
            "Epic",
            "Legendary"});
            this.NodeRarityComboBox.Location = new System.Drawing.Point(9, 7);
            this.NodeRarityComboBox.Name = "NodeRarityComboBox";
            this.NodeRarityComboBox.ScrollBarWidth = 12;
            this.NodeRarityComboBox.ScrollThumbColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.NodeRarityComboBox.ScrollThumbHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.NodeRarityComboBox.ScrollTrackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.NodeRarityComboBox.Size = new System.Drawing.Size(253, 32);
            this.NodeRarityComboBox.StartIndex = 0;
            this.NodeRarityComboBox.TabIndex = 34;
            this.NodeRarityComboBox.SelectedIndexChanged += new System.EventHandler(this.NodeRarityComboBox_SelectedIndexChanged);
            // 
            // NodeUuidLabel
            // 
            this.NodeUuidLabel.BackColor = System.Drawing.Color.Transparent;
            this.NodeUuidLabel.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.NodeUuidLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.NodeUuidLabel.Location = new System.Drawing.Point(7, 46);
            this.NodeUuidLabel.Name = "NodeUuidLabel";
            this.NodeUuidLabel.Size = new System.Drawing.Size(257, 13);
            this.NodeUuidLabel.TabIndex = 41;
            this.NodeUuidLabel.Text = "00000000-0000-4000-0000-000000000000";
            this.NodeUuidLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.NodeUuidLabel.Visible = false;
            // 
            // EditorNamePanel
            // 
            this.EditorNamePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.EditorNamePanel.Controls.Add(this.NodeNameLabel);
            this.EditorNamePanel.Location = new System.Drawing.Point(529, 288);
            this.EditorNamePanel.Name = "EditorNamePanel";
            this.EditorNamePanel.Size = new System.Drawing.Size(271, 28);
            this.EditorNamePanel.TabIndex = 46;
            // 
            // NodeNameLabel
            // 
            this.NodeNameLabel.BackColor = System.Drawing.Color.Transparent;
            this.NodeNameLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.NodeNameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.NodeNameLabel.Location = new System.Drawing.Point(5, 3);
            this.NodeNameLabel.Name = "NodeNameLabel";
            this.NodeNameLabel.Size = new System.Drawing.Size(260, 20);
            this.NodeNameLabel.TabIndex = 16;
            this.NodeNameLabel.Text = "Name";
            this.NodeNameLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // MarkAllAsSeenButton
            // 
            this.MarkAllAsSeenButton.BackColor = System.Drawing.Color.Transparent;
            this.MarkAllAsSeenButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("MarkAllAsSeenButton.ButtonImage")));
            this.MarkAllAsSeenButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.MarkAllAsSeenButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.MarkAllAsSeenButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.MarkAllAsSeenButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.MarkAllAsSeenButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.MarkAllAsSeenButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MarkAllAsSeenButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.MarkAllAsSeenButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.MarkAllAsSeenButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.MarkAllAsSeenButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.MarkAllAsSeenButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.MarkAllAsSeenButton.Location = new System.Drawing.Point(147, 42);
            this.MarkAllAsSeenButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.MarkAllAsSeenButton.Name = "MarkAllAsSeenButton";
            this.MarkAllAsSeenButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.MarkAllAsSeenButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.MarkAllAsSeenButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.MarkAllAsSeenButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.MarkAllAsSeenButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.MarkAllAsSeenButton.Radius = 5;
            this.MarkAllAsSeenButton.Size = new System.Drawing.Size(32, 32);
            this.MarkAllAsSeenButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.MarkAllAsSeenButton.TabIndex = 45;
            this.MarkAllAsSeenButton.TooltipText = "Mark All as Seen";
            this.MarkAllAsSeenButton.Click += new System.EventHandler(this.MarkAllAsSeenButton_Click);
            // 
            // NodeStatusLabel
            // 
            this.NodeStatusLabel.BackColor = System.Drawing.Color.Transparent;
            this.NodeStatusLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.NodeStatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.NodeStatusLabel.Location = new System.Drawing.Point(538, 46);
            this.NodeStatusLabel.Name = "NodeStatusLabel";
            this.NodeStatusLabel.Size = new System.Drawing.Size(252, 81);
            this.NodeStatusLabel.TabIndex = 44;
            this.NodeStatusLabel.Text = "Status";
            this.NodeStatusLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.NodeStatusLabel.Visible = false;
            this.NodeStatusLabel.TextChanged += new System.EventHandler(this.NodeStatusLabel_TextChanged);
            // 
            // AutoAddNewNodesButton
            // 
            this.AutoAddNewNodesButton.BackColor = System.Drawing.Color.Transparent;
            this.AutoAddNewNodesButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("AutoAddNewNodesButton.ButtonImage")));
            this.AutoAddNewNodesButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.AutoAddNewNodesButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.AutoAddNewNodesButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AutoAddNewNodesButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.AutoAddNewNodesButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.AutoAddNewNodesButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AutoAddNewNodesButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.AutoAddNewNodesButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.AutoAddNewNodesButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.AutoAddNewNodesButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.AutoAddNewNodesButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.AutoAddNewNodesButton.Location = new System.Drawing.Point(15, 80);
            this.AutoAddNewNodesButton.MinimumSize = new System.Drawing.Size(30, 30);
            this.AutoAddNewNodesButton.Name = "AutoAddNewNodesButton";
            this.AutoAddNewNodesButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.AutoAddNewNodesButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.AutoAddNewNodesButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.AutoAddNewNodesButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.AutoAddNewNodesButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.AutoAddNewNodesButton.Radius = 5;
            this.AutoAddNewNodesButton.Size = new System.Drawing.Size(32, 32);
            this.AutoAddNewNodesButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.AutoAddNewNodesButton.TabIndex = 43;
            this.AutoAddNewNodesButton.TooltipText = "Automatically Add New Capes to Saved Menu";
            this.AutoAddNewNodesButton.Click += new System.EventHandler(this.AutoAddNewNodesButton_Click);
            // 
            // HdThumbnailsButton
            // 
            this.HdThumbnailsButton.BackColor = System.Drawing.Color.Transparent;
            this.HdThumbnailsButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("HdThumbnailsButton.ButtonImage")));
            this.HdThumbnailsButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.HdThumbnailsButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.HdThumbnailsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HdThumbnailsButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.HdThumbnailsButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.HdThumbnailsButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.HdThumbnailsButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.HdThumbnailsButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.HdThumbnailsButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.HdThumbnailsButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.HdThumbnailsButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.HdThumbnailsButton.Location = new System.Drawing.Point(15, 173);
            this.HdThumbnailsButton.MinimumSize = new System.Drawing.Size(30, 30);
            this.HdThumbnailsButton.Name = "HdThumbnailsButton";
            this.HdThumbnailsButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.HdThumbnailsButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.HdThumbnailsButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.HdThumbnailsButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.HdThumbnailsButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.HdThumbnailsButton.Radius = 5;
            this.HdThumbnailsButton.Size = new System.Drawing.Size(32, 32);
            this.HdThumbnailsButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.HdThumbnailsButton.TabIndex = 42;
            this.HdThumbnailsButton.TooltipText = "HD Thumbnails";
            this.HdThumbnailsButton.Click += new System.EventHandler(this.HDThumbnailsButton_Click);
            // 
            // ShowWarningDialogsButton
            // 
            this.ShowWarningDialogsButton.BackColor = System.Drawing.Color.Transparent;
            this.ShowWarningDialogsButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("ShowWarningDialogsButton.ButtonImage")));
            this.ShowWarningDialogsButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ShowWarningDialogsButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.ShowWarningDialogsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ShowWarningDialogsButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ShowWarningDialogsButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ShowWarningDialogsButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ShowWarningDialogsButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowWarningDialogsButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowWarningDialogsButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowWarningDialogsButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowWarningDialogsButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.ShowWarningDialogsButton.Location = new System.Drawing.Point(15, 142);
            this.ShowWarningDialogsButton.MinimumSize = new System.Drawing.Size(30, 30);
            this.ShowWarningDialogsButton.Name = "ShowWarningDialogsButton";
            this.ShowWarningDialogsButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.ShowWarningDialogsButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowWarningDialogsButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.ShowWarningDialogsButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowWarningDialogsButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowWarningDialogsButton.Radius = 5;
            this.ShowWarningDialogsButton.Size = new System.Drawing.Size(32, 32);
            this.ShowWarningDialogsButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.ShowWarningDialogsButton.TabIndex = 40;
            this.ShowWarningDialogsButton.TooltipText = "Show Warning Dialogs";
            this.ShowWarningDialogsButton.Click += new System.EventHandler(this.ShowWarningDialogsButton_Click);
            // 
            // MultipleNodesIcon
            // 
            this.MultipleNodesIcon.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("MultipleNodesIcon.BackgroundImage")));
            this.MultipleNodesIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.MultipleNodesIcon.Location = new System.Drawing.Point(729, 237);
            this.MultipleNodesIcon.Name = "MultipleNodesIcon";
            this.MultipleNodesIcon.Size = new System.Drawing.Size(20, 20);
            this.MultipleNodesIcon.TabIndex = 4;
            this.MultipleNodesIcon.TabStop = false;
            this.MultipleNodesIcon.Visible = false;
            // 
            // ActiveNodePreview
            // 
            this.ActiveNodePreview.BackColor = System.Drawing.Color.Transparent;
            this.ActiveNodePreview.ButtonImage = null;
            this.ActiveNodePreview.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ActiveNodePreview.ButtonImageSize = new System.Drawing.Size(110, 110);
            this.ActiveNodePreview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ActiveNodePreview.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ActiveNodePreview.Enabled = false;
            this.ActiveNodePreview.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ActiveNodePreview.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ActiveNodePreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ActiveNodePreview.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ActiveNodePreview.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ActiveNodePreview.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ActiveNodePreview.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.ActiveNodePreview.Location = new System.Drawing.Point(600, 130);
            this.ActiveNodePreview.MinimumSize = new System.Drawing.Size(10, 10);
            this.ActiveNodePreview.Name = "ActiveNodePreview";
            this.ActiveNodePreview.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.ActiveNodePreview.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ActiveNodePreview.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.ActiveNodePreview.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ActiveNodePreview.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ActiveNodePreview.Radius = 5;
            this.ActiveNodePreview.ScaleImageWithDpi = true;
            this.ActiveNodePreview.ShowDisabledState = false;
            this.ActiveNodePreview.Size = new System.Drawing.Size(128, 128);
            this.ActiveNodePreview.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.ActiveNodePreview.TabIndex = 39;
            // 
            // ShowNodeIdsButton
            // 
            this.ShowNodeIdsButton.BackColor = System.Drawing.Color.Transparent;
            this.ShowNodeIdsButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("ShowNodeIdsButton.ButtonImage")));
            this.ShowNodeIdsButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ShowNodeIdsButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.ShowNodeIdsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ShowNodeIdsButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ShowNodeIdsButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ShowNodeIdsButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ShowNodeIdsButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowNodeIdsButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowNodeIdsButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowNodeIdsButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowNodeIdsButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.ShowNodeIdsButton.Location = new System.Drawing.Point(15, 204);
            this.ShowNodeIdsButton.MinimumSize = new System.Drawing.Size(30, 30);
            this.ShowNodeIdsButton.Name = "ShowNodeIdsButton";
            this.ShowNodeIdsButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.ShowNodeIdsButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowNodeIdsButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.ShowNodeIdsButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowNodeIdsButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowNodeIdsButton.Radius = 5;
            this.ShowNodeIdsButton.Size = new System.Drawing.Size(32, 32);
            this.ShowNodeIdsButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.ShowNodeIdsButton.TabIndex = 38;
            this.ShowNodeIdsButton.TooltipText = "Show Node UUIDs";
            this.ShowNodeIdsButton.Click += new System.EventHandler(this.ShowNodeIdsButton_Click);
            // 
            // ShowNodeCountButton
            // 
            this.ShowNodeCountButton.BackColor = System.Drawing.Color.Transparent;
            this.ShowNodeCountButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("ShowNodeCountButton.ButtonImage")));
            this.ShowNodeCountButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ShowNodeCountButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.ShowNodeCountButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ShowNodeCountButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ShowNodeCountButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ShowNodeCountButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ShowNodeCountButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowNodeCountButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowNodeCountButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowNodeCountButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowNodeCountButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.ShowNodeCountButton.Location = new System.Drawing.Point(15, 111);
            this.ShowNodeCountButton.MinimumSize = new System.Drawing.Size(30, 30);
            this.ShowNodeCountButton.Name = "ShowNodeCountButton";
            this.ShowNodeCountButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.ShowNodeCountButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowNodeCountButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.ShowNodeCountButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ShowNodeCountButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ShowNodeCountButton.Radius = 5;
            this.ShowNodeCountButton.Size = new System.Drawing.Size(32, 32);
            this.ShowNodeCountButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.ShowNodeCountButton.TabIndex = 37;
            this.ShowNodeCountButton.TooltipText = "Show Total Nodes";
            this.ShowNodeCountButton.Click += new System.EventHandler(this.ShowNodeCountButton_Click);
            // 
            // ImportMenuButton
            // 
            this.ImportMenuButton.BackColor = System.Drawing.Color.Transparent;
            this.ImportMenuButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("ImportMenuButton.ButtonImage")));
            this.ImportMenuButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ImportMenuButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.ImportMenuButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ImportMenuButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ImportMenuButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ImportMenuButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ImportMenuButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ImportMenuButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ImportMenuButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ImportMenuButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ImportMenuButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.ImportMenuButton.Location = new System.Drawing.Point(116, 42);
            this.ImportMenuButton.MinimumSize = new System.Drawing.Size(30, 30);
            this.ImportMenuButton.Name = "ImportMenuButton";
            this.ImportMenuButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.ImportMenuButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ImportMenuButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.ImportMenuButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ImportMenuButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ImportMenuButton.Radius = 5;
            this.ImportMenuButton.Size = new System.Drawing.Size(32, 32);
            this.ImportMenuButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.ImportMenuButton.TabIndex = 36;
            this.ImportMenuButton.TooltipText = "Import";
            this.ImportMenuButton.Click += new System.EventHandler(this.ImportMenuButton_Click);
            // 
            // SaveMenuButton
            // 
            this.SaveMenuButton.BackColor = System.Drawing.Color.Transparent;
            this.SaveMenuButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("SaveMenuButton.ButtonImage")));
            this.SaveMenuButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.SaveMenuButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.SaveMenuButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SaveMenuButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.SaveMenuButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.SaveMenuButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.SaveMenuButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.SaveMenuButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.SaveMenuButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.SaveMenuButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.SaveMenuButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.SaveMenuButton.Location = new System.Drawing.Point(54, 42);
            this.SaveMenuButton.MinimumSize = new System.Drawing.Size(30, 30);
            this.SaveMenuButton.Name = "SaveMenuButton";
            this.SaveMenuButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.SaveMenuButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.SaveMenuButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.SaveMenuButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.SaveMenuButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.SaveMenuButton.Radius = 5;
            this.SaveMenuButton.Size = new System.Drawing.Size(32, 32);
            this.SaveMenuButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.SaveMenuButton.TabIndex = 35;
            this.SaveMenuButton.TooltipText = "Save";
            this.SaveMenuButton.Click += new System.EventHandler(this.SaveMenuButton_Click);
            // 
            // ExportMenuButton
            // 
            this.ExportMenuButton.BackColor = System.Drawing.Color.Transparent;
            this.ExportMenuButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("ExportMenuButton.ButtonImage")));
            this.ExportMenuButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ExportMenuButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.ExportMenuButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ExportMenuButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ExportMenuButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ExportMenuButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ExportMenuButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ExportMenuButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ExportMenuButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ExportMenuButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ExportMenuButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.ExportMenuButton.Location = new System.Drawing.Point(85, 42);
            this.ExportMenuButton.MinimumSize = new System.Drawing.Size(30, 30);
            this.ExportMenuButton.Name = "ExportMenuButton";
            this.ExportMenuButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.ExportMenuButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ExportMenuButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.ExportMenuButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ExportMenuButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ExportMenuButton.Radius = 5;
            this.ExportMenuButton.Size = new System.Drawing.Size(32, 32);
            this.ExportMenuButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.ExportMenuButton.TabIndex = 33;
            this.ExportMenuButton.TooltipText = "Export";
            this.ExportMenuButton.Click += new System.EventHandler(this.ExportMenuButton_Click);
            // 
            // RenameNodeButton
            // 
            this.RenameNodeButton.BackColor = System.Drawing.Color.Transparent;
            this.RenameNodeButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.RenameNodeButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("RenameNodeButton.ButtonImage")));
            this.RenameNodeButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.RenameNodeButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.RenameNodeButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RenameNodeButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.RenameNodeButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.RenameNodeButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.RenameNodeButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.RenameNodeButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.RenameNodeButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.RenameNodeButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.RenameNodeButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.RenameNodeButton.Location = new System.Drawing.Point(428, 42);
            this.RenameNodeButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.RenameNodeButton.Name = "RenameNodeButton";
            this.RenameNodeButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.RenameNodeButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.RenameNodeButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.RenameNodeButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.RenameNodeButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.RenameNodeButton.Radius = 3;
            this.RenameNodeButton.Size = new System.Drawing.Size(32, 32);
            this.RenameNodeButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.RenameNodeButton.TabIndex = 32;
            this.RenameNodeButton.TooltipText = "Rename";
            this.RenameNodeButton.Click += new System.EventHandler(this.RenameNodeButton_Click);
            // 
            // AddCategoryButton
            // 
            this.AddCategoryButton.BackColor = System.Drawing.Color.Transparent;
            this.AddCategoryButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("AddCategoryButton.ButtonImage")));
            this.AddCategoryButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.AddCategoryButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.AddCategoryButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddCategoryButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.AddCategoryButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.AddCategoryButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AddCategoryButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.AddCategoryButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.AddCategoryButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.AddCategoryButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.AddCategoryButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.AddCategoryButton.Location = new System.Drawing.Point(335, 42);
            this.AddCategoryButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.AddCategoryButton.Name = "AddCategoryButton";
            this.AddCategoryButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.AddCategoryButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.AddCategoryButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.AddCategoryButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.AddCategoryButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.AddCategoryButton.Radius = 5;
            this.AddCategoryButton.Size = new System.Drawing.Size(32, 32);
            this.AddCategoryButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.AddCategoryButton.TabIndex = 29;
            this.AddCategoryButton.TooltipText = "Add Category";
            this.AddCategoryButton.Click += new System.EventHandler(this.AddCategoryButton_Click);
            // 
            // NodeToBottomButton
            // 
            this.NodeToBottomButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.NodeToBottomButton.BackColor = System.Drawing.Color.Transparent;
            this.NodeToBottomButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("NodeToBottomButton.BackgroundImage")));
            this.NodeToBottomButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.NodeToBottomButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.NodeToBottomButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.NodeToBottomButton.FlatAppearance.BorderSize = 0;
            this.NodeToBottomButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.NodeToBottomButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.NodeToBottomButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.NodeToBottomButton.Location = new System.Drawing.Point(341, 391);
            this.NodeToBottomButton.Name = "NodeToBottomButton";
            this.NodeToBottomButton.Size = new System.Drawing.Size(25, 25);
            this.NodeToBottomButton.TabIndex = 28;
            this.NodeToBottomButton.UseVisualStyleBackColor = false;
            this.NodeToBottomButton.Click += new System.EventHandler(this.NodeToBottomButton_Click);
            // 
            // NodeToTopButton
            // 
            this.NodeToTopButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.NodeToTopButton.BackColor = System.Drawing.Color.Transparent;
            this.NodeToTopButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("NodeToTopButton.BackgroundImage")));
            this.NodeToTopButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.NodeToTopButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.NodeToTopButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.NodeToTopButton.FlatAppearance.BorderSize = 0;
            this.NodeToTopButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.NodeToTopButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.NodeToTopButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.NodeToTopButton.Location = new System.Drawing.Point(211, 391);
            this.NodeToTopButton.Name = "NodeToTopButton";
            this.NodeToTopButton.Size = new System.Drawing.Size(25, 25);
            this.NodeToTopButton.TabIndex = 27;
            this.NodeToTopButton.UseVisualStyleBackColor = false;
            this.NodeToTopButton.Click += new System.EventHandler(this.NodeToTopButton_Click);
            // 
            // PasteNodeButton
            // 
            this.PasteNodeButton.BackColor = System.Drawing.Color.Transparent;
            this.PasteNodeButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("PasteNodeButton.ButtonImage")));
            this.PasteNodeButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.PasteNodeButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.PasteNodeButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PasteNodeButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.PasteNodeButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.PasteNodeButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.PasteNodeButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.PasteNodeButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.PasteNodeButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.PasteNodeButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.PasteNodeButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.PasteNodeButton.Location = new System.Drawing.Point(397, 42);
            this.PasteNodeButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.PasteNodeButton.Name = "PasteNodeButton";
            this.PasteNodeButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.PasteNodeButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.PasteNodeButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.PasteNodeButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.PasteNodeButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.PasteNodeButton.Radius = 3;
            this.PasteNodeButton.Size = new System.Drawing.Size(32, 32);
            this.PasteNodeButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.PasteNodeButton.TabIndex = 26;
            this.PasteNodeButton.TooltipText = "Paste";
            this.PasteNodeButton.Click += new System.EventHandler(this.PasteNodeButton_Click);
            // 
            // CutNodeButton
            // 
            this.CutNodeButton.BackColor = System.Drawing.Color.Transparent;
            this.CutNodeButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("CutNodeButton.ButtonImage")));
            this.CutNodeButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CutNodeButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.CutNodeButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CutNodeButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.CutNodeButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.CutNodeButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.CutNodeButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.CutNodeButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.CutNodeButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.CutNodeButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.CutNodeButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.CutNodeButton.Location = new System.Drawing.Point(366, 42);
            this.CutNodeButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.CutNodeButton.Name = "CutNodeButton";
            this.CutNodeButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.CutNodeButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.CutNodeButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.CutNodeButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.CutNodeButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.CutNodeButton.Radius = 3;
            this.CutNodeButton.Size = new System.Drawing.Size(32, 32);
            this.CutNodeButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.CutNodeButton.TabIndex = 25;
            this.CutNodeButton.TooltipText = "Cut";
            this.CutNodeButton.Click += new System.EventHandler(this.CutNodeButton_Click);
            // 
            // CopyNodeButton
            // 
            this.CopyNodeButton.BackColor = System.Drawing.Color.Transparent;
            this.CopyNodeButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("CopyNodeButton.ButtonImage")));
            this.CopyNodeButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CopyNodeButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.CopyNodeButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CopyNodeButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.CopyNodeButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.CopyNodeButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.CopyNodeButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.CopyNodeButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.CopyNodeButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.CopyNodeButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.CopyNodeButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.CopyNodeButton.Location = new System.Drawing.Point(273, 42);
            this.CopyNodeButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.CopyNodeButton.Name = "CopyNodeButton";
            this.CopyNodeButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.CopyNodeButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.CopyNodeButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.CopyNodeButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.CopyNodeButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.CopyNodeButton.Radius = 5;
            this.CopyNodeButton.Size = new System.Drawing.Size(32, 32);
            this.CopyNodeButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.CopyNodeButton.TabIndex = 24;
            this.CopyNodeButton.TooltipText = "Copy";
            this.CopyNodeButton.Visible = false;
            this.CopyNodeButton.Click += new System.EventHandler(this.CopyNodeButton_Click);
            // 
            // EditorTreeView
            // 
            this.EditorTreeView.AllowCopying = false;
            this.EditorTreeView.AutoExpandCategoryOnInsert = false;
            this.EditorTreeView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.EditorTreeView.CommonRarityColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.EditorTreeView.CornerRadius = 8;
            this.EditorTreeView.DragThreshold = 4;
            this.EditorTreeView.DropIndicatorColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.EditorTreeView.EnabledHighlightColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.EditorTreeView.EpicRarityColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(73)))), ((int)(((byte)(214)))));
            this.EditorTreeView.GenerateNewIdOnCopy = true;
            this.EditorTreeView.HeaderHeight = 30;
            this.EditorTreeView.HeaderTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.EditorTreeView.HideDisabledContextMenuItems = false;
            this.EditorTreeView.HideNoRarityOption = true;
            this.EditorTreeView.IdleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(22)))));
            this.EditorTreeView.IdleBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.EditorTreeView.ItemLabelHeight = 16;
            this.EditorTreeView.ItemPadding = 10;
            this.EditorTreeView.ItemTitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.EditorTreeView.LegendaryRarityColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(180)))), ((int)(((byte)(30)))));
            this.EditorTreeView.Location = new System.Drawing.Point(54, 80);
            this.EditorTreeView.MenuAccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.EditorTreeView.MenuBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.EditorTreeView.MenuBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.EditorTreeView.MenuDisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.EditorTreeView.MenuHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.EditorTreeView.MenuTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.EditorTreeView.Name = "EditorTreeView";
            this.EditorTreeView.NewMarker = BedrockCosmos.App.UI.NewMarkerMode.UntilClicked;
            this.EditorTreeView.PastePlacement = BedrockCosmos.App.UI.ImageTreeView.PastePosition.Left;
            this.EditorTreeView.RareRarityColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(120)))), ((int)(((byte)(246)))));
            this.EditorTreeView.RenameBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.EditorTreeView.RenameTextColor = System.Drawing.Color.White;
            this.EditorTreeView.SearchBarBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.EditorTreeView.SearchBarBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.EditorTreeView.SearchBarIconColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.EditorTreeView.SearchBarTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.EditorTreeView.SearchDebounceMilliseconds = 175;
            this.EditorTreeView.SelectedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.EditorTreeView.SelectedHeaderTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.EditorTreeView.ShowItemCountInHeader = true;
            this.EditorTreeView.Size = new System.Drawing.Size(468, 297);
            this.EditorTreeView.TabIndex = 23;
            this.EditorTreeView.Text = "CapeTreeView";
            this.EditorTreeView.ThumbColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.EditorTreeView.ThumbHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.EditorTreeView.TrackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.EditorTreeView.UncommonRarityColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.EditorTreeView.SelectionChanged += new System.EventHandler(this.CapeTreeView_SelectionChanged);
            this.EditorTreeView.AfterRename += new System.EventHandler<BedrockCosmos.App.UI.RenameEventArgs>(this.CapeTreeView_AfterRename);
            this.EditorTreeView.BeforeDelete += new System.EventHandler<BedrockCosmos.App.UI.NodesCancelEventArgs>(this.CapeTreeView_BeforeDelete);
            this.EditorTreeView.AfterDelete += new System.EventHandler<BedrockCosmos.App.UI.NodesEventArgs>(this.CapeTreeView_AfterDelete);
            // 
            // ResetNodesButton
            // 
            this.ResetNodesButton.BackColor = System.Drawing.Color.Transparent;
            this.ResetNodesButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("ResetNodesButton.ButtonImage")));
            this.ResetNodesButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ResetNodesButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.ResetNodesButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ResetNodesButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ResetNodesButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ResetNodesButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ResetNodesButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ResetNodesButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ResetNodesButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ResetNodesButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ResetNodesButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.ResetNodesButton.Location = new System.Drawing.Point(490, 42);
            this.ResetNodesButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.ResetNodesButton.Name = "ResetNodesButton";
            this.ResetNodesButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.ResetNodesButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ResetNodesButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.ResetNodesButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ResetNodesButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ResetNodesButton.Radius = 5;
            this.ResetNodesButton.Size = new System.Drawing.Size(32, 32);
            this.ResetNodesButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.ResetNodesButton.TabIndex = 22;
            this.ResetNodesButton.TooltipText = "Reset All";
            this.ResetNodesButton.Click += new System.EventHandler(this.ResetNodesButton_Click);
            // 
            // RemoveNodeButton
            // 
            this.RemoveNodeButton.BackColor = System.Drawing.Color.Transparent;
            this.RemoveNodeButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("RemoveNodeButton.ButtonImage")));
            this.RemoveNodeButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.RemoveNodeButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.RemoveNodeButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RemoveNodeButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.RemoveNodeButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.RemoveNodeButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.RemoveNodeButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.RemoveNodeButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.RemoveNodeButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.RemoveNodeButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.RemoveNodeButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.RemoveNodeButton.Location = new System.Drawing.Point(459, 42);
            this.RemoveNodeButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.RemoveNodeButton.Name = "RemoveNodeButton";
            this.RemoveNodeButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.RemoveNodeButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.RemoveNodeButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.RemoveNodeButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.RemoveNodeButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.RemoveNodeButton.Radius = 5;
            this.RemoveNodeButton.Size = new System.Drawing.Size(32, 32);
            this.RemoveNodeButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.RemoveNodeButton.TabIndex = 21;
            this.RemoveNodeButton.TooltipText = "Delete";
            this.RemoveNodeButton.Click += new System.EventHandler(this.RemoveNodeButton_Click);
            // 
            // AddNodeButton
            // 
            this.AddNodeButton.BackColor = System.Drawing.Color.Transparent;
            this.AddNodeButton.ButtonImage = ((System.Drawing.Image)(resources.GetObject("AddNodeButton.ButtonImage")));
            this.AddNodeButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.AddNodeButton.ButtonImageSize = new System.Drawing.Size(24, 24);
            this.AddNodeButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddNodeButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.AddNodeButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.AddNodeButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AddNodeButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.AddNodeButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.AddNodeButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.AddNodeButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.AddNodeButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.AddNodeButton.Location = new System.Drawing.Point(304, 42);
            this.AddNodeButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.AddNodeButton.Name = "AddNodeButton";
            this.AddNodeButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.AddNodeButton.NewMarkerOffset = new System.Drawing.Point(8, -8);
            this.AddNodeButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.AddNodeButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.AddNodeButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.AddNodeButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.AddNodeButton.Radius = 5;
            this.AddNodeButton.Size = new System.Drawing.Size(32, 32);
            this.AddNodeButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.AddNodeButton.TabIndex = 20;
            this.AddNodeButton.TooltipText = "Add Node";
            this.AddNodeButton.Click += new System.EventHandler(this.AddNodeButton_Click);
            // 
            // NodeDownButton
            // 
            this.NodeDownButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.NodeDownButton.BackColor = System.Drawing.Color.Transparent;
            this.NodeDownButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("NodeDownButton.BackgroundImage")));
            this.NodeDownButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.NodeDownButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.NodeDownButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.NodeDownButton.FlatAppearance.BorderSize = 0;
            this.NodeDownButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.NodeDownButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.NodeDownButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.NodeDownButton.Location = new System.Drawing.Point(301, 391);
            this.NodeDownButton.Name = "NodeDownButton";
            this.NodeDownButton.Size = new System.Drawing.Size(25, 25);
            this.NodeDownButton.TabIndex = 18;
            this.NodeDownButton.UseVisualStyleBackColor = false;
            this.NodeDownButton.Click += new System.EventHandler(this.NodeDownButton_Click);
            // 
            // NodeUpButton
            // 
            this.NodeUpButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.NodeUpButton.BackColor = System.Drawing.Color.Transparent;
            this.NodeUpButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("NodeUpButton.BackgroundImage")));
            this.NodeUpButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.NodeUpButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.NodeUpButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.NodeUpButton.FlatAppearance.BorderSize = 0;
            this.NodeUpButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.NodeUpButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.NodeUpButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.NodeUpButton.Location = new System.Drawing.Point(251, 391);
            this.NodeUpButton.Name = "NodeUpButton";
            this.NodeUpButton.Size = new System.Drawing.Size(25, 25);
            this.NodeUpButton.TabIndex = 17;
            this.NodeUpButton.UseVisualStyleBackColor = false;
            this.NodeUpButton.Click += new System.EventHandler(this.NodeUpButton_Click);
            // 
            // EnableMenuItemToggle
            // 
            this.EnableMenuItemToggle.AutoSize = true;
            this.EnableMenuItemToggle.BackColor = System.Drawing.Color.Transparent;
            this.EnableMenuItemToggle.BaseColor = System.Drawing.Color.White;
            this.EnableMenuItemToggle.BaseOffColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.EnableMenuItemToggle.BaseOnColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.EnableMenuItemToggle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.EnableMenuItemToggle.Location = new System.Drawing.Point(13, 48);
            this.EnableMenuItemToggle.Name = "EnableMenuItemToggle";
            this.EnableMenuItemToggle.Size = new System.Drawing.Size(40, 20);
            this.EnableMenuItemToggle.TabIndex = 14;
            this.EnableMenuItemToggle.UseVisualStyleBackColor = false;
            this.EnableMenuItemToggle.Visible = false;
            this.EnableMenuItemToggle.Click += new System.EventHandler(this.EnableMenuItemToggle_Click);
            // 
            // MenuEditorBackButton
            // 
            this.MenuEditorBackButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.MenuEditorBackButton.BackColor = System.Drawing.Color.Transparent;
            this.MenuEditorBackButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("MenuEditorBackButton.BackgroundImage")));
            this.MenuEditorBackButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.MenuEditorBackButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.MenuEditorBackButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.MenuEditorBackButton.FlatAppearance.BorderSize = 0;
            this.MenuEditorBackButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.MenuEditorBackButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.MenuEditorBackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MenuEditorBackButton.Location = new System.Drawing.Point(17, 394);
            this.MenuEditorBackButton.Name = "MenuEditorBackButton";
            this.MenuEditorBackButton.Size = new System.Drawing.Size(25, 25);
            this.MenuEditorBackButton.TabIndex = 5;
            this.MenuEditorBackButton.UseVisualStyleBackColor = false;
            this.MenuEditorBackButton.Click += new System.EventHandler(this.SettingsButton_Click);
            // 
            // UpdatePage
            // 
            this.UpdatePage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.UpdatePage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.UpdatePage.Controls.Add(this.ChangelogLabel);
            this.UpdatePage.Controls.Add(this.UpdateLabel);
            this.UpdatePage.Controls.Add(this.CancelUpdateButton);
            this.UpdatePage.Controls.Add(this.UpdateButton);
            this.UpdatePage.Location = new System.Drawing.Point(4, 22);
            this.UpdatePage.Name = "UpdatePage";
            this.UpdatePage.Size = new System.Drawing.Size(816, 440);
            this.UpdatePage.TabIndex = 4;
            this.UpdatePage.Text = "Update";
            // 
            // ChangelogLabel
            // 
            this.ChangelogLabel.ActiveLinkColor = System.Drawing.Color.Cyan;
            this.ChangelogLabel.BackColor = System.Drawing.Color.Transparent;
            this.ChangelogLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ChangelogLabel.LinkColor = System.Drawing.Color.LightSkyBlue;
            this.ChangelogLabel.Location = new System.Drawing.Point(334, 220);
            this.ChangelogLabel.Name = "ChangelogLabel";
            this.ChangelogLabel.Size = new System.Drawing.Size(133, 36);
            this.ChangelogLabel.TabIndex = 13;
            this.ChangelogLabel.TabStop = true;
            this.ChangelogLabel.Text = "Changelog";
            this.ChangelogLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ChangelogLabel.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.ChangelogLabel.Click += new System.EventHandler(this.ChangelogLabel_Click);
            // 
            // UpdateLabel
            // 
            this.UpdateLabel.BackColor = System.Drawing.Color.Transparent;
            this.UpdateLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.UpdateLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.UpdateLabel.Location = new System.Drawing.Point(180, 124);
            this.UpdateLabel.Name = "UpdateLabel";
            this.UpdateLabel.Size = new System.Drawing.Size(440, 93);
            this.UpdateLabel.TabIndex = 11;
            this.UpdateLabel.Text = "A new update is available for the Bedrock Cosmos Launcher!\r\n\r\nSelect \"Update\" to " +
    "begin the installation.\r\n\r\n\r\n\r\n";
            this.UpdateLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // CancelUpdateButton
            // 
            this.CancelUpdateButton.BackColor = System.Drawing.Color.Transparent;
            this.CancelUpdateButton.ButtonImage = null;
            this.CancelUpdateButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.CancelUpdateButton.ButtonImageSize = new System.Drawing.Size(0, 0);
            this.CancelUpdateButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CancelUpdateButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.CancelUpdateButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.CancelUpdateButton.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.CancelUpdateButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.CancelUpdateButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.CancelUpdateButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.CancelUpdateButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.CancelUpdateButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.CancelUpdateButton.Location = new System.Drawing.Point(412, 283);
            this.CancelUpdateButton.MinimumSize = new System.Drawing.Size(144, 47);
            this.CancelUpdateButton.Name = "CancelUpdateButton";
            this.CancelUpdateButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.CancelUpdateButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.CancelUpdateButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.CancelUpdateButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.CancelUpdateButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.CancelUpdateButton.Radius = 5;
            this.CancelUpdateButton.Size = new System.Drawing.Size(144, 57);
            this.CancelUpdateButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.CancelUpdateButton.TabIndex = 12;
            this.CancelUpdateButton.Text = "Cancel";
            this.CancelUpdateButton.Click += new System.EventHandler(this.ReturnToHomeScreen);
            // 
            // UpdateButton
            // 
            this.UpdateButton.BackColor = System.Drawing.Color.Transparent;
            this.UpdateButton.ButtonImage = null;
            this.UpdateButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.UpdateButton.ButtonImageSize = new System.Drawing.Size(0, 0);
            this.UpdateButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.UpdateButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.UpdateButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.UpdateButton.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.UpdateButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.UpdateButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.UpdateButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.UpdateButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.UpdateButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.UpdateButton.Location = new System.Drawing.Point(245, 283);
            this.UpdateButton.MinimumSize = new System.Drawing.Size(144, 47);
            this.UpdateButton.Name = "UpdateButton";
            this.UpdateButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.UpdateButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.UpdateButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.UpdateButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.UpdateButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.UpdateButton.Radius = 5;
            this.UpdateButton.Size = new System.Drawing.Size(144, 57);
            this.UpdateButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.UpdateButton.TabIndex = 10;
            this.UpdateButton.Text = "Update";
            this.UpdateButton.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // DevPage
            // 
            this.DevPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.DevPage.Controls.Add(this.GetMissingTextsButton);
            this.DevPage.Controls.Add(this.ResetResponseUpdatesButton);
            this.DevPage.Controls.Add(this.ClearSyncStatesButton);
            this.DevPage.Controls.Add(this.PortNumberUpDown);
            this.DevPage.Controls.Add(this.PortNumberLabel);
            this.DevPage.Controls.Add(this.DetailedLoggingLabel);
            this.DevPage.Controls.Add(this.DevBackButton);
            this.DevPage.Controls.Add(this.DevConsole);
            this.DevPage.Controls.Add(this.EnableLoggingLabel);
            this.DevPage.Controls.Add(this.DownloadZipProgressLabel);
            this.DevPage.Controls.Add(this.DetailedLoggingSwitch);
            this.DevPage.Controls.Add(this.FixProxyHangButton);
            this.DevPage.Controls.Add(this.ResetNewsButton);
            this.DevPage.Controls.Add(this.DisableDevMenuButton);
            this.DevPage.Controls.Add(this.ClearLogsButton);
            this.DevPage.Controls.Add(this.EnableLoggingSwitch);
            this.DevPage.Controls.Add(this.DownloadZipButton);
            this.DevPage.Controls.Add(this.ExportLogsButton);
            this.DevPage.Location = new System.Drawing.Point(4, 22);
            this.DevPage.Name = "DevPage";
            this.DevPage.Size = new System.Drawing.Size(816, 440);
            this.DevPage.TabIndex = 2;
            this.DevPage.Text = "Dev";
            // 
            // GetMissingTextsButton
            // 
            this.GetMissingTextsButton.BackColor = System.Drawing.Color.Transparent;
            this.GetMissingTextsButton.ButtonImage = null;
            this.GetMissingTextsButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.GetMissingTextsButton.ButtonImageSize = new System.Drawing.Size(0, 0);
            this.GetMissingTextsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.GetMissingTextsButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.GetMissingTextsButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.GetMissingTextsButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.GetMissingTextsButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.GetMissingTextsButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.GetMissingTextsButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.GetMissingTextsButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.GetMissingTextsButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.GetMissingTextsButton.Location = new System.Drawing.Point(19, 168);
            this.GetMissingTextsButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.GetMissingTextsButton.Name = "GetMissingTextsButton";
            this.GetMissingTextsButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.GetMissingTextsButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.GetMissingTextsButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.GetMissingTextsButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.GetMissingTextsButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.GetMissingTextsButton.Radius = 5;
            this.GetMissingTextsButton.Size = new System.Drawing.Size(144, 32);
            this.GetMissingTextsButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.GetMissingTextsButton.TabIndex = 23;
            this.GetMissingTextsButton.Text = "Get Missing Texts";
            this.GetMissingTextsButton.Click += new System.EventHandler(this.GetMissingTextsButton_Click);
            // 
            // ResetResponseUpdatesButton
            // 
            this.ResetResponseUpdatesButton.BackColor = System.Drawing.Color.Transparent;
            this.ResetResponseUpdatesButton.ButtonImage = null;
            this.ResetResponseUpdatesButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ResetResponseUpdatesButton.ButtonImageSize = new System.Drawing.Size(0, 0);
            this.ResetResponseUpdatesButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ResetResponseUpdatesButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ResetResponseUpdatesButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ResetResponseUpdatesButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ResetResponseUpdatesButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ResetResponseUpdatesButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ResetResponseUpdatesButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ResetResponseUpdatesButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ResetResponseUpdatesButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.ResetResponseUpdatesButton.Location = new System.Drawing.Point(19, 200);
            this.ResetResponseUpdatesButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.ResetResponseUpdatesButton.Name = "ResetResponseUpdatesButton";
            this.ResetResponseUpdatesButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.ResetResponseUpdatesButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ResetResponseUpdatesButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.ResetResponseUpdatesButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ResetResponseUpdatesButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ResetResponseUpdatesButton.Radius = 5;
            this.ResetResponseUpdatesButton.Size = new System.Drawing.Size(144, 32);
            this.ResetResponseUpdatesButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.ResetResponseUpdatesButton.TabIndex = 22;
            this.ResetResponseUpdatesButton.Text = "Reset Resp. Updates";
            this.ResetResponseUpdatesButton.Click += new System.EventHandler(this.ResetResponseUpdatesButton_Click);
            // 
            // ClearSyncStatesButton
            // 
            this.ClearSyncStatesButton.BackColor = System.Drawing.Color.Transparent;
            this.ClearSyncStatesButton.ButtonImage = null;
            this.ClearSyncStatesButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ClearSyncStatesButton.ButtonImageSize = new System.Drawing.Size(0, 0);
            this.ClearSyncStatesButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ClearSyncStatesButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ClearSyncStatesButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClearSyncStatesButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ClearSyncStatesButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ClearSyncStatesButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ClearSyncStatesButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ClearSyncStatesButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ClearSyncStatesButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.ClearSyncStatesButton.Location = new System.Drawing.Point(19, 264);
            this.ClearSyncStatesButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.ClearSyncStatesButton.Name = "ClearSyncStatesButton";
            this.ClearSyncStatesButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.ClearSyncStatesButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ClearSyncStatesButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.ClearSyncStatesButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ClearSyncStatesButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ClearSyncStatesButton.Radius = 5;
            this.ClearSyncStatesButton.Size = new System.Drawing.Size(144, 32);
            this.ClearSyncStatesButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.ClearSyncStatesButton.TabIndex = 21;
            this.ClearSyncStatesButton.Text = "Clear Sync States";
            this.ClearSyncStatesButton.Click += new System.EventHandler(this.ClearSyncStatesButton_Click);
            // 
            // PortNumberUpDown
            // 
            this.PortNumberUpDown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.PortNumberUpDown.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PortNumberUpDown.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.PortNumberUpDown.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.PortNumberUpDown.Location = new System.Drawing.Point(244, 392);
            this.PortNumberUpDown.Maximum = new decimal(new int[] {
            49151,
            0,
            0,
            0});
            this.PortNumberUpDown.Minimum = new decimal(new int[] {
            1024,
            0,
            0,
            0});
            this.PortNumberUpDown.Name = "PortNumberUpDown";
            this.PortNumberUpDown.Size = new System.Drawing.Size(70, 25);
            this.PortNumberUpDown.TabIndex = 20;
            this.PortNumberUpDown.Value = new decimal(new int[] {
            8080,
            0,
            0,
            0});
            this.PortNumberUpDown.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PortNumberUpDown_KeyDown);
            this.PortNumberUpDown.Validated += new System.EventHandler(this.PortNumberUpDown_Validated);
            // 
            // PortNumberLabel
            // 
            this.PortNumberLabel.AutoSize = true;
            this.PortNumberLabel.BackColor = System.Drawing.Color.Transparent;
            this.PortNumberLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.PortNumberLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.PortNumberLabel.Location = new System.Drawing.Point(150, 394);
            this.PortNumberLabel.Name = "PortNumberLabel";
            this.PortNumberLabel.Size = new System.Drawing.Size(91, 19);
            this.PortNumberLabel.TabIndex = 19;
            this.PortNumberLabel.Text = "Port Number:";
            this.PortNumberLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // DetailedLoggingLabel
            // 
            this.DetailedLoggingLabel.AutoSize = true;
            this.DetailedLoggingLabel.BackColor = System.Drawing.Color.Transparent;
            this.DetailedLoggingLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.DetailedLoggingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.DetailedLoggingLabel.Location = new System.Drawing.Point(508, 394);
            this.DetailedLoggingLabel.Name = "DetailedLoggingLabel";
            this.DetailedLoggingLabel.Size = new System.Drawing.Size(221, 19);
            this.DetailedLoggingLabel.TabIndex = 18;
            this.DetailedLoggingLabel.Text = "Show Ignored (Tunneled) Requests";
            // 
            // DevBackButton
            // 
            this.DevBackButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.DevBackButton.BackColor = System.Drawing.Color.Transparent;
            this.DevBackButton.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("DevBackButton.BackgroundImage")));
            this.DevBackButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.DevBackButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DevBackButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.DevBackButton.FlatAppearance.BorderSize = 0;
            this.DevBackButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.DevBackButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.DevBackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DevBackButton.Location = new System.Drawing.Point(17, 394);
            this.DevBackButton.Name = "DevBackButton";
            this.DevBackButton.Size = new System.Drawing.Size(25, 25);
            this.DevBackButton.TabIndex = 4;
            this.DevBackButton.UseVisualStyleBackColor = false;
            this.DevBackButton.Click += new System.EventHandler(this.ReturnToHomeScreen);
            // 
            // DevConsole
            // 
            this.DevConsole.BackColor = System.Drawing.Color.Black;
            this.DevConsole.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DevConsole.DetectUrls = false;
            this.DevConsole.ForeColor = System.Drawing.Color.White;
            this.DevConsole.Location = new System.Drawing.Point(296, 41);
            this.DevConsole.Name = "DevConsole";
            this.DevConsole.ReadOnly = true;
            this.DevConsole.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.DevConsole.Size = new System.Drawing.Size(499, 340);
            this.DevConsole.TabIndex = 13;
            this.DevConsole.Text = "";
            // 
            // EnableLoggingLabel
            // 
            this.EnableLoggingLabel.AutoSize = true;
            this.EnableLoggingLabel.BackColor = System.Drawing.Color.Transparent;
            this.EnableLoggingLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.EnableLoggingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.EnableLoggingLabel.Location = new System.Drawing.Point(337, 394);
            this.EnableLoggingLabel.Name = "EnableLoggingLabel";
            this.EnableLoggingLabel.Size = new System.Drawing.Size(103, 19);
            this.EnableLoggingLabel.TabIndex = 11;
            this.EnableLoggingLabel.Text = "Enable Logging";
            // 
            // DownloadZipProgressLabel
            // 
            this.DownloadZipProgressLabel.BackColor = System.Drawing.Color.Transparent;
            this.DownloadZipProgressLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.DownloadZipProgressLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.DownloadZipProgressLabel.Location = new System.Drawing.Point(168, 31);
            this.DownloadZipProgressLabel.Name = "DownloadZipProgressLabel";
            this.DownloadZipProgressLabel.Size = new System.Drawing.Size(121, 46);
            this.DownloadZipProgressLabel.TabIndex = 4;
            this.DownloadZipProgressLabel.Text = "Downloading...";
            this.DownloadZipProgressLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.DownloadZipProgressLabel.Visible = false;
            // 
            // DetailedLoggingSwitch
            // 
            this.DetailedLoggingSwitch.AutoSize = true;
            this.DetailedLoggingSwitch.BackColor = System.Drawing.Color.Transparent;
            this.DetailedLoggingSwitch.BaseColor = System.Drawing.Color.White;
            this.DetailedLoggingSwitch.BaseOffColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.DetailedLoggingSwitch.BaseOnColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.DetailedLoggingSwitch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DetailedLoggingSwitch.Location = new System.Drawing.Point(735, 393);
            this.DetailedLoggingSwitch.Name = "DetailedLoggingSwitch";
            this.DetailedLoggingSwitch.Size = new System.Drawing.Size(40, 20);
            this.DetailedLoggingSwitch.TabIndex = 17;
            this.DetailedLoggingSwitch.UseVisualStyleBackColor = true;
            this.DetailedLoggingSwitch.CheckedChanged += new System.EventHandler(this.DetailedLoggingSwitch_CheckedChanged);
            // 
            // FixProxyHangButton
            // 
            this.FixProxyHangButton.BackColor = System.Drawing.Color.Transparent;
            this.FixProxyHangButton.ButtonImage = null;
            this.FixProxyHangButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.FixProxyHangButton.ButtonImageSize = new System.Drawing.Size(0, 0);
            this.FixProxyHangButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.FixProxyHangButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.FixProxyHangButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.FixProxyHangButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FixProxyHangButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.FixProxyHangButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.FixProxyHangButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.FixProxyHangButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.FixProxyHangButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.FixProxyHangButton.Location = new System.Drawing.Point(19, 136);
            this.FixProxyHangButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.FixProxyHangButton.Name = "FixProxyHangButton";
            this.FixProxyHangButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.FixProxyHangButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.FixProxyHangButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.FixProxyHangButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.FixProxyHangButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.FixProxyHangButton.Radius = 5;
            this.FixProxyHangButton.Size = new System.Drawing.Size(144, 32);
            this.FixProxyHangButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.FixProxyHangButton.TabIndex = 16;
            this.FixProxyHangButton.Text = "Fix Proxy Hang";
            this.FixProxyHangButton.Click += new System.EventHandler(this.FixProxyHangButton_Click);
            // 
            // ResetNewsButton
            // 
            this.ResetNewsButton.BackColor = System.Drawing.Color.Transparent;
            this.ResetNewsButton.ButtonImage = null;
            this.ResetNewsButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ResetNewsButton.ButtonImageSize = new System.Drawing.Size(0, 0);
            this.ResetNewsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ResetNewsButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ResetNewsButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ResetNewsButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ResetNewsButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ResetNewsButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ResetNewsButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ResetNewsButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ResetNewsButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.ResetNewsButton.Location = new System.Drawing.Point(19, 232);
            this.ResetNewsButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.ResetNewsButton.Name = "ResetNewsButton";
            this.ResetNewsButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.ResetNewsButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ResetNewsButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.ResetNewsButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ResetNewsButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ResetNewsButton.Radius = 5;
            this.ResetNewsButton.Size = new System.Drawing.Size(144, 32);
            this.ResetNewsButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.ResetNewsButton.TabIndex = 15;
            this.ResetNewsButton.Text = "Reset News";
            this.ResetNewsButton.Click += new System.EventHandler(this.ResetNewsButton_Click);
            // 
            // DisableDevMenuButton
            // 
            this.DisableDevMenuButton.BackColor = System.Drawing.Color.Transparent;
            this.DisableDevMenuButton.ButtonImage = null;
            this.DisableDevMenuButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.DisableDevMenuButton.ButtonImageSize = new System.Drawing.Size(0, 0);
            this.DisableDevMenuButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DisableDevMenuButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.DisableDevMenuButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.DisableDevMenuButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.DisableDevMenuButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.DisableDevMenuButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.DisableDevMenuButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.DisableDevMenuButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.DisableDevMenuButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.DisableDevMenuButton.Location = new System.Drawing.Point(19, 296);
            this.DisableDevMenuButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.DisableDevMenuButton.Name = "DisableDevMenuButton";
            this.DisableDevMenuButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.DisableDevMenuButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.DisableDevMenuButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.DisableDevMenuButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.DisableDevMenuButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.DisableDevMenuButton.Radius = 5;
            this.DisableDevMenuButton.Size = new System.Drawing.Size(144, 32);
            this.DisableDevMenuButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.DisableDevMenuButton.TabIndex = 14;
            this.DisableDevMenuButton.Text = "Disable Dev Menu";
            this.DisableDevMenuButton.Click += new System.EventHandler(this.DisableDevMenuButton_Click);
            // 
            // ClearLogsButton
            // 
            this.ClearLogsButton.BackColor = System.Drawing.Color.Transparent;
            this.ClearLogsButton.ButtonImage = null;
            this.ClearLogsButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ClearLogsButton.ButtonImageSize = new System.Drawing.Size(0, 0);
            this.ClearLogsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ClearLogsButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ClearLogsButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClearLogsButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ClearLogsButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ClearLogsButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ClearLogsButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ClearLogsButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ClearLogsButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.ClearLogsButton.Location = new System.Drawing.Point(19, 104);
            this.ClearLogsButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.ClearLogsButton.Name = "ClearLogsButton";
            this.ClearLogsButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.ClearLogsButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ClearLogsButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.ClearLogsButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ClearLogsButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ClearLogsButton.Radius = 5;
            this.ClearLogsButton.Size = new System.Drawing.Size(144, 32);
            this.ClearLogsButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.ClearLogsButton.TabIndex = 12;
            this.ClearLogsButton.Text = "Clear Logs";
            this.ClearLogsButton.Click += new System.EventHandler(this.ClearLogsButton_Click);
            // 
            // EnableLoggingSwitch
            // 
            this.EnableLoggingSwitch.AutoSize = true;
            this.EnableLoggingSwitch.BackColor = System.Drawing.Color.Transparent;
            this.EnableLoggingSwitch.BaseColor = System.Drawing.Color.White;
            this.EnableLoggingSwitch.BaseOffColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.EnableLoggingSwitch.BaseOnColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.EnableLoggingSwitch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.EnableLoggingSwitch.Location = new System.Drawing.Point(445, 393);
            this.EnableLoggingSwitch.Name = "EnableLoggingSwitch";
            this.EnableLoggingSwitch.Size = new System.Drawing.Size(40, 20);
            this.EnableLoggingSwitch.TabIndex = 10;
            this.EnableLoggingSwitch.UseVisualStyleBackColor = false;
            this.EnableLoggingSwitch.CheckedChanged += new System.EventHandler(this.EnableLoggingSwitch_CheckedChanged);
            // 
            // DownloadZipButton
            // 
            this.DownloadZipButton.BackColor = System.Drawing.Color.Transparent;
            this.DownloadZipButton.ButtonImage = null;
            this.DownloadZipButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.DownloadZipButton.ButtonImageSize = new System.Drawing.Size(0, 0);
            this.DownloadZipButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DownloadZipButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.DownloadZipButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.DownloadZipButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.DownloadZipButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.DownloadZipButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.DownloadZipButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.DownloadZipButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.DownloadZipButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.DownloadZipButton.Location = new System.Drawing.Point(19, 40);
            this.DownloadZipButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.DownloadZipButton.Name = "DownloadZipButton";
            this.DownloadZipButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.DownloadZipButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.DownloadZipButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.DownloadZipButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.DownloadZipButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.DownloadZipButton.Radius = 5;
            this.DownloadZipButton.Size = new System.Drawing.Size(144, 32);
            this.DownloadZipButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.DownloadZipButton.TabIndex = 9;
            this.DownloadZipButton.Text = "Force Zip Download";
            this.DownloadZipButton.Click += new System.EventHandler(this.DownloadZipButton_Click);
            // 
            // ExportLogsButton
            // 
            this.ExportLogsButton.BackColor = System.Drawing.Color.Transparent;
            this.ExportLogsButton.ButtonImage = null;
            this.ExportLogsButton.ButtonImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ExportLogsButton.ButtonImageSize = new System.Drawing.Size(0, 0);
            this.ExportLogsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ExportLogsButton.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ExportLogsButton.FilledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ExportLogsButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ExportLogsButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ExportLogsButton.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ExportLogsButton.HoverFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ExportLogsButton.HoverForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ExportLogsButton.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            this.ExportLogsButton.Location = new System.Drawing.Point(19, 72);
            this.ExportLogsButton.MinimumSize = new System.Drawing.Size(10, 10);
            this.ExportLogsButton.Name = "ExportLogsButton";
            this.ExportLogsButton.NewMarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(188)))), ((int)(((byte)(71)))));
            this.ExportLogsButton.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ExportLogsButton.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.ExportLogsButton.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.ExportLogsButton.PressedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(153)))), ((int)(((byte)(153)))));
            this.ExportLogsButton.Radius = 5;
            this.ExportLogsButton.Size = new System.Drawing.Size(144, 32);
            this.ExportLogsButton.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.ExportLogsButton.TabIndex = 8;
            this.ExportLogsButton.Text = "Export Logs";
            this.ExportLogsButton.Click += new System.EventHandler(this.ExportLogsButton_Click);
            // 
            // EditorNodeStatusTimer
            // 
            this.EditorNodeStatusTimer.Interval = 5000;
            this.EditorNodeStatusTimer.Tick += new System.EventHandler(this.EditorNodeStatusTimer_Tick);
            // 
            // MainForm
            // 
            this.AccessibleName = "Bedrock Cosmos";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.TopPanel);
            this.Controls.Add(this.TabControl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "Bedrock Cosmos";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.TopPanel.ResumeLayout(false);
            this.TopPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AppIcon)).EndInit();
            this.TabControl.ResumeLayout(false);
            this.HomePage.ResumeLayout(false);
            this.AboutPage.ResumeLayout(false);
            this.AboutPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.WebsiteIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DiscordIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GitHubIcon)).EndInit();
            this.SettingsPage.ResumeLayout(false);
            this.SettingsPanel.ResumeLayout(false);
            this.SettingsPanel.PerformLayout();
            this.MenuEditorPage.ResumeLayout(false);
            this.MenuEditorPage.PerformLayout();
            this.EditorDescriptionPanel.ResumeLayout(false);
            this.EditorNamePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.MultipleNodesIcon)).EndInit();
            this.UpdatePage.ResumeLayout(false);
            this.DevPage.ResumeLayout(false);
            this.DevPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PortNumberUpDown)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label StatusLabel;
        private BedrockCosmos.App.UI.TransparentTabControl TabControl;
        private System.Windows.Forms.TabPage HomePage;
        private System.Windows.Forms.TabPage SettingsPage;
        private System.Windows.Forms.Panel TopPanel;
        private System.Windows.Forms.Button CloseButton;
        private System.Windows.Forms.Button MinimizeButton;
        private System.Windows.Forms.Label TopLabel;
        private System.Windows.Forms.PictureBox AppIcon;
        private System.Windows.Forms.TabPage DevPage;
        private System.Windows.Forms.Label DownloadZipProgressLabel;
        private BedrockCosmos.App.UI.RoundGradientButton LaunchButton;
        private BedrockCosmos.App.UI.RoundButton ExportLogsButton;
        private BedrockCosmos.App.UI.RoundButton DownloadZipButton;
        private App.UI.Switch EnableLoggingSwitch;
        private System.Windows.Forms.Label EnableLoggingLabel;
        private App.UI.RoundButton ClearLogsButton;
        private System.Windows.Forms.RichTextBox DevConsole;
        private App.UI.RoundButton DisableDevMenuButton;
        private System.Windows.Forms.Button DevBackButton;
        private System.Windows.Forms.Label BackgroundModeDescriptionLabel;
        private System.Windows.Forms.Label BackgroundModeTitleLabel;
        private App.UI.Switch BackgroundModeSwitch;
        private System.Windows.Forms.Button SettingsBackButton;
        private System.Windows.Forms.NotifyIcon TrayIcon;
        private System.Windows.Forms.Timer BackgroundModeTimer;
        private System.Windows.Forms.Button AboutButton;
        private System.Windows.Forms.TabPage AboutPage;
        private System.Windows.Forms.Button AboutBackButton;
        private System.Windows.Forms.Label AboutLabel;
        private System.Windows.Forms.PictureBox DiscordIcon;
        private System.Windows.Forms.PictureBox GitHubIcon;
        private System.Windows.Forms.LinkLabel DiscordLabel;
        private System.Windows.Forms.LinkLabel GitHubLabel;
        private App.UI.RoundButton ResetNewsButton;
        private System.Windows.Forms.Label VersionLabel;
        private System.Windows.Forms.TabPage UpdatePage;
        private App.UI.RoundButton UpdateButton;
        private App.UI.RoundButton CancelUpdateButton;
        private System.Windows.Forms.Label UpdateLabel;
        private System.Windows.Forms.Label LanguageDescriptionLabel;
        private System.Windows.Forms.Label LanguageTitleLabel;
        private App.UI.RoundButton FixProxyHangButton;
        private System.Windows.Forms.LinkLabel WebsiteLabel;
        private System.Windows.Forms.PictureBox WebsiteIcon;
        private System.Windows.Forms.LinkLabel ChangelogLabel;
        private System.Windows.Forms.Label DetailedLoggingLabel;
        private App.UI.Switch DetailedLoggingSwitch;
        private App.UI.GradientComboBox LanguageComboBox;
        private System.Windows.Forms.Label DiscordRichPresenceDescription;
        private App.UI.Switch DiscordRichPresenceSwitch;
        private System.Windows.Forms.Label DiscordRichPresenceLabel;
        private App.UI.Switch NewsSwitch;
        private System.Windows.Forms.Label NewsTitleLabel;
        private System.Windows.Forms.Label NewsDescriptionLabel;
        private System.Windows.Forms.TabPage MenuEditorPage;
        private System.Windows.Forms.Button MenuEditorBackButton;
        private App.UI.Switch EnableMenuItemToggle;
        private System.Windows.Forms.Label NodeNameLabel;
        private System.Windows.Forms.Button NodeDownButton;
        private System.Windows.Forms.Button NodeUpButton;
        private App.UI.RoundButton ResetNodesButton;
        private App.UI.RoundButton RemoveNodeButton;
        private App.UI.RoundButton AddNodeButton;
        private App.UI.RoundButton PasteNodeButton;
        private App.UI.RoundButton CutNodeButton;
        private App.UI.RoundButton CopyNodeButton;
        private System.Windows.Forms.Button NodeToBottomButton;
        private System.Windows.Forms.Button NodeToTopButton;
        private App.UI.RoundButton AddCategoryButton;
        private App.UI.RoundButton RenameNodeButton;
        private App.UI.RoundButton ExportMenuButton;
        private App.UI.GradientComboBox NodeRarityComboBox;
        private App.UI.RoundButton ImportMenuButton;
        private App.UI.RoundButton SaveMenuButton;
        private App.UI.RoundButton ShowNodeIdsButton;
        private App.UI.RoundButton ShowNodeCountButton;
        private App.UI.RoundButton ActiveNodePreview;
        private App.UI.ImageTreeView EditorTreeView;
        private System.Windows.Forms.PictureBox MultipleNodesIcon;
        private App.UI.RoundButton ShowWarningDialogsButton;
        private App.UI.RoundButton CapeMenuEditorButton;
        private App.UI.RoundButton SkinPackMenuEditorButton;
        private App.UI.CustomScrollBarPanel SettingsPanel;
        private System.Windows.Forms.Label SkinPackMenuEditorTitleLabel;
        private System.Windows.Forms.Label CapeMenuEditorTitleLabel;
        private System.Windows.Forms.Label SkinPackMenuEditorDescriptionLabel;
        private System.Windows.Forms.Label CapeMenuEditorDescriptionLabel;
        private System.Windows.Forms.Label NodeUuidLabel;
        private App.UI.RoundButton HdThumbnailsButton;
        private App.UI.RoundButton AutoAddNewNodesButton;
        private System.Windows.Forms.Label NodeStatusLabel;
        private System.Windows.Forms.Timer EditorNodeStatusTimer;
        private App.UI.RoundButton MarkAllAsSeenButton;
        private System.Windows.Forms.Label PortNumberLabel;
        private System.Windows.Forms.NumericUpDown PortNumberUpDown;
        private App.UI.NotificationButton SettingsButton;
        private System.Windows.Forms.Panel EditorDescriptionPanel;
        private System.Windows.Forms.Panel EditorNamePanel;
        private App.UI.RoundButton ShowMarketplacePassSkinPacksButton;
        private App.UI.RoundButton ShowUnownedSkinPacksButton;
        private App.UI.RoundButton ShowSkinPackAdsButton;
        private App.UI.RoundButton PinSkinPacksToTopButton;
        private App.UI.RoundButton ClearSyncStatesButton;
        private App.UI.RoundButton ResetResponseUpdatesButton;
        private App.UI.RoundButton GetMissingTextsButton;
    }
}

