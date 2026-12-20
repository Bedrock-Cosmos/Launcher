using BedrockCosmos.App.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

// =============================================================================
// Bedrock Cosmos - Copyright (c) 2026
//
// This file is part of Bedrock Cosmos, licensed under the MIT License.
// You must read and agree to the terms of the MIT License before using,
// copying, modifying, or distributing this code.
//
// MIT License - Full terms: https://opensource.org/licenses/MIT
// =============================================================================

namespace BedrockCosmos.App.MenuEditor
{
    public sealed class SkinPackDocument : IMenuDocument
    {
        public const string CategoryName = "Bedrock Cosmos Skins";
        public const string SelectorPagePrefix = "MultiItemPage_PersonaSkinSelector%7cSkinPack_"; // Opening to viewer response.
        public const string DetailPagePrefix = "ItemDetail_";
        public const string OwnedOwnership = "Purchased";

        private const string SelectorControlId = "SkinPackList";
        private const string SkinPackIdentityType = "skinpack";

        private static readonly JsonDocumentOptions ParseOptions = new JsonDocumentOptions
        {
            CommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        // Trims Legacy Vault creator names to just be Minecraft.
        private static readonly Regex MinecraftCreatorSuffix =
            new Regex(@"^\s*Minecraft\s*\(.+\)\s*$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex TrailingCountRegex = new Regex(@"\s*\(\d+\)\s*$", RegexOptions.Compiled);

        private const string DefaultRowJson = @"{
  ""controlId"": ""SkinPackList"",
  ""components"": [
    {
      ""text"": {
        ""value"": ""Bedrock Cosmos Skins"",
        ""style"": {
          ""highlightColor"": [],
          ""alignment"": ""Left"",
          ""textColor"": [ 1.0, 1.0, 1.0 ],
          ""font"": ""MinecraftTen"",
          ""showBackground"": false,
          ""showOutline"": false,
          ""indent"": 0.0,
          ""buttonWidth"": 0.0,
          ""color"": [],
          ""offerControlIdType"": ""None"",
          ""outlineColor"": []
        },
        ""replacements"": []
      },
      ""type"": ""headerComp"",
      ""$type"": ""HeaderComponent""
    },
    {
      ""isOwned"": false,
      ""type"": ""skinPackListComp"",
      ""$type"": ""SkinPackListComponent""
    },
    {
      ""items"": [],
      ""totalItems"": 0,
      ""linksTo"": ""MultiItemPage_Inventory"",
      ""linksToInfo"": {
        ""linksTo"": ""MultiItemPage_Inventory"",
        ""linkType"": ""marketplace_inventory"",
        ""displayType"": ""store_layout.store_data_driven_screen"",
        ""navigateInPlace"": false
      },
      ""customStoreRowConfiguration"": {
        ""seeAllVisible"": false,
        ""maxOffers"": 0,
        ""arrowsVisible"": false,
        ""visibleOffersPerRow"": 0
      },
      ""type"": ""itemListComp"",
      ""$type"": ""ItemListComponent""
    }
  ],
  ""telemetryId"": ""dr.classic_skins.custom_skin_section_title""
}";

        // Skin selector row (header, skinPackListComp, wrapper settings). Items are rebuilt from _itemNodes on export.
        private readonly JsonObject _row;

        private readonly string _originalHeader;

        // MENU document: the selector-form JSON of each item, written out as is.
        // CATALOG document: the raw storefront JSON of each item, converted when the item is added to a menu.
        private readonly Dictionary<ImageItem, JsonObject> _itemNodes = new Dictionary<ImageItem, JsonObject>();

        public List<ImageCategory> Categories { get; } = new List<ImageCategory>();

        // Things worth logging after loading (damaged files, entries that can't be used).
        public List<string> LoadWarnings { get; } = new List<string>();

        private SkinPackDocument(JsonObject row)
        {
            _row = row;
            _originalHeader = GetHeaderText(row);
            Categories.Add(new ImageCategory { Name = CategoryName, IsExpanded = true });
        }

        public static SkinPackDocument CreateEmpty()
        {
            return new SkinPackDocument(ParseObject(DefaultRowJson));
        }

        public static SkinPackDocument LoadFromSelectorJson(string json)
        {
            JsonNode root = JsonNode.Parse(json, null, ParseOptions);
            JsonObject row = FindSelectorRow(root);
            if (row == null)
                throw new FormatException("JSON is not a skin pack selector row.");

            return FromSelectorRow(row);
        }

        public static SkinPackDocument LoadFromAnyJson(string json)
        {
            JsonNode root = JsonNode.Parse(json, null, ParseOptions);
            JsonObject row = FindSelectorRow(root);
            if (row != null)
                return FromSelectorRow(row);

            var document = CreateEmpty();
            document.AppendOffers(ExtractSkinPackOffers(json), keepExisting: false, result: null);
            return document;
        }

        // Builds "Add skin pack" picks from *Marketplace.jsons then LegacyVault.json, one category per page.
        public static SkinPackDocument LoadCatalog(IEnumerable<(string Source, string Category, string Json)> pages)
        {
            var document = CreateEmpty();
            document.Categories.Clear();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var page in pages)
            {
                List<JsonObject> offers;
                try
                {
                    offers = ExtractSkinPackOffers(page.Json);
                }
                catch (JsonException ex)
                {
                    document.LoadWarnings.Add($"{page.Source}: not valid JSON ({ex.Message})");
                    continue;
                }

                var category = new ImageCategory { Name = page.Category, IsExpanded = true };

                foreach (var offer in offers)
                {
                    string id = GetString(offer["id"]);
                    if (!seen.Add(id))
                        continue; // Already listed under an earlier page.

                    var item = CreateItem(offer);
                    category.Items.Add(item);
                    document._itemNodes[item] = BuildSelectorItem(offer); // Keeps the trimmed form only, big storefront entry is dropped.
                }

                if (category.Items.Count > 0)
                    document.Categories.Add(category);
                else
                    document.LoadWarnings.Add($"{page.Source}: no new skin packs found.");
            }

            return document;
        }

