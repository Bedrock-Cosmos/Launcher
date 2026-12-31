using BedrockCosmos.App;
using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

// =============================================================================
// Bedrock Cosmos - Copyright (c) 2026 - 2027
//
// This file is part of Bedrock Cosmos, licensed under the MIT License.
// You must read and agree to the terms of the MIT License before using,
// copying, modifying, or distributing this code.
//
// MIT License - Full terms: https://opensource.org/licenses/MIT
// =============================================================================

namespace BedrockCosmos.Data
{
    internal class JsonParser
    {
        private static string consoleSender = "Parser";

        private static readonly JsonDocumentOptions _parseOptions = new JsonDocumentOptions
        {
            CommentHandling = JsonCommentHandling.Skip
        };

        internal static string ReadJsonFileContent(string filePath)
        {
            if (File.Exists(filePath))
            {
                return File.ReadAllText(filePath);
            }
            else
            {
                CosmosConsole.WriteLine(consoleSender, $"File not found: {filePath}");
                return string.Empty;
            }
        }

        internal static string AppendJsonToStart(string originalJsonContent, string jsonToAppendPath, string appendLocation)
        {
            // Appends to position 0, the start of the json
            string appendedJson = AppendJsonToSpecificLocation(originalJsonContent, jsonToAppendPath, appendLocation, 0);
            return appendedJson;
        }

        internal static string AppendJsonToEnd(string originalJsonContent, string jsonToAppendPath, string appendLocation)
        {
            if (File.Exists(jsonToAppendPath))
            {
                string jsonToAppendContent = File.ReadAllText(jsonToAppendPath);
                JsonObject originalJson = JsonNode.Parse(originalJsonContent, null, _parseOptions)?.AsObject();
                JsonObject jsonToAppend = JsonNode.Parse(jsonToAppendContent, null, _parseOptions)?.AsObject();
                JsonArray targetArray = SelectTokenAsArray(originalJson, appendLocation);

                if (targetArray != null)
                {
                    targetArray.Add(JsonNode.Parse(jsonToAppend.ToJsonString(), null, _parseOptions)); // Deep clone before inserting
                    return originalJson.ToJsonString();
                }
                else
                {
                    CosmosConsole.WriteLine(consoleSender, $"Could not find array at path: {appendLocation} in {originalJsonContent}");
                    return string.Empty;
                }
            }
            else
            {
                CosmosConsole.WriteLine(consoleSender, $"File not found: {jsonToAppendPath}");
                return string.Empty;
            }
        }

        internal static string AppendJsonToSpecificLocation(string originalJsonContent, string jsonToAppendPath, string appendLocation, int position)
        {
            if (File.Exists(jsonToAppendPath))
            {
                string jsonToAppendContent = File.ReadAllText(jsonToAppendPath);
                JsonObject originalJson = JsonNode.Parse(originalJsonContent, null, _parseOptions)?.AsObject();
                JsonObject jsonToAppend = JsonNode.Parse(jsonToAppendContent, null, _parseOptions)?.AsObject();
                JsonArray targetArray = SelectTokenAsArray(originalJson, appendLocation);

                if (targetArray != null)
                {
                    targetArray.Insert(position, JsonNode.Parse(jsonToAppend.ToJsonString(), null, _parseOptions)); // Deep clone before inserting
                    return originalJson.ToJsonString();
                }
                else
                {
                    CosmosConsole.WriteLine(consoleSender, $"Could not find array at path: {appendLocation} in {originalJsonContent}");
                    return string.Empty;
                }
            }
            else
            {
                CosmosConsole.WriteLine(consoleSender, $"File not found: {jsonToAppendPath}");
                return string.Empty;
            }
        }

