using BedrockCosmos.App.UI;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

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

        // Both datasets, in the order they are synced.
        public static IEnumerable<MenuDataset> All => new[] { Capes, SkinPacks };

        public abstract string Context { get; }
        public abstract string DisplayName { get; } // For logs.
        public abstract bool UsesRarity { get; }
        public abstract bool AllowsMultipleCategories { get; } // Disable adding/destination categories.
        public abstract int ThumbnailAspectWidth { get; }
        public abstract int ThumbnailAspectHeight { get; }
        public abstract int ItemWidth { get; }
        public abstract float ThumbnailDecodeScale { get; } // How much bigger than standard cache size are decoded.
        public abstract Size PreviewImageSize { get; }
        public abstract float PreviewWidthRatio { get; }
        public abstract string DefaultFile { get; }
        public abstract string CustomFile { get; }
        public abstract string SyncStateFile { get; }
        public abstract string ExportFileName { get; }
        public abstract bool HasLocalData { get; } // If anything on the disk to edit.

        public EditorContextSettings Settings => SettingsManager.EditorFor(Context);

        public abstract IMenuDocument ParseFile(string path); // Reads menu file as is.
        public abstract IMenuDocument ParseImport(string json);
        public virtual void PrepareForDisplay(IMenuDocument document) { } // Touch-ups like header renames before putting in tree.
        public virtual bool? DetectItemCountInHeaders(IMenuDocument document) => null;

        public IMenuDocument LoadDefaultMenu()
        {
            if (!File.Exists(DefaultFile))
                throw new FileNotFoundException("Default file is missing.", DefaultFile);

            var document = ParseFile(DefaultFile);
            PrepareForDisplay(document);
            return document;
        }

        // Everything that can be added to the menu.
        public IMenuDocument LoadCatalog() => LoadDefaultMenu();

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
            public override string DisplayName => "Capes";
            public override bool UsesRarity => true;
            public override bool AllowsMultipleCategories => true;
            public override int ThumbnailAspectWidth => 1;
            public override int ThumbnailAspectHeight => 1;
            public override int ItemWidth => 64;
            public override float ThumbnailDecodeScale => 1f;
            public override Size PreviewImageSize => new Size(110, 110);
            public override float PreviewWidthRatio => 1f;
            public override string DefaultFile => PathDefinitions.DefaultCapesFile;
            public override string CustomFile => PathDefinitions.CustomCapesFile;
            public override string SyncStateFile => PathDefinitions.CapesSyncStateFile;
            public override string ExportFileName => "Capes.json";
            public override bool HasLocalData => File.Exists(PathDefinitions.DefaultCapesFile) || File.Exists(PathDefinitions.CustomCapesFile);

            public override IMenuDocument ParseFile(string path) => ImageDocument.LoadFromMarketplaceJson(File.ReadAllText(path));

            public override IMenuDocument ParseImport(string json) => ImageDocument.LoadFromMarketplaceJson(json);

            public override void PrepareForDisplay(IMenuDocument document)
            {
                CapeMenuEditor.ApplyHeaderTitleOverrides(document.Categories);
            }

            public override bool? DetectItemCountInHeaders(IMenuDocument document)
            {
                return CapeMenuEditor.DetectItemCountInHeaders(document.Categories);
            }
        }

        private sealed class SkinPackDataset : MenuDataset
        {
            public override string Context => EditorContexts.SkinPack;
            public override string DisplayName => "Skin packs";
            public override bool UsesRarity => false;
            public override bool AllowsMultipleCategories => false;
            public override int ThumbnailAspectWidth => 16;
            public override int ThumbnailAspectHeight => 9;
            public override int ItemWidth => 114 + ImageTreeView.ThumbnailInset * 2;
            public override float ThumbnailDecodeScale => 114f / 64f; // 64 -> 114, and 128 -> 228 in HD.
            public override Size PreviewImageSize => new Size(196, 110); // Same margin as capes (button 128, image 110).
            public override float PreviewWidthRatio => 228f / 128f;
            public override string DefaultFile => PathDefinitions.DefaultSkinPackMenuFile;
            public override string CustomFile => PathDefinitions.CustomSkinPackMenuFile;
            public override string SyncStateFile => PathDefinitions.SkinPacksSyncStateFile;
            public override string ExportFileName => "SkinPacks.json";
            public override bool HasLocalData => File.Exists(PathDefinitions.DefaultSkinPackMenuFile) || File.Exists(PathDefinitions.CustomSkinPackMenuFile);

            public override IMenuDocument ParseFile(string path)
            {
                var document = SkinPackDocument.LoadFromSelectorJson(File.ReadAllText(path));

                foreach (string warning in document.LoadWarnings)
                    CosmosConsole.WriteLine($"{Path.GetFileName(path)}: {warning}");

                return document;
            }

            public override IMenuDocument ParseImport(string json)
            {
                return SkinPackDocument.LoadFromAnyJson(json);
            }

            public override bool? DetectItemCountInHeaders(IMenuDocument document)
            {
                return (document as SkinPackDocument)?.HeaderHasCount;
            }
        }
    }
}