        // Used for category names in add node menu.
        public static string CreatorCategoryName(string fileName)
        {
            string name = System.IO.Path.GetFileNameWithoutExtension(fileName) ?? "";

            if (name.EndsWith("Marketplace", StringComparison.OrdinalIgnoreCase))
                name = name.Substring(0, name.Length - "Marketplace".Length);

            name = Regex.Replace(name.Replace('_', ' '), @"\s+", " ").Trim();
            return name.Length == 0 ? "Marketplace Skin Packs" : name + "'s Skin Packs";
        }

        public int? GetSkinCount(ImageItem item)
        {
            if (!_itemNodes.TryGetValue(item, out var node))
            {
                var match = _itemNodes.Keys.FirstOrDefault(k => string.Equals(k.Id, item.Id, StringComparison.OrdinalIgnoreCase));
                if (match == null || !_itemNodes.TryGetValue(match, out node))
                    return null;
            }

            return node["statistics"]?["skins"] is JsonValue value && value.TryGetValue<int>(out int skins) ? skins : (int?)null;
        }

        private static SkinPackDocument FromSelectorRow(JsonObject row)
        {
            var document = new SkinPackDocument(row);
            var items = document.Categories[0].Items;

            foreach (var component in GetComponents(row))
            {
                if (GetString(component["$type"]) != "ItemListComponent" || !(component["items"] is JsonArray array))
                    continue;

                foreach (var node in array.OfType<JsonObject>())
                {
                    if (string.IsNullOrEmpty(GetString(node["id"])))
                    {
                        document.LoadWarnings.Add("A pack in the skin selector has no id and was skipped.");
                        continue;
                    }

                    var item = CreateItem(node);
                    items.Add(item);
                    document._itemNodes[item] = node;
                }
            }

            return document;
        }