        internal static string AppendJsonToSpecificRows(string originalJsonContent, string jsonToAppendPath, int position)
        {
            if (File.Exists(jsonToAppendPath))
            {
                string jsonToAppendContent = File.ReadAllText(jsonToAppendPath);

                JsonObject originalJson = JsonNode.Parse(originalJsonContent, null, _parseOptions)?.AsObject();
                JsonObject jsonToAppend = JsonNode.Parse(jsonToAppendContent, null, _parseOptions)?.AsObject();

                // Navigate to ["result"]["layout"][position]["rows"]
                JsonArray rowsArray = originalJson?["result"]?["layout"]?[position]?["rows"]?.AsArray();

                if (rowsArray == null)
                {
                    CosmosConsole.WriteLine(consoleSender, $"Could not find array at path: 'result.layout[{position}].rows' in {originalJsonContent}");
                    return string.Empty;
                }

                rowsArray.Insert(position, JsonNode.Parse(jsonToAppend.ToJsonString(), null, _parseOptions)); // Deep clone before inserting
                return originalJson.ToJsonString();
            }
            else
            {
                Console.WriteLine($"File not found: {jsonToAppendPath}");
                return string.Empty;
            }
        }

        internal static string AppendNews(string originalJsonContent)
        {
            string bannerDataPath = PathDefinitions.CustomJsonsDirectory + @"CurrentLoginAnnouncement.json";

            // Extra handling to ensure default news still displays
            if (string.IsNullOrWhiteSpace(originalJsonContent))
            {
                CosmosConsole.WriteLine(consoleSender, "Skipping session-start news append because the upstream response body was empty.");
                return originalJsonContent;
            }

            if (!LooksLikeJson(originalJsonContent))
            {
                CosmosConsole.WriteLine(consoleSender, $"Skipping session-start news append because the upstream response did not look like JSON. Response starts with: {GetContentSnippet(originalJsonContent)}");
                return originalJsonContent;
            }

            JsonObject originalJson = JsonNode.Parse(originalJsonContent, null, _parseOptions)?.AsObject();
            JsonArray announcementTargetArray = originalJson?["result"]?["messages"]?.AsArray();
            JsonArray inboxTargetArray = originalJson?["result"]?["inboxSummary"]?["categories"]?.AsArray();

            try
            {
                // Overwrite any existing official Minecraft LoginAnnouncement with our own
                bool loginAnnouncementExisted = false;
                if (announcementTargetArray != null)
                {
                    for (int i = announcementTargetArray.Count - 1; i >= 0; i--)
                    {
                        JsonObject msg = announcementTargetArray[i]?.AsObject();
                        if (msg != null && msg["surface"]?.GetValue<string>() == "LoginAnnouncement")
                        {
                            loginAnnouncementExisted = true;
                            announcementTargetArray.RemoveAt(i);
                        }
                    }
                }

                if (NewsManager.IsCurrentNewsNew())
                {
                    // Append front announcement
                    if (NewsManager.SendToNewsAnnouncement)
                    {
                        JsonObject bannerJson = JsonNode.Parse(File.ReadAllText(bannerDataPath), null, _parseOptions)?.AsObject();
                        announcementTargetArray?.Add(JsonNode.Parse(bannerJson.ToJsonString(), null, _parseOptions));
                    }

                    if (NewsManager.SendToNewsInbox)
                        NewsManager.AddNewsToHistory();

                    NewsManager.MarkCurrentNewsAsSeen();
                }

                if (loginAnnouncementExisted)
                {
                    CosmosConsole.WriteLine(consoleSender, "Overwrote existing official Minecraft LoginAnnouncement with custom news data.");
                }

                // Append Cosmos inbox
                JsonObject inboxJson = JsonNode.Parse(File.ReadAllText(NewsManager.NewsHistoryPath), null, _parseOptions)?.AsObject();
                inboxTargetArray?.Insert(0, JsonNode.Parse(inboxJson.ToJsonString(), null, _parseOptions));
                string updatedJson = originalJson?.ToJsonString();
                return string.IsNullOrWhiteSpace(updatedJson) ? originalJsonContent : updatedJson;
            }
            catch (JsonException ex)
            {
                CosmosConsole.WriteLine(consoleSender, $"Skipping session-start news append because the upstream response could not be parsed as JSON. Response starts with: {GetContentSnippet(originalJsonContent)} Error: {ex.Message}");
                return originalJsonContent;
            }
        }

