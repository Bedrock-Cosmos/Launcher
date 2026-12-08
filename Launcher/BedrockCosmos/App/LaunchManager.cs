using BedrockCosmos.App.UI;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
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

namespace BedrockCosmos.App
{
    internal class LaunchManager
    {
        private Version _currentLauncherVersion = new Version("0.0.0.0");
        private Version _latestLauncherVersion = new Version("0.0.0.0");
        private int _currentResponsesVersion = 0;
        private int _latestResponsesVersion = 0;
        private RoundGradientButton _launchButton = null;
        private System.Windows.Forms.Label _versionLabel = null;
        private IGameProtocolProvider gameProtocolProvider = null;

        internal Version CurrentLauncherVersion
        {
            get { return _currentLauncherVersion; }
            set { _currentLauncherVersion = value; }
        }

        internal Version LatestLauncherVersion
        {
            get { return _latestLauncherVersion; }
            set { _latestLauncherVersion = value; }
        }

        internal int CurrentResponsesVersion
        {
            get { return _currentResponsesVersion; }
            set { _currentResponsesVersion = value; }
        }

        internal int LatestResponsesVersion
        {
            get { return _latestResponsesVersion; }
            set { _latestResponsesVersion = value; }
        }

        internal void InitializeMgrLaunchButton(RoundGradientButton RGButton)
        {
            _launchButton = RGButton;
        }

        internal void InitializeMgrVersionLabel(System.Windows.Forms.Label label)
        {
            _versionLabel = label;
        }

        internal void SetCurrentVersions()
        {
            // Launcher
            _currentLauncherVersion = Assembly.GetExecutingAssembly().GetName().Version;

            if (_versionLabel != null)
                _versionLabel.Text = $"v{_currentLauncherVersion.Major + "." + _currentLauncherVersion.Minor + "." + _currentLauncherVersion.Build} - Minecraft v26.10+";

            // Responses
            string savedResponseVersionPath = PathDefinitions.MiscDirectory + @"ResponsesVersion.txt";
            string fileContent = "";

            if (File.Exists(savedResponseVersionPath))
                fileContent = File.ReadAllText(savedResponseVersionPath);

            if (int.TryParse(fileContent, out int resultInt))
                _currentResponsesVersion = resultInt;
        }

        internal async Task InternetCheck()
        {
            string version = "";
            string responsesVersion = "";

            if (!Directory.Exists(PathDefinitions.MiscDirectory))
                Directory.CreateDirectory(PathDefinitions.MiscDirectory);

            try
            {
                (version, responsesVersion) = await AsyncHttpOperations.ReadVersionFileAsync();
                _latestLauncherVersion = new Version(version);
                _latestResponsesVersion = int.Parse(responsesVersion);
            }
            catch (Exception)
            {
                CosmosConsole.WriteLine("Unable to download file. Download canceled.");
            }
        }

        internal bool CheckLauncherUpdate()
        {
            if (_latestLauncherVersion > _currentLauncherVersion)
            {
                CosmosConsole.WriteLine($"Launcher update found (v{_latestLauncherVersion}).");
                return true;
            } 
            else
            {
                CosmosConsole.WriteLine("Launcher is up to date.");
                return false;
            } 
        }

        internal bool CheckResponsesUpdate()
        {
            if (_latestResponsesVersion > _currentResponsesVersion)
            {
                CosmosConsole.WriteLine($"Responses update found (v{_latestResponsesVersion}).");
                return true;
            }
            else if (!JsonData.JsonsExist())
            {
                CosmosConsole.WriteLine($"One or more LauncherJsons files missing, redownloading responses (v{_latestResponsesVersion}).");
                return true;
            }
            else
            {
                CosmosConsole.WriteLine("Responses are up to date.");
                return false;
            }
        }

        internal async Task UpdateResponses(string fileUrl = "",
            bool isDevMode = false,
            IProgress<string> progress = null)
        {
            string latestVersion = _latestResponsesVersion.ToString();
            string downloadPath = Path.Combine(PathDefinitions.CosmosAppData, "main.zip");

            if (string.IsNullOrEmpty(fileUrl))
                fileUrl = $"https://github.com/Bedrock-Cosmos/Responses/archive/refs/tags/{latestVersion}.zip";

            if (!isDevMode && _launchButton != null)
                UpdateLaunchButtonText(LanguageHandler.Get("Home.LaunchButton.Updating"));

            progress?.Report("Downloading...");
            try { await AsyncHttpOperations.DownloadFileAsync(fileUrl, downloadPath); }
            catch (Exception ex)
            {
                CosmosConsole.WriteLine($"Unable to complete ZIP download: {ex}");
                progress?.Report("Download failed.");
                return;
            }

            progress?.Report("Deleting old files...");
            try
            {
                if (Directory.Exists(PathDefinitions.ResponsesDirectory))
                    await Task.Run(() => Directory.Delete(PathDefinitions.ResponsesDirectory, true));
            }
            catch (Exception ex)
            {
                CosmosConsole.WriteLine($"Unable to fully delete old responses ({ex.GetType().Name}), overwriting instead.");
            }

            progress?.Report("Extracting...");
            try { await AsyncHttpOperations.ExtractFileAsync(downloadPath, PathDefinitions.ResponsesDirectory, true, true); }
            catch (Exception ex)
            {
                CosmosConsole.WriteLine($"Unable to extract ZIP file: {ex}");
                progress?.Report("Extraction failed.");
                return;
            }

            if (!isDevMode)
            {
                try
                {
                    File.WriteAllText(Path.Combine(PathDefinitions.MiscDirectory, "ResponsesVersion.txt"), latestVersion);
                    _currentResponsesVersion = _latestResponsesVersion;
                }
                catch (Exception ex)
                {
                    CosmosConsole.WriteLine($"Unable to mark responses update as completed: {ex}");
                    return;
                }
            }

            progress?.Report("Done!");
            return;
        }

