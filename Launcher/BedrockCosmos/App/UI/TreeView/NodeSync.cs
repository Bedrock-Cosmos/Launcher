using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using BedrockCosmos.App.UI;

// =============================================================================
// Bedrock Cosmos - Copyright (c) 2026
//
// This file is part of Bedrock Cosmos, licensed under the MIT License.
// You must read and agree to the terms of the MIT License before using,
// copying, modifying, or distributing this code.
//
// MIT License - Full terms: https://opensource.org/licenses/MIT
// =============================================================================s

namespace BedrockCosmos.App.MenuEditor
{
    public sealed class NodeSyncState
    {
        public string DefaultsStamp { get; set; } = "";

        public HashSet<string> KnownIds { get; set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public HashSet<string> UnseenIds { get; set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public static NodeSyncState Load(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    var state = JsonSerializer.Deserialize<NodeSyncState>(File.ReadAllText(path));
                    if (state != null)
                    {
                        // Serializer builds case-sensitive sets, rebuilds them.
                        state.KnownIds = new HashSet<string>(state.KnownIds ?? new HashSet<string>(), StringComparer.OrdinalIgnoreCase);
                        state.UnseenIds = new HashSet<string>(state.UnseenIds ?? new HashSet<string>(), StringComparer.OrdinalIgnoreCase);
                        return state;
                    }
                }
            }
            catch
            {
                // Corrupt, start fresh.
            }

            return new NodeSyncState();
        }