        internal static string AppendPersonaProfile(string originalJsonContent)
        {
            string personaRow = PathDefinitions.ResponsesDirectory + @"MainPages\DressingRoom_PersonaProfile_Persona_append.json";
            string skinsRow = PathDefinitions.ResponsesDirectory + @"MainPages\DressingRoom_PersonaProfile_Skins_append.json";

            if (!File.Exists(personaRow) || !File.Exists(skinsRow))
            {
                CosmosConsole.WriteLine(consoleSender, $"Persona or skin row file for PersonaProfile was not found.");
                return originalJsonContent;
            }

            string personaToAppendContent = File.ReadAllText(personaRow);
            string skinsToAppendContent = File.ReadAllText(skinsRow);

            JsonObject originalJson = JsonNode.Parse(originalJsonContent, null, _parseOptions)?.AsObject();
            JsonObject personaToAppend = JsonNode.Parse(personaToAppendContent, null, _parseOptions)?.AsObject();
            JsonObject skinsToAppend = JsonNode.Parse(skinsToAppendContent, null, _parseOptions)?.AsObject();

            if (originalJson == null || personaToAppend == null || skinsToAppend == null)
            {
                CosmosConsole.WriteLine(consoleSender, "Failed to parse one or more JSON files.");
                return originalJsonContent;
            }

            JsonArray personaItemsToAdd = personaToAppend["items"]?.AsArray();
            JsonArray skinsItemsToAdd = skinsToAppend["items"]?.AsArray();

            if (personaItemsToAdd == null || skinsItemsToAdd == null)
            {
                CosmosConsole.WriteLine(consoleSender, "Could not find 'items' array in append files.");
                return originalJsonContent;
            }

            JsonArray rows = originalJson["result"]?["layout"]?[0]?["rows"]?.AsArray();

            if (rows == null)
            {
                CosmosConsole.WriteLine(consoleSender, $"Could not find array at path: 'result.layout[0].rows'");
                return originalJsonContent;
            }

            foreach (JsonNode rowNode in rows)
            {
                JsonObject rowObj = rowNode?.AsObject();
                if (rowObj == null || rowObj["controlId"]?.GetValue<string>() != "StoreRow")
                    continue;

                JsonArray components = rowObj["components"]?.AsArray();
                if (components == null)
                    continue;

                // Find which StoreRow this is by looking for a dropdownOptionComp
                // and checking its dropdownId
                int dropdownId = -1;
                JsonObject itemListComp = null;

                foreach (JsonNode compNode in components)
                {
                    JsonObject comp = compNode?.AsObject();
                    if (comp == null) continue;

                    string type = comp["type"]?.GetValue<string>();

                    if (type == "dropdownOptionComp")
                    {
                        // This will be -1 if the node doesn't exist (e.g. the first StoreRow
                        // has no dropdownOptionComp), defaults to -1 safely
                        dropdownId = comp["dropdownId"]?.GetValue<int>() ?? -1;
                    }
                    else if (type == "itemListComp")
                    {
                        itemListComp = comp;
                    }
                }

                if (itemListComp == null)
                    continue;

                JsonArray existingItems = itemListComp["items"]?.AsArray();
                if (existingItems == null)
                    continue;

                JsonArray itemsToAdd = null;
                if (dropdownId == 0)
                    itemsToAdd = personaItemsToAdd;
                else if (dropdownId == 1)
                    itemsToAdd = skinsItemsToAdd;
                else
                    continue;

                // Append each item, re-parsing so each JsonNode has no parent
                int insertIndex = 0;
                foreach (JsonNode item in itemsToAdd)
                {
                    existingItems.Insert(insertIndex, JsonNode.Parse(item.ToJsonString(), null, _parseOptions));
                    insertIndex++;
                }

                int newTotal = existingItems.Count;

                // Updates totals so all items are still shown in game
                itemListComp["totalItems"] = newTotal;
                JsonObject config = itemListComp["customStoreRowConfiguration"]?.AsObject();
                if (config != null)
                {
                    config["maxOffers"] = newTotal;
                }
            }

            return originalJson.ToJsonString();
        }

