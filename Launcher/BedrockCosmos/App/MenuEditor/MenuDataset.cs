using BedrockCosmos.App.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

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
    internal static class EditorContexts
    {
        public const string Cape = "Cape";
        public const string SkinPack = "SkinPack";
    }

    internal abstract class MenuDataset
    {
        private static readonly MenuDataset Capes = new CapeDataset();
        private static readonly MenuDataset SkinPacks = new SkinPackDataset();

        public static MenuDataset For(string context)
        {
            return context == EditorContexts.SkinPack ? SkinPacks : Capes;
        }

        public abstract string Context { get; }
        public abstract bool UsesRarity { get; }
        public abstract bool AllowsMultipleCategories { get; } // Disable adding/destination categories.
        public abstract bool UsesNewMarkers { get; } // If "new" markers (CapesSyncState.json) apply to this dataset, may rework.
        public abstract int ThumbnailAspectWidth { get; }
        public abstract int ThumbnailAspectHeight { get; }
        public abstract int ItemWidth { get; }
        public abstract float ThumbnailDecodeScale { get; } // How much bigger than standard cache size are decoded.
        public abstract Size PreviewImageSize { get; }
        public abstract float PreviewWidthRatio { get; }
        public abstract bool CatalogIsSlow { get; } // Displays a loading message if true, good for loading multiple files.
        public abstract string CustomFile { get; }
        public abstract string ExportFileName { get; }
        public abstract bool HasLocalData { get; } // If anything on the disk to edit.

        public abstract IMenuDocument LoadMenu(out bool fromCustomFile); // Saved menu if one exists.
        public abstract IMenuDocument LoadDefaultMenu();
        public abstract IMenuDocument LoadCatalog(); // Everything that can be added to menu.
        public abstract IMenuDocument ParseImport(string json);
        public virtual void PrepareForDisplay(IMenuDocument document) { } // Touch-ups like header renames before putting in tree.

        // Applies dataset's look to a tree view (editor & add dialog).
        public void ApplyTo(ImageTreeView tree)
        {
            tree.AllowRarity = UsesRarity;
            tree.ThumbnailDecodeScale = ThumbnailDecodeScale;
            tree.SetItemAspect(ItemWidth, ThumbnailAspectWidth, ThumbnailAspectHeight);
        }

        private sealed class CapeDataset : MenuDataset
        {
            public override string Context => EditorContexts.Cape;
            public override bool UsesRarity => true;
            public override bool AllowsMultipleCategories => true;
            public override bool UsesNewMarkers => true;
            public override int ThumbnailAspectWidth => 1;
            public override int ThumbnailAspectHeight => 1;
            public override int ItemWidth => 64;
            public override float ThumbnailDecodeScale => 1f;
            public override Size PreviewImageSize => new Size(110, 110);
            public override float PreviewWidthRatio => 1f;
            public override bool CatalogIsSlow => false;
            public override string CustomFile => PathDefinitions.CustomCapesFile;
            public override string ExportFileName => "Capes.json";
            public override bool HasLocalData => File.Exists(PathDefinitions.DefaultCapesFile) || File.Exists(PathDefinitions.CustomCapesFile);

            public override IMenuDocument LoadMenu(out bool fromCustomFile)
            {
                fromCustomFile = File.Exists(PathDefinitions.CustomCapesFile);
                string file = fromCustomFile ? PathDefinitions.CustomCapesFile : PathDefinitions.DefaultCapesFile;
                return ImageDocument.LoadFromMarketplaceJson(File.ReadAllText(file));
            }

            public override IMenuDocument LoadDefaultMenu()
            {
                var document = ImageDocument.LoadFromMarketplaceJson(File.ReadAllText(PathDefinitions.DefaultCapesFile));
                CapeMenuEditor.ApplyHeaderTitleOverrides(document.Categories);
                return document;
            }

            // Capes pick from the same file the menu resets to.
            public override IMenuDocument LoadCatalog() => LoadDefaultMenu();

            public override IMenuDocument ParseImport(string json) => ImageDocument.LoadFromMarketplaceJson(json);

            public override void PrepareForDisplay(IMenuDocument document)
            {
                CapeMenuEditor.ApplyHeaderTitleOverrides(document.Categories);
            }
        }

        private sealed class SkinPackDataset : MenuDataset
        {
            public override string Context => EditorContexts.SkinPack;
            public override bool UsesRarity => false;
            public override bool AllowsMultipleCategories => false;
            public override bool UsesNewMarkers => false;
            public override int ThumbnailAspectWidth => 16;
            public override int ThumbnailAspectHeight => 9;
            public override int ItemWidth => 114 + ImageTreeView.ThumbnailInset * 2;
            public override float ThumbnailDecodeScale => 114f / 64f; // 64 -> 114, and 128 -> 228 in HD.
            public override Size PreviewImageSize => new Size(196, 110); // Same margin as capes (button 128, image 110).
            public override float PreviewWidthRatio => 228f / 128f;
            public override bool CatalogIsSlow => true;
            public override string CustomFile => PathDefinitions.CustomSkinPackMenuFile;
            public override string ExportFileName => "MultiItemPage_PersonaSkinSelector_append.json";
            public override bool HasLocalData => File.Exists(PathDefinitions.DefaultSkinPackMenuFile) || File.Exists(PathDefinitions.CustomSkinPackMenuFile);

            public override IMenuDocument LoadMenu(out bool fromCustomFile)
            {
                fromCustomFile = File.Exists(PathDefinitions.CustomSkinPackMenuFile);
                return fromCustomFile
                    ? Load(PathDefinitions.CustomSkinPackMenuFile)
                    : LoadDefaultMenu();
            }

            public override IMenuDocument LoadDefaultMenu()
            {
                // Starts from empty menu if no default file is found.
                return File.Exists(PathDefinitions.DefaultSkinPackMenuFile)
                    ? Load(PathDefinitions.DefaultSkinPackMenuFile)
                    : SkinPackDocument.CreateEmpty();
            }

            private static SkinPackDocument Load(string file)
            {
                var document = SkinPackDocument.LoadFromSelectorJson(File.ReadAllText(file));
                LogWarnings(document, Path.GetFileName(file));
                return document;
            }

            // First copy of packs found from storefront pages (*Marketplace.json), then Legacy Vault.
            public override IMenuDocument LoadCatalog()
            {
                var catalog = SkinPackDocument.LoadCatalog(ReadPages());
                LogWarnings(catalog, "Skin pack catalog");
                return catalog;
            }

            // One file at a time, so a big page is released before the next one is read.
            private static IEnumerable<(string Source, string Category, string Json)> ReadPages()
            {
                if (Directory.Exists(PathDefinitions.MarketplacePagesDirectory))
                {
                    var files = Directory.GetFiles(PathDefinitions.MarketplacePagesDirectory, "*Marketplace.json", SearchOption.TopDirectoryOnly);
                    Array.Sort(files, StringComparer.OrdinalIgnoreCase);

                    foreach (string file in files)
                        if (TryRead(file, out string json))
                            yield return (Path.GetFileName(file), SkinPackDocument.CreatorCategoryName(file), json);
                }

                if (File.Exists(PathDefinitions.LegacyVaultFile) && TryRead(PathDefinitions.LegacyVaultFile, out string vaultJson))
                    yield return (Path.GetFileName(PathDefinitions.LegacyVaultFile), "Legacy Vault", vaultJson);
            }

            public override IMenuDocument ParseImport(string json)
            {
                return SkinPackDocument.LoadFromAnyJson(json);
            }

            private static bool TryRead(string file, out string json)
            {
                try
                {
                    json = File.ReadAllText(file);
                    return true;
                }
                catch (Exception ex)
                {
                    CosmosConsole.WriteLine($"Could not read {Path.GetFileName(file)} for the skin pack catalog: {ex.Message}");
                    json = null;
                    return false;
                }
            }

            private static void LogWarnings(SkinPackDocument document, string source)
            {
                foreach (string warning in document.LoadWarnings)
                    CosmosConsole.WriteLine($"{source}: {warning}");
            }
        }
    }
}
