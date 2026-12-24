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
    internal sealed class EditorContextSettings
    {
        private bool _autoAddNew = true;
        private bool _nodeCount = true;
        private bool _warningDialogs = true;
        private bool _hdThumbnails = false;
        private bool _nodeIds = false;

        public bool AutoAddNew
        {
            get { return _autoAddNew; }
            set { _autoAddNew = value; SettingsManager.SaveSettings(); }
        }

        public bool NodeCount
        {
            get { return _nodeCount; }
            set { _nodeCount = value; SettingsManager.SaveSettings(); }
        }

        public bool WarningDialogs
        {
            get { return _warningDialogs; }
            set { _warningDialogs = value; SettingsManager.SaveSettings(); }
        }

        public bool HdThumbnails
        {
            get { return _hdThumbnails; }
            set { _hdThumbnails = value; SettingsManager.SaveSettings(); }
        }

        public bool NodeIds
        {
            get { return _nodeIds; }
            set { _nodeIds = value; SettingsManager.SaveSettings(); }
        }

        // suffix is "Capes" or "SkinPacks".
        internal void Load(JsonObject settings, string suffix)
        {
            _autoAddNew = Read(settings, "EditorAutoAddNew" + suffix, _autoAddNew);
            _nodeCount = Read(settings, "EditorNodeCount" + suffix, _nodeCount);
            _warningDialogs = Read(settings, "EditorConfirmationDialogs" + suffix, _warningDialogs);
            _hdThumbnails = Read(settings, "EditorHdThumbnails" + suffix, _hdThumbnails);
            _nodeIds = Read(settings, "EditorNodeIds" + suffix, _nodeIds);
        }

        private static bool Read(JsonObject settings, string key, bool current)
        {
            try { return settings[key]?.GetValue<bool>() ?? current; }
            catch { return current; }
        }
    }

    internal static class SettingsManager
    {
        private static bool _proxyStarted = false;
        private static bool _backgroundMode = false;
        private static bool _discordRpc = true;
        private static string _language = "en_US";
        private static bool _news = true;
        private static readonly EditorContextSettings _editorCapes = new EditorContextSettings();
        private static readonly EditorContextSettings _editorSkinPacks = new EditorContextSettings();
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

        internal static EditorContextSettings EditorCapes
        {
            get { return _editorCapes; }
        }

        internal static EditorContextSettings EditorSkinPacks
        {
            get { return _editorSkinPacks; }
        }

        internal static EditorContextSettings EditorFor(string context)
        {
            return context == "SkinPack" ? _editorSkinPacks : _editorCapes;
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
                EditorAutoAddNewCapes = _editorCapes.AutoAddNew,
                EditorAutoAddNewSkinPacks = _editorSkinPacks.AutoAddNew,
                EditorNodeCountCapes = _editorCapes.NodeCount,
                EditorNodeCountSkinPacks = _editorSkinPacks.NodeCount,
                EditorConfirmationDialogsCapes = _editorCapes.WarningDialogs,
                EditorConfirmationDialogsSkinPacks = _editorSkinPacks.WarningDialogs,
                EditorHdThumbnailsCapes = _editorCapes.HdThumbnails,
                EditorHdThumbnailsSkinPacks = _editorSkinPacks.HdThumbnails,
                EditorNodeIdsCapes = _editorCapes.NodeIds,
                EditorNodeIdsSkinPacks = _editorSkinPacks.NodeIds,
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
                    _editorCapes.Load(settings, "Capes");
                    _editorSkinPacks.Load(settings, "SkinPacks");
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