        internal static string AppendJsonToPersonaMenu(string originalJsonContent, string jsonToAppendPath)
        {
            string featuredItemsPath = PathDefinitions.ResponsesDirectory + @"MainPages\PersonaCategories\FeaturedPersonaItems_append.json";

            if (File.Exists(jsonToAppendPath))
            {
                string featuredItemsToAppendContent = File.ReadAllText(featuredItemsPath);
                string jsonToAppendContent = File.ReadAllText(jsonToAppendPath);
                JsonObject originalJson = JsonNode.Parse(originalJsonContent, null, _parseOptions)?.AsObject();
                JsonObject featuredItemsToAppend = JsonNode.Parse(featuredItemsToAppendContent, null, _parseOptions)?.AsObject();
                JsonObject jsonToAppend = JsonNode.Parse(jsonToAppendContent, null, _parseOptions)?.AsObject();
                JsonArray targetArray = originalJson?["result"]?["layout"]?[0]?["rows"]?.AsArray();
                JsonArray featuredItemsArray = featuredItemsToAppend?["rows"]?.AsArray();
                JsonArray appendArray = jsonToAppend?["rows"]?.AsArray();

                if (targetArray != null)
                {
                    foreach (JsonNode row in featuredItemsArray)
                    {
                        // Needs to be placed after dropdownId -1 for some reason or else skin display breaks
                        targetArray.Insert(1, JsonNode.Parse(row.ToJsonString(), null, _parseOptions));
                    }

                    int insertIndex = -1;
                    for (int i = 0; i < targetArray.Count; i++)
                    {
                        JsonObject rowObj = targetArray[i]?.AsObject();
                        if (rowObj != null && rowObj["controlId"]?.GetValue<string>() == "LightDropdown")
                        {
                            insertIndex = i;
                            break;
                        }
                    }

                    if (insertIndex != -1)
                    {
                        foreach (JsonNode row in appendArray)
                        {
                            targetArray.Insert(insertIndex, JsonNode.Parse(row.ToJsonString(), null, _parseOptions));
                            insertIndex++;
                        }
                    }
                    else
                    {
                        foreach (JsonNode row in appendArray)
                        {
                            targetArray.Add(JsonNode.Parse(row.ToJsonString(), null, _parseOptions));
                        }
                    }

                    return originalJson.ToJsonString();
                }
                else
                {
                    CosmosConsole.WriteLine(consoleSender, $"Could not find array at path: 'result.layout[0].rows' in {originalJsonContent}");
                    return originalJsonContent;
                }
            }
            else
            {
                CosmosConsole.WriteLine(consoleSender, $"File not found: {jsonToAppendPath}");
                return originalJsonContent;
            }
        }

        // Categories with no nodes, or no categories at all, give false.
        internal static bool ContainsNodes(string jsonContent)
        {
            if (string.IsNullOrWhiteSpace(jsonContent))
                return false;

            try
            {
                JsonNode root = JsonNode.Parse(jsonContent, null, _parseOptions);
                return root != null && ContainsNodes(root);
            }
            catch (JsonException)
            {
                return false;
            }
        }