        public void Save(string path)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, JsonSerializer.Serialize(this));
            }
            catch
            {

            }
        }

        public void ApplyNewFlags(IEnumerable<ImageCategory> categories)
        {
            foreach (var category in categories)
                foreach (var item in category.Items)
                    item.IsNew = !string.IsNullOrEmpty(item.Id) && UnseenIds.Contains(item.Id);
        }

        // True when something is flagged new.
        public bool HasUnseen => UnseenIds.Count > 0;

        public bool HasUnseenMissingFrom(IEnumerable<ImageCategory> menuCategories)
        {
            if (UnseenIds.Count == 0)
                return false;

            var inMenu = new HashSet<string>(
                menuCategories.SelectMany(c => c.Items).Select(i => i.Id).Where(id => !string.IsNullOrEmpty(id)),
                StringComparer.OrdinalIgnoreCase);

            return UnseenIds.Any(id => !inMenu.Contains(id));
        }

        public void MarkAllSeen(string path)
        {
            if (UnseenIds.Count == 0)
                return;

            UnseenIds.Clear();
            Save(path);
        }

        public void MarkSeen(IEnumerable<ImageItem> items, string path)
        {
            bool changed = false;
            foreach (var item in items)
                if (!string.IsNullOrEmpty(item.Id))
                    changed |= UnseenIds.Remove(item.Id);

            if (changed)
                Save(path);
        }
    }

    public static class NodeSync
    {
        public static bool PutNewInNewCapesCategory { get; set; } = false;
        public const string NewCapesCategoryName = "New Capes";

        public sealed class Result
        {
            public int Added { get; internal set; }
            public int Removed { get; internal set; }
            public int KeptProtected { get; internal set; } // Items with "ignoreBedrockCosmosUpdates:" true.
            public int Refreshed { get; internal set; }
            public List<string> RefreshedThumbnailIds { get; } = new List<string>(); // To be evicted.
            public bool CustomFileChanged => Added + Removed + Refreshed > 0;
            public bool DefaultsDamaged { get; internal set; }
            public string Message { get; internal set; }
        }

        // Force bypasses the "more than half removed" guard (for a deliberate big change).
        public static Result Run(string defaultsPath, string customPath, string statePath,
                                 bool autoAddNew, bool defaultIncludeCounts, bool force = false)
        {
            var result = new Result();
            if (!File.Exists(defaultsPath))
                return result;

            var info = new FileInfo(defaultsPath);
            string stamp = info.LastWriteTimeUtc.Ticks + ":" + info.Length;

            var state = NodeSyncState.Load(statePath);
            if (state.DefaultsStamp == stamp)
                return result;

            ImageDocument defaults;
            try
            {
                defaults = ImageDocument.LoadFromMarketplaceJson(File.ReadAllText(defaultsPath));
            }
            catch (Exception ex)
            {
                result.DefaultsDamaged = true;
                result.Message = "Capes sync skipped: the default Capes.json could not be read (" + ex.Message + ").";
                return result;
            }

            CapeMenuEditor.ApplyHeaderTitleOverrides(defaults.Categories);

            var defaultIds = new HashSet<string>(
                defaults.Categories.SelectMany(c => c.Items).Select(i => i.Id).Where(id => !string.IsNullOrEmpty(id)),
                StringComparer.OrdinalIgnoreCase);

            if (defaultIds.Count == 0)
            {
                result.DefaultsDamaged = true;
                result.Message = "Capes sync skipped: the default Capes.json has no items (file looks damaged).";
                return result;
            }

            // Records a baseline on first run.
            bool firstRun = state.KnownIds.Count == 0;
            var addedIds = new HashSet<string>(firstRun ? new string[0] : defaultIds.Where(id => !state.KnownIds.Contains(id)), StringComparer.OrdinalIgnoreCase);
            var removedIds = new HashSet<string>(firstRun ? new string[0] : state.KnownIds.Where(id => !defaultIds.Contains(id)), StringComparer.OrdinalIgnoreCase);

            if (!force && !firstRun && removedIds.Count > Math.Max(10, state.KnownIds.Count / 2))
            {
                result.DefaultsDamaged = true;
                result.Message = "Capes sync skipped: " + removedIds.Count + " of " + state.KnownIds.Count +
                                 " known nodes would be removed, which looks like a bad update.";
                return result;
            }

            if (File.Exists(customPath))
                SyncCustomFile(defaults, customPath, addedIds, removedIds, autoAddNew, defaultIncludeCounts, result);

            state.UnseenIds.ExceptWith(removedIds);
            state.UnseenIds.UnionWith(addedIds);
            state.KnownIds = defaultIds;
            state.DefaultsStamp = stamp;
            state.Save(statePath);

            if (addedIds.Count > 0 || removedIds.Count > 0 || result.Refreshed > 0)
                result.Message = "Capes sync: " + result.Removed + " removed, " + result.Added + " auto-added, " +
                                 result.Refreshed + " refreshed, " +
                                 addedIds.Count + " new in defaults" +
                                 (result.KeptProtected > 0 ? ", " + result.KeptProtected + " protected node(s) kept." : ".");

            return result;
        }

        private static void SyncCustomFile(ImageDocument defaults, string customPath,
                                           HashSet<string> addedIds, HashSet<string> removedIds,
                                           bool autoAddNew, bool defaultIncludeCounts, Result result)
        {
            ImageDocument user = ImageDocument.LoadFromMarketplaceJson(File.ReadAllText(customPath));

            // Read before any title overrides.
            bool includeCounts = CapeMenuEditor.DetectItemCountInHeaders(user.Categories) ?? defaultIncludeCounts;
            CapeMenuEditor.ApplyHeaderTitleOverrides(user.Categories);

            var keptProtected = new List<ImageItem>();
            result.Removed = user.RemoveItemsById(removedIds, keptProtected);
            result.KeptProtected = keptProtected.Count;

            // Existing items get the latest data.
            result.Refreshed = user.RefreshItemsFrom(defaults, result.RefreshedThumbnailIds);
            if (autoAddNew && addedIds.Count > 0)
            {
                var alreadyHave = new HashSet<string>(
                    user.Categories.SelectMany(c => c.Items).Select(i => i.Id).Where(id => !string.IsNullOrEmpty(id)),
                    StringComparer.OrdinalIgnoreCase);

                var placements = defaults.Categories
                    .SelectMany(c => c.Items.Select(i => (Item: i, CategoryName: c.Name)))
                    .Where(x => addedIds.Contains(x.Item.Id) && !alreadyHave.Contains(x.Item.Id))
                    .ToList();

                if (PutNewInNewCapesCategory && placements.Count > 0)
                {
                    user.EnsureCategory(NewCapesCategoryName, atTop: true);
                    placements = placements.Select(p => (Item: p.Item, CategoryName: NewCapesCategoryName)).ToList();
                }

                result.Added = user.AddItemsFrom(defaults, placements).Count;
            }

            if (!result.CustomFileChanged)
                return;

            File.Copy(customPath, customPath + ".bak", true);

            string temp = customPath + ".tmp";
            File.WriteAllText(temp, user.ToJson(indented: true, includeItemCountInCategoryName: includeCounts));
            File.Copy(temp, customPath, true);
            File.Delete(temp);
        }
    }
}