        public List<ImageCategory> GetMissingCategories(IMenuDocument catalog, bool includeExisting = false)
        {
            var source = (SkinPackDocument)catalog;
            var have = new HashSet<string>(
                Categories.SelectMany(c => c.Items).Select(i => i.Id).Where(id => !string.IsNullOrEmpty(id)),
                StringComparer.OrdinalIgnoreCase);

            var result = new List<ImageCategory>();
            foreach (var category in source.Categories)
            {
                var available = category.Items
                    .Where(i => !string.IsNullOrEmpty(i.Id) && (includeExisting || !have.Contains(i.Id)))
                    .ToList();

                if (available.Count > 0)
                    result.Add(new ImageCategory { Name = category.Name, Items = available, IsExpanded = true });
            }

            return result;
        }

        public List<ImageItem> AddItemsFrom(IMenuDocument catalog, IEnumerable<(ImageItem Item, string CategoryName)> placements,
            bool keepDefaultOrder = true)
        {
            var source = (SkinPackDocument)catalog;

            var catalogOrder = new Dictionary<ImageItem, int>();
            int index = 0;
            foreach (var item in source.Categories.SelectMany(c => c.Items))
                catalogOrder[item] = index++;

            var have = new HashSet<string>(
                Categories.SelectMany(c => c.Items).Select(i => i.Id).Where(id => !string.IsNullOrEmpty(id)),
                StringComparer.OrdinalIgnoreCase);

            var target = EnsureCategory();
            var added = new List<ImageItem>();

            foreach (var placement in placements.OrderBy(p => catalogOrder.TryGetValue(p.Item, out int position) ? position : int.MaxValue))
            {
                if (string.IsNullOrEmpty(placement.Item.Id) || !have.Add(placement.Item.Id))
                    continue; // A pack can only be in the menu once.

                if (!source._itemNodes.TryGetValue(placement.Item, out var raw))
                    continue;

                target.Items.Add(placement.Item);
                _itemNodes[placement.Item] = BuildSelectorItem(raw);
                added.Add(placement.Item);
            }

            target.IsExpanded = true;
            return added;
        }

        public ImageDocument.MergeResult MergeFromJson(string json, bool allowDuplicateIds)
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new ArgumentException("JSON is empty.", nameof(json));

            var offers = ExtractSkinPackOffers(json); // Throws before anything is changed.
            var result = new ImageDocument.MergeResult();
            AppendOffers(offers, keepExisting: true, result: result);
            return result;
        }

        public string ToJson(bool includeItemCountInCategoryName)
        {
            JsonObject row = (JsonObject)_row.DeepClone();
            var items = Categories.SelectMany(c => c.Items).Where(i => _itemNodes.ContainsKey(i)).ToList();

            foreach (var component in GetComponents(row))
            {
                string type = GetString(component["$type"]);

                if (type == "HeaderComponent")
                {
                    if (component["text"] is JsonObject text)
                        text["value"] = BuildHeaderText();
                }
                else if (type == "ItemListComponent")
                {
                    var array = new JsonArray();
                    foreach (var item in items)
                    {
                        var node = (JsonObject)_itemNodes[item].DeepClone();
                        node["id"] = item.Id;
                        node["title"] = item.Title;
                        array.Add(node);
                    }

                    component["items"] = array;
                    component["totalItems"] = items.Count;

                    if (component["customStoreRowConfiguration"] is JsonObject config)
                        config["maxOffers"] = items.Count;
                }
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // Keeps ' & and accents readable instead of \uXXXX.
            };

            return row.ToJsonString(options);
        }