        private static bool ContainsNodes(JsonNode node)
        {
            if (node is JsonObject obj)
            {
                if (obj["items"] is JsonArray items && items.Count > 0 && IsItemListComponent(obj))
                    return true;

                foreach (var property in obj)
                {
                    if (property.Value != null && ContainsNodes(property.Value))
                        return true;
                }
            }
            else if (node is JsonArray array)
            {
                foreach (JsonNode child in array)
                {
                    if (child != null && ContainsNodes(child))
                        return true;
                }
            }

            return false;
        }

        // ItemListComponent / PagedItemListComponent that hold capes/skin packs.
        private static bool IsItemListComponent(JsonObject component)
        {
            foreach (string key in new[] { "$type", "type" })
            {
                if (component[key] is JsonValue value && value.TryGetValue<string>(out string text) &&
                    text != null && text.IndexOf("ItemList", StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }

            return false;
        }

        internal static string AppendJsonToSkinPackMenu(string originalJsonContent, string jsonToAppendPath)
        {
            JsonObject originalJson = JsonNode.Parse(originalJsonContent, null, _parseOptions)?.AsObject();
            JsonArray rows = originalJson?["result"]?["layout"]?[0]?["rows"]?.AsArray();

            if (rows == null)
            {
                CosmosConsole.WriteLine(consoleSender, $"Could not find array at path: 'result.layout[0].rows' in {originalJsonContent}");
                return originalJsonContent;
            }

            InsertCosmosSkinPackRow(rows, jsonToAppendPath, SettingsManager.PinSkinPacks);

            if (!SettingsManager.ShowSkinPackAds)
            {
                RemoveNavButtonRow(rows, "dr.marketplace.get_more_skins");
                RemoveSkinPackRow(rows, "dr.header.featured_skins");
            }

            if (!SettingsManager.ShowUnownedSkinPacks)
                RemoveSkinPackRow(rows, "dr.classic_skins.purchasable");

            if (!SettingsManager.ShowMarketplacePassSkinPacks)
                RemoveSkinPackRow(rows, "Marketplace Pass");

            return originalJson.ToJsonString();
        }

        private static void InsertCosmosSkinPackRow(JsonArray rows, string jsonToAppendPath, bool pinToTop)
        {
            string dividerPath = PathDefinitions.ResponsesDirectory + @"MainPages\VerticalLineDivider_append.json";

            if (!File.Exists(jsonToAppendPath) || !File.Exists(dividerPath))
            {
                CosmosConsole.WriteLine(consoleSender, $"One or more files were not found: {jsonToAppendPath} / {dividerPath}");
                return;
            }

            JsonObject cosmosRow = JsonNode.Parse(File.ReadAllText(jsonToAppendPath), null, _parseOptions)?.AsObject();
            JsonObject divider = JsonNode.Parse(File.ReadAllText(dividerPath), null, _parseOptions)?.AsObject();

            if (cosmosRow == null || divider == null)
            {
                CosmosConsole.WriteLine(consoleSender, "Could not parse the skin pack row or divider.");
                return;
            }

            if (!ContainsNodes(cosmosRow))
            {
                CosmosConsole.WriteLine(consoleSender, "The skin pack menu has no nodes, so the Bedrock Cosmos category was not added.");
                return;
            }

            int customIndex = FindRowByTelemetryId(rows, "dr.classic_skins.custom_skin_section_title");

            if (customIndex == -1)
            {
                CosmosConsole.WriteLine(consoleSender, "Could not find the custom skins row, adding Cosmos skin packs to the end.");
                rows.Add(divider);
                rows.Add(cosmosRow);
                return;
            }

            if (pinToTop)
            {
                MoveCustomSkinPackList(rows[customIndex].AsObject(), cosmosRow);
                rows.Insert(customIndex, cosmosRow);
                rows.Insert(customIndex + 1, divider);
                return;
            }

            int dividerIndex = FindDividerAfter(rows, customIndex);

            if (dividerIndex == -1)
            {
                rows.Insert(customIndex + 1, divider);
                rows.Insert(customIndex + 2, cosmosRow);
            }
            else
            {
                rows.Insert(dividerIndex + 1, cosmosRow);
                rows.Insert(dividerIndex + 2, divider);
            }
        }

        // Moves the player's own custom skins list under the Cosmos header.
        private static void MoveCustomSkinPackList(JsonObject customRow, JsonObject cosmosRow)
        {
            JsonArray source = customRow["components"]?.AsArray();
            JsonArray target = cosmosRow["components"]?.AsArray();

            if (source == null || target == null)
                return;

            JsonNode ownedList = null;
            foreach (JsonNode component in source)
            {
                if (component?["type"]?.GetValue<string>() == "skinPackListComp" &&
                    component["isOwned"]?.GetValue<bool>() == true)
                {
                    ownedList = component;
                    break;
                }
            }

            if (ownedList == null)
                return;

            for (int i = target.Count - 1; i >= 0; i--)
            {
                if (target[i]?["type"]?.GetValue<string>() == "skinPackListComp")
                    target.RemoveAt(i);
            }

            int insertIndex = 0;
            for (int i = 0; i < target.Count; i++)
            {
                if (target[i]?["type"]?.GetValue<string>() == "headerComp")
                {
                    insertIndex = i + 1;
                    break;
                }
            }

            // Leaves unowned list in old spot to move the custom skin slot up.
            int ownedIndex = source.IndexOf(ownedList);
            source[ownedIndex] = new JsonObject
            {
                ["isOwned"] = false,
                ["type"] = "skinPackListComp",
                ["$type"] = "SkinPackListComponent"
            };
            target.Insert(insertIndex, ownedList);
        }

        private static void RemoveNavButtonRow(JsonArray rows, string navButtonName)
        {
            for (int i = rows.Count - 1; i >= 0; i--)
            {
                if (rows[i]?["controlId"]?.GetValue<string>() == "NavButtonRow" &&
                    rows[i].ToJsonString().Contains($"\"{navButtonName}\""))
                {
                    rows.RemoveAt(i);
                }
            }
        }

        // Removes a row along with the divider under it. The last row has none under it,
        // so the divider above it is removed instead.
        private static void RemoveSkinPackRow(JsonArray rows, string telemetryId)
        {
            int rowIndex = FindRowByTelemetryId(rows, telemetryId);

            if (rowIndex == -1)
            {
                CosmosConsole.WriteLine(consoleSender, $"Could not find skin pack row to remove: {telemetryId}");
                return;
            }

            rows.RemoveAt(rowIndex);

            // Search forward in case another untitled row sits before the divider.
            int dividerIndex = FindDividerAfter(rows, rowIndex - 1);

            if (dividerIndex != -1)
                rows.RemoveAt(dividerIndex);
            else if (rowIndex > 0 && IsDivider(rows[rowIndex - 1]))
                rows.RemoveAt(rowIndex - 1);
        }

        private static int FindRowByTelemetryId(JsonArray rows, string telemetryId)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i]?["telemetryId"]?.GetValue<string>() == telemetryId)
                    return i;
            }

