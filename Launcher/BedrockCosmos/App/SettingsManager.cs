using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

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
    internal static class SettingsManager
    {
        private static bool _proxyStarted = false;
        private static bool _backgroundMode = false;
        private static bool _discordRpc = true;
        private static string _language = "en_US";
        private static bool _news = true;
        private static bool _editorCapesLoaded = false;
        private static bool _editorAutoAddNewNodes = true;
        private static bool _editorNodeCount = true;
        private static bool _editorWarningDialogs = true;
        private static bool _editorHdThumbnails = false;
        private static bool _editorNodeIds = false;
        private static int _devMenuClicks = 0;
        private static bool _devMenuEnabled = false;
        private static int _portNumber = 8080;
        private static bool _enableLogging = false;
        private static bool _detailedLogging = false;
        private static bool _launcherUpdatePrompted = false;

        private static readonly JsonSerializerOptions _jsonWriteIndented = new JsonSerializerOptions { WriteIndented = true };

        internal static bool ProxyStarted
        {
            get { return _proxyStarted; }
            set { _proxyStarted = value; }
        }

        internal static bool BackgroundMode
        {
            get { return _backgroundMode; }
            set { _backgroundMode = value; SaveSettings(); }
        }

        internal static bool DiscordRpc
        {
            get { return _discordRpc; }
            set { _discordRpc = value; SaveSettings(); }
        }

        internal static string Language
        {
            get { return _language; }
            set { _language = value; SaveSettings(); }
        }

        internal static bool News
        {
            get { return _news; }
            set { _news = value; SaveSettings(); }
        }

        internal static bool EditorCapesLoaded
        {
            get { return _editorCapesLoaded; }
            set { _editorCapesLoaded = value; }
        }

        internal static bool EditorAutoAddNewNodes
        {
            get { return _editorAutoAddNewNodes; }
            set { _editorAutoAddNewNodes = value; SaveSettings(); }
        }

        internal static bool EditorNodeCount
        {
            get { return _editorNodeCount; }
            set { _editorNodeCount = value; SaveSettings(); }
        }

        internal static bool EditorWarningDialogs
        {
            get { return _editorWarningDialogs; }
            set { _editorWarningDialogs = value; SaveSettings(); }
        }

        internal static bool EditorHdThumbnails
        {
            get { return _editorHdThumbnails; }
            set { _editorHdThumbnails = value; SaveSettings(); }
        }

        internal static bool EditorNodeIds
        {
            get { return _editorNodeIds; }
            set { _editorNodeIds = value; SaveSettings(); }
        }

        internal static int DevMenuClicks
        {
            get { return _devMenuClicks; }
            set { _devMenuClicks = value; }
        }

        internal static bool DevMenuEnabled
        {
            get { return _devMenuEnabled; }
            set { _devMenuEnabled = value; SaveSettings(); }
        }

        internal static int PortNumber
        {
            get { if (_portNumber < 1024 || _portNumber > 49151) return 8080; else return _portNumber; }
            set { _portNumber = value; SaveSettings(); }
        }

        internal static bool EnableLogging
        {
            get { return _enableLogging; }
            set { _enableLogging = value; SaveSettings(); }
        }

        internal static bool DetailedLogging
        {
            get { return _detailedLogging; }
            set { _detailedLogging = value; SaveSettings(); }
        }

        internal static bool LauncherUpdatePrompted
        {
            get { return _launcherUpdatePrompted; }
            set { _launcherUpdatePrompted = value; }
        }

        internal static bool DevMenuCheck()
        {
            if (_devMenuClicks < 7)
            {
                _devMenuClicks++;
                return false;
            }
            else
            {
                if (!_devMenuEnabled)
                    CosmosConsole.WriteLine("Developer mode enabled.");

                _devMenuEnabled = true;
                SaveSettings();
                return true;
            }
        }

        internal static void DisableDevMenu()
        {
            _devMenuClicks = 0;
            _devMenuEnabled = false;
            SaveSettings();
            CosmosConsole.WriteLine("Developer mode disabled.");
        }

        internal static void SaveSettings()
        {
            string settingsFile = PathDefinitions.CosmosAppData + @"Settings.json";
            var savedSettings = new
            {
                BackgroundMode = _backgroundMode,
                DiscordRpc = _discordRpc,
                Language = _language,
                News = _news,
                EditorAutoAddNewNodes = _editorAutoAddNewNodes,
                EditorNodeCount = _editorNodeCount,
                EditorConfirmationDialogs = _editorWarningDialogs,
                EditorHdThumbnails = _editorHdThumbnails,
                EditorNodeIds = _editorNodeIds,
                PortNumber = _portNumber,
                DevMenuEnabled = _devMenuEnabled,
                EnableLogging = _enableLogging,
                DetailedLogging = _detailedLogging
            };

            string json = JsonSerializer.Serialize(savedSettings, _jsonWriteIndented);
            File.WriteAllText(settingsFile, json);

            //CosmosConsole.WriteLine("Saved settings to local file.");
        }

        internal static void LoadSettings()
        {
            string settingsFile = PathDefinitions.CosmosAppData + @"Settings.json";

            if (File.Exists(settingsFile))
            {
                string json = File.ReadAllText(settingsFile);
                JsonObject settings = JsonNode.Parse(json)?.AsObject();

                if (settings != null)
                {
                    try { _backgroundMode = settings["BackgroundMode"]?.GetValue<bool>() ?? _backgroundMode; } catch { }
                    try { _discordRpc = settings["DiscordRpc"]?.GetValue<bool>() ?? _discordRpc; } catch { }
                    try { _language = settings["Language"]?.GetValue<string>() ?? _language; } catch { }
                    try { _news = settings["News"]?.GetValue<bool>() ?? _news; } catch { }
                    try { _editorAutoAddNewNodes = settings["EditorAutoAddNewNodes"]?.GetValue<bool>() ?? _editorAutoAddNewNodes; } catch { }
                    try { _editorNodeCount = settings["EditorNodeCount"]?.GetValue<bool>() ?? _editorNodeCount; } catch { }
                    try { _editorWarningDialogs = settings["EditorConfirmationDialogs"]?.GetValue<bool>() ?? _editorWarningDialogs; } catch { }
                    try { _editorHdThumbnails = settings["EditorHdThumbnails"]?.GetValue<bool>() ?? _editorHdThumbnails; } catch { }
                    try { _editorNodeIds = settings["EditorNodeIds"]?.GetValue<bool>() ?? _editorNodeIds; } catch { }
                    try { _portNumber = settings["PortNumber"]?.GetValue<int>() ?? _portNumber; } catch { }
                    try { _devMenuEnabled = settings["DevMenuEnabled"]?.GetValue<bool>() ?? _devMenuEnabled; } catch { }
                    try { _enableLogging = settings["EnableLogging"]?.GetValue<bool>() ?? _enableLogging; } catch { }
                    try { _detailedLogging = settings["DetailedLogging"]?.GetValue<bool>() ?? _detailedLogging; } catch { }
                }

                CosmosConsole.WriteLine("Settings loaded from local file.");
            }
        }
    }
}