        // Turns a storefront listing entry (LegacyVault / Marketplace) into the trimmed form the skin selector uses.
        public static JsonObject BuildSelectorItem(JsonObject raw)
        {
            string id = GetString(raw["id"]);
            var item = new JsonObject();

            item["id"] = id;
            item["contentType"] = GetString(raw["contentType"]) ?? "MarketplaceDurableCatalog_V1.2";
            item["title"] = GetString(raw["title"]);

            string creator = GetString(raw["creatorName"]);
            if (creator != null)
                item["creatorName"] = NormalizeCreatorName(creator);

            if (raw["thumbnail"] is JsonObject thumbnail)
                item["thumbnail"] = thumbnail.DeepClone();

            item["linksToInfo"] = BuildLink(SelectorPagePrefix + id, "pageId", "store_layout.skin_selector_screen");

            if (raw["statistics"] is JsonObject statistics)
                item["statistics"] = statistics.DeepClone();

            item["ownership"] = OwnedOwnership;

            string packType = GetString(raw["packType"]);
            if (packType != null)
                item["packType"] = packType;

            if (raw["packIdentity"] is JsonArray identities)
            {
                var skinIdentities = identities.OfType<JsonObject>().Where(IsSkinPackIdentity).ToList();
                var kept = skinIdentities.Count > 0 ? skinIdentities : identities.OfType<JsonObject>().ToList();

                var array = new JsonArray();
                foreach (var identity in kept)
                    array.Add(identity.DeepClone());
                item["packIdentity"] = array;
            }

            string videoUrl = GetString(raw["videoUrl"]);
            if (!string.IsNullOrEmpty(videoUrl))
                item["videoUrl"] = videoUrl;

            if (raw["startDate"] is JsonValue startDate && GetString(startDate) != null)
                item["startDate"] = GetString(startDate);

            item["namedLinksToInfoMap"] = new JsonObject
            {
                ["dr.expanded_skins"] = BuildLink(SelectorPagePrefix + id, "pageId", "store_layout.skin_selector_screen"),
                ["dr.see_in_store"] = BuildLink(DetailPagePrefix + id, "pageId", "store_layout.store_data_driven_screen")
            };

            return item;
        }

        public static string NormalizeCreatorName(string name)
        {
            return MinecraftCreatorSuffix.IsMatch(name) ? "Minecraft" : name;
        }

        private static JsonObject BuildLink(string linksTo, string linkType, string displayType)
        {
            return new JsonObject
            {
                ["linksTo"] = linksTo,
                ["linkType"] = linkType,
                ["displayType"] = displayType,
                ["navigateInPlace"] = false
            };
        }

        // Adds offers that aren't in the menu yet.
        private void AppendOffers(IEnumerable<JsonObject> offers, bool keepExisting, ImageDocument.MergeResult result)
        {
            var target = EnsureCategory();
            var known = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (keepExisting)
                foreach (var existing in Categories.SelectMany(c => c.Items))
                    if (!string.IsNullOrEmpty(existing.Id))
                        known.Add(existing.Id);

            foreach (var offer in offers)
            {
                string id = GetString(offer["id"]);
                var item = CreateItem(offer);

                if (!known.Add(id))
                {
                    result?.SkippedDuplicates.Add(item);
                    continue;
                }

                target.Items.Add(item);
                _itemNodes[item] = BuildSelectorItem(offer);

                if (result != null)
                    result.ItemsAdded++;
            }
        }

        // Category all packs live in.
        private ImageCategory EnsureCategory()
        {
            var category = Categories.FirstOrDefault();
            if (category == null)
            {
                category = new ImageCategory { Name = CategoryName, IsExpanded = true };
                Categories.Add(category);
            }

            return category;
        }

        // Header text of the row. Keeps the file's own wording unless the category was renamed in the editor.
        private string BuildHeaderText()
        {
            string name = StripTrailingCount(Categories.FirstOrDefault()?.Name)?.Trim();

            if (string.IsNullOrEmpty(name) || string.Equals(name, CategoryName, StringComparison.Ordinal))
                return _originalHeader ?? "Bedrock Cosmos Skins";

            return name;
        }

        private static string StripTrailingCount(string name)
        {
            return string.IsNullOrEmpty(name) ? name : TrailingCountRegex.Replace(name, "");
        }

        private static string GetHeaderText(JsonObject row)
        {
            foreach (var component in GetComponents(row))
                if (GetString(component["$type"]) == "HeaderComponent")
                    return GetString(component["text"]?["value"]);

            return null;
        }