            return -1;
        }

        // Stops at the next titled section, so another section's divider is never picked up.
        private static int FindDividerAfter(JsonArray rows, int index)
        {
            for (int i = index + 1; i < rows.Count; i++)
            {
                if (IsDivider(rows[i]))
                    return i;

                if (rows[i]?["telemetryId"] != null)
                    break;
            }

            return -1;
        }

        private static bool IsDivider(JsonNode row)
        {
            return row?["controlId"]?.GetValue<string>() == "VerticalLineDivider";
        }

        internal static string AppendJsonToEmotesMenu(string originalJsonContent, string emotesPath, string dividerPath)
        {
            if (!File.Exists(emotesPath) || !File.Exists(dividerPath))
            {
                CosmosConsole.WriteLine(consoleSender, $"One or more files were not found: {emotesPath} / {dividerPath}");
                return originalJsonContent;
            }

            JsonObject originalJson = JsonNode.Parse(originalJsonContent, null, _parseOptions)?.AsObject();
            JsonArray emoteRows = JsonNode.Parse(File.ReadAllText(emotesPath), null, _parseOptions)?.AsArray(); // Root is an array.
            JsonObject divider = JsonNode.Parse(File.ReadAllText(dividerPath), null, _parseOptions)?.AsObject();
            JsonArray rows = originalJson?["result"]?["layout"]?[0]?["rows"]?.AsArray();

            if (rows == null || emoteRows == null || divider == null)
            {
                CosmosConsole.WriteLine(consoleSender, "Could not parse rows, emotes, or divider for emotes append.");
                return originalJsonContent;
            }

            int ownedIndex = -1;
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i]?.ToJsonString().Contains("dr.collector_title.owned") == true)
                {
                    ownedIndex = i;
                    break;
                }
            }

            if (ownedIndex == -1)
            {
                CosmosConsole.WriteLine(consoleSender, "Could not find dr.collector_title.owned row.");
                return originalJsonContent;
            }

            // Find the first VerticalLineDivider after Owned row.
            int dividerIndex = -1;
            for (int i = ownedIndex + 1; i < rows.Count; i++)
            {
                if (rows[i]?["controlId"]?.GetValue<string>() == "VerticalLineDivider")
                {
                    dividerIndex = i;
                    break;
                }
            }

            if (dividerIndex == -1)
            {
                CosmosConsole.WriteLine(consoleSender, "Could not find VerticalLineDivider after the owned row.");
                return originalJsonContent;
            }

            int insertIndex = dividerIndex + 1;
            foreach (JsonNode row in emoteRows)
            {
                rows.Insert(insertIndex++, JsonNode.Parse(row.ToJsonString(), null, _parseOptions)); // Re-parse.
            }
            rows.Insert(insertIndex, JsonNode.Parse(divider.ToJsonString(), null, _parseOptions));

            return originalJson.ToJsonString();
        }

        internal static string ExtractPlayfabSearchId(string originalPlayfabData)
        {
            // UUID Pattern
            string pattern = @"\b[a-f0-9]{8}-[a-f0-9]{4}-[a-f0-9]{4}-[a-f0-9]{4}-[a-f0-9]{12}\b";
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
            Match match = regex.Match(originalPlayfabData);

            if (match.Success)
                return match.Value;
            else
                return string.Empty;
        }

        // Replaces Newtonsoft's SelectToken() for simple dot-notation paths on a JsonObject.
        // Supports dot-separated keys and integer array indices, e.g. "result.layout.0.rows".
        // Does not support JSONPath wildcards or filter expressions.
        private static JsonArray SelectTokenAsArray(JsonObject root, string path)
        {
            if (root == null || string.IsNullOrWhiteSpace(path))
                return null;

            // Normalise: "result.layout[0].rows" -> "result.layout.0.rows"
            path = Regex.Replace(path, @"\[(\d+)\]", ".$1").TrimStart('.');

            string[] segments = path.Split('.');
            JsonNode current = root;

            foreach (string segment in segments)
            {
                if (current == null)
                    return null;

                int index;
                if (int.TryParse(segment, out index))
                    current = current.AsArray()?[index];
                else
                    current = current.AsObject()?[segment];
            }

            return current?.AsArray();
        }

        internal static bool LooksLikeJson(string content)
        {
            string trimmedContent = content.TrimStart();
            return trimmedContent.StartsWith("{") || trimmedContent.StartsWith("[");
        }

        private static string GetContentSnippet(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return "[EMPTY]";

            string singleLine = content.TrimStart().Replace("\r", " ").Replace("\n", " ");
            return singleLine.Length <= 80 ? singleLine : singleLine.Substring(0, 80) + "...";
        }
    }
}