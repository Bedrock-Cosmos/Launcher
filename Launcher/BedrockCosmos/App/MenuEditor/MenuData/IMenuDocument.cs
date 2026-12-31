using BedrockCosmos.App.UI;
using System.Collections.Generic;

// =============================================================================
// Bedrock Cosmos - Copyright (c) 2026 - 2027
//
// This file is part of Bedrock Cosmos, licensed under the MIT License.
// You must read and agree to the terms of the MIT License before using,
// copying, modifying, or distributing this code.
//
// MIT License - Full terms: https://opensource.org/licenses/MIT
// =============================================================================

namespace BedrockCosmos.App.MenuEditor
{
    // What the menu editor needs from a dataset's document, for capes or skin packs.
    public interface IMenuDocument
    {
        List<EditorCategory> Categories { get; } // What the tree view displays.
        List<EditorCategory> GetMissingCategories(IMenuDocument catalog, bool includeExisting = false); // Categories not in the documents (shown in add nodes menu).
        List<EditorNode> AddItemsFrom(IMenuDocument catalog, IEnumerable<(EditorNode Item, string CategoryName)> placements, // Copies picked catalog items into the document and returns the items that were added.
            bool keepDefaultOrder = true);
        CapeDocument.MergeResult MergeFromJson(string json, bool allowDuplicateIds); // Merges the items of an imported JSON file into this document.
        int RemoveItemsById(ISet<string> ids, List<EditorNode> keptProtected = null); // Removes items by ID if default jsons dropped them.
        int RefreshItemsFrom(IMenuDocument reference, List<string> changedThumbnailIds = null); // Updates items in reference with their latest metadata, leaving user edits alone. Returns how many changed.
        string ToJson(bool includeItemCountInCategoryName); // Builds the JSON that is saved/exported.
    }
}
