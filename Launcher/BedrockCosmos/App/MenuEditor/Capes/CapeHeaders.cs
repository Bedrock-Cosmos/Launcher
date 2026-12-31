using BedrockCosmos.App.UI;
using System;
using System.Collections.Generic;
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

namespace BedrockCosmos.App.MenuEditor
{
    // Stored in TreeViewNode.Tag for every cape.
    public class CapeItemData
    {
        public string Id { get; set; }
        public string ThumbnailUrl { get; set; }
    }

    public static class CapeHeaders
    {
        private static readonly Regex TrailingNumberRegex = new Regex(@"\s*\(\d+\)\s*$", RegexOptions.Compiled);

        // Dictionary for updating category titles.
        private static readonly Dictionary<string, string> HeaderTitleOverrides =
            new Dictionary<string, string>
            {
                { "dr.collector_title.owned", "Default Capes" },
                { "Click on \'\'By Creator\'\'", "Creator Capes" }
            };

        // Gives more friendly names from dictionary to parent nodes in menu editor.
        public static string NormalizeCategoryName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return name;

            name = StripTrailingNumber(name);

            foreach (var pair in HeaderTitleOverrides)
            {
                if (name.StartsWith(pair.Key, StringComparison.OrdinalIgnoreCase))
                    return pair.Value; // First match wins
            }

            return name;
        }

        public static void ApplyHeaderTitleOverrides(IEnumerable<EditorCategory> categories)
        {
            if (categories == null)
                return;

            foreach (var category in categories)
            {
                if (!string.IsNullOrEmpty(category.Name))
                    category.Name = NormalizeCategoryName(category.Name);
            }
        }

        public static bool? DetectItemCountInHeaders(IEnumerable<EditorCategory> categories)
        {
            if (categories == null)
                return null;

            bool sawStandardHeaderWithoutCount = false;

            foreach (var category in categories)
            {
                if (string.IsNullOrEmpty(category.Name))
                    continue;

                var match = TrailingNumberRegex.Match(category.Name);

                if (match.Success)
                {
                    // Only counts if the number equals the real item count.
                    // Otherwise it's probably part of the name (like "Halloween Cape (2026)").
                    if (int.TryParse(Regex.Match(match.Value, @"\d+").Value, out int number) &&
                        number == category.Items.Count)
                        return true;

                    continue;
                }

                if (!IsSpecialHeader(category.Name)) // Ignores headers that have special title replacement cases (like Creator Capes).
                    sawStandardHeaderWithoutCount = true;
            }

            return sawStandardHeaderWithoutCount ? (bool?)false : null;
        }

        private static bool IsSpecialHeader(string name)
        {
            foreach (var key in HeaderTitleOverrides.Keys)
            {
                if (name.StartsWith(key, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        public static string StripTrailingNumber(string title)
        {
            if (string.IsNullOrEmpty(title))
                return title;

            return TrailingNumberRegex.Replace(title, "");
        }
    }
}