        private static IEnumerable<JsonObject> GetComponents(JsonObject row)
        {
            return row["components"] is JsonArray components ? components.OfType<JsonObject>().ToList() : new List<JsonObject>();
        }

        private static ImageItem CreateItem(JsonObject node)
        {
            return new ImageItem
            {
                Id = GetString(node["id"]),
                Title = GetString(node["title"]),
                // Tries urlWithResolution first to save memory, this is depreciated so only works on some older packs.
                ThumbnailUrl = FirstNonEmpty(GetString(node["thumbnail"]?["urlWithResolution"]), GetString(node["thumbnail"]?["url"]))
            };
        }

        private static JsonObject FindSelectorRow(JsonNode node) // Can be file's root or sit inside a full page.
        {
            if (node is JsonObject obj)
            {
                if (GetString(obj["controlId"]) == SelectorControlId && obj["components"] is JsonArray)
                    return obj;

                foreach (var property in obj)
                {
                    if (property.Value == null)
                        continue;

                    var found = FindSelectorRow(property.Value);
                    if (found != null)
                        return found;
                }
            }
            else if (node is JsonArray array)
            {
                foreach (var child in array)
                {
                    if (child == null)
                        continue;

                    var found = FindSelectorRow(child);
                    if (found != null)
                        return found;
                }
            }

            return null;
        }

        // Every skin pack listing under any "items" array of a storefront page.
        public static List<JsonObject> ExtractSkinPackOffers(string json)
        {
            var found = new List<JsonObject>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using (var document = JsonDocument.Parse(json, ParseOptions))
                CollectOffers(document.RootElement, found, seen);

            return found;
        }

        private static void CollectOffers(JsonElement element, List<JsonObject> found, HashSet<string> seen)
        {
            if (element.ValueKind == JsonValueKind.Object)
            {
                foreach (var property in element.EnumerateObject())
                {
                    if (property.Name == "items" && property.Value.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var entry in property.Value.EnumerateArray())
                        {
                            if (entry.ValueKind == JsonValueKind.Object && IsSkinPackOffer(entry) && seen.Add(GetString(entry, "id")))
                                found.Add((JsonObject)JsonNode.Parse(entry.GetRawText()));
                        }
                    }

                    CollectOffers(property.Value, found, seen);
                }
            }
            else if (element.ValueKind == JsonValueKind.Array)
            {
                foreach (var child in element.EnumerateArray())
                    CollectOffers(child, found, seen);
            }
        }

        // Listing counts as a skin pack if it has an id, a title, and a "skinpack" pack identity.
        private static bool IsSkinPackOffer(JsonElement entry)
        {
            if (string.IsNullOrEmpty(GetString(entry, "id")) || string.IsNullOrEmpty(GetString(entry, "title")))
                return false;

            if (!entry.TryGetProperty("packIdentity", out var identities) || identities.ValueKind != JsonValueKind.Array)
                return false;

            foreach (var identity in identities.EnumerateArray())
            {
                if (identity.ValueKind == JsonValueKind.Object
                    && string.Equals(GetString(identity, "type"), SkinPackIdentityType, StringComparison.OrdinalIgnoreCase)
                    && !string.IsNullOrEmpty(GetString(identity, "uuid")))
                    return true;
            }

            return false;
        }

        private static string GetString(JsonElement element, string name)
        {
            return element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        }

        private static bool IsSkinPackIdentity(JsonObject identity)
        {
            return string.Equals(GetString(identity["type"]), SkinPackIdentityType, StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrEmpty(GetString(identity["uuid"]));
        }

        // urlWithResolution may be missing (null or empty).
        private static string FirstNonEmpty(string first, string second)
        {
            return string.IsNullOrWhiteSpace(first) ? second : first;
        }

        private static JsonObject ParseObject(string json)
        {
            return (JsonObject)JsonNode.Parse(json); // Always a fresh node, node can only have one parent.
        }

        private static string GetString(JsonNode node)
        {
            return node is JsonValue value && value.TryGetValue<string>(out var s) ? s : null;
        }
    }
}