        internal void OpenMinecraft(string uri = "")
        {
            try
            {
                if (gameProtocolProvider == null)
                    gameProtocolProvider = new GameProtocolService();

                gameProtocolProvider.NotifyGameProtocolActivation(896928775, "minecraft://" + uri, out int wasHandled);

                if (wasHandled > 0)
                {
                    WindowHelper.EnumWindows((hWnd, _) =>
                    {
                        char[] buffer = new char[256];
                        {
                            Span<char> className = buffer.AsSpan(0, WindowHelper.GetClassName(hWnd, buffer, buffer.Length));
                            if (!className.SequenceEqual("Bedrock".AsSpan()))
                                return true;
                        }
                        {
                            Span<char> windowTitle = buffer.AsSpan(0, WindowHelper.GetWindowText(hWnd, buffer, buffer.Length));
                            if (windowTitle.SequenceEqual("Minecraft Preview".AsSpan()))
                                return true;
                        }
                        WindowHelper.SwitchToThisWindow(hWnd, true);
                        return false;

                    }, IntPtr.Zero);

                    return;
                }
            }
            catch (Exception) {

                CosmosConsole.WriteLine("Encountered game protocol provider issues.");
            }

            try
            {
                Process.Start("minecraft://" + uri);
                CosmosConsole.WriteLine("Opened Minecraft.");
            }
            catch (Exception)
            {
                CosmosConsole.WriteLine("Unable to launch Minecraft (ensure that the game is installed).");
            }
        }

        internal void UpdateLaunchButtonText(string text)
        {
            if (_launchButton != null)
                _launchButton.Text = text;
        }

        internal void UpdateLaunchButtonColor(string color)
        {
            if (_launchButton != null)
            {
                if (color.ToLower() == "purple")
                {
                    _launchButton.FilledBackColorBottom = Color.FromArgb(66, 0, 113);
                    _launchButton.FilledBackColorTop = Color.FromArgb(138, 0, 234);
                    _launchButton.HoverBackColor = Color.FromArgb(138, 0, 234);
                    _launchButton.HoverFillColor = Color.FromArgb(138, 0, 234);
                    _launchButton.NormalBackColor = Color.FromArgb(138, 0, 234);
                    _launchButton.PressedBackColor = Color.FromArgb(138, 0, 234);
                }
                else
                {
                    _launchButton.FilledBackColorBottom = Color.FromArgb(0, 114, 47);
                    _launchButton.FilledBackColorTop = Color.FromArgb(0, 188, 71);
                    _launchButton.HoverBackColor = Color.FromArgb(0, 188, 71);
                    _launchButton.HoverFillColor = Color.FromArgb(0, 188, 71);
                    _launchButton.NormalBackColor = Color.FromArgb(0, 188, 71);
                    _launchButton.PressedBackColor = Color.FromArgb(0, 188, 71);

                    // Halloween
                    /*_launchButton.FilledBackColorBottom = Color.FromArgb(224, 79, 0);
                    _launchButton.FilledBackColorTop = Color.FromArgb(244, 148, 15);
                    _launchButton.HoverBackColor = Color.FromArgb(244, 148, 15);
                    _launchButton.HoverFillColor = Color.FromArgb(244, 148, 15);
                    _launchButton.NormalBackColor = Color.FromArgb(244, 148, 15);
                    _launchButton.PressedBackColor = Color.FromArgb(244, 148, 15);*/
                }
            } 
        }

        internal void ResetLaunchStatus()
        {
            SettingsManager.ProxyStarted = false;

            if (_launchButton != null)
            {
                UpdateLaunchButtonText(LanguageHandler.Get("Home.LaunchButton.Launch"));
                UpdateLaunchButtonColor("green");
                _launchButton.Enabled = true;
            }
        }
    }

    public class AppVersions
    {
        public string launcherVersion { get; set; }
        public int responsesVersion { get; set; }
    }
}
