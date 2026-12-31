using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

// =============================================================================
// Bedrock Cosmos - Copyright (c) 2026 - 2027
//
// This file is part of Bedrock Cosmos, licensed under the MIT License.
// You must read and agree to the terms of the MIT License before using,
// copying, modifying, or distributing this code.
//
// MIT License - Full terms: https://opensource.org/licenses/MIT
// =============================================================================

namespace BedrockCosmos.App.UI
{
    // Cache loads thumbnails to RAM, with a max of MaxMemoryEntries loaded at one time.
    internal static class ImageCache
    {
        private const int MaxMemoryEntries = 300; // Max thumbnails in RAM at once.

        private static int DecodeSize = 64; // Cache size, e.g. 64x64 pixels.
        private static int PreviewSize = 128;

        private static readonly Dictionary<string, Image> Memory = new Dictionary<string, Image>();
        private static readonly LinkedList<string> RecencyOrder = new LinkedList<string>();
        private static readonly Dictionary<string, LinkedListNode<string>> RecencyNodes = new Dictionary<string, LinkedListNode<string>>();
        private static readonly HashSet<string> InFlight = new HashSet<string>();
        private static readonly Dictionary<string, DateTime> FailedUntil = new Dictionary<string, DateTime>();
        private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(20);
        private static readonly object Lock = new object();

        // Raised on a background thread once a thumbnail finishes loading.
        public static event Action<string> ImageLoaded;

        public static void SetHighQuality(bool enabled)
        {
            lock (Lock)
            {
                int decodeSize = enabled ? 128 : 64;
                if (decodeSize == DecodeSize)
                    return; // Switching between editors with same quality won't remove thumbnails.

                DecodeSize = decodeSize;
                PreviewSize = enabled ? 256 : 128;
                ClearMemoryCache();
            }
        }

        // Returns the cached image for a node id, or null if not in memory yet.
        public static Image TryGet(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            lock (Lock)
            {
                if (Memory.TryGetValue(id, out var image))
                {
                    Touch(id);
                    return image;
                }
            }

            return null;
        }

        // Draws a cached thumbnail while holding the cache lock.
        public static bool TryDraw(Graphics g, string id, Rectangle destination)
        {
            if (string.IsNullOrEmpty(id))
                return false;

            lock (Lock)
            {
                if (!Memory.TryGetValue(id, out var image))
                    return false;

                Touch(id);
                g.DrawImage(image, destination);
                return true;
            }
        }

        // Starts background load for node id/url if it isn't already cached in memory.
        public static void RequestLoad(string id, string url, float decodeScale = 1f)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(url))
                return;

            lock (Lock)
            {
                if (Memory.ContainsKey(id) || InFlight.Contains(id))
                    return;

                if (FailedUntil.TryGetValue(id, out var until) && DateTime.UtcNow < until)
                    return;

                InFlight.Add(id);
            }

            int decodeSize = Math.Max(1, (int)Math.Round(DecodeSize * decodeScale));
            ThreadPool.QueueUserWorkItem(_ => LoadWorker(id, url, decodeSize));
        }

        public static void RequestPreview(string id, string url, Action<string, Bitmap> onLoaded, float decodeScale = 1f)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(url) || onLoaded == null)
                return;

            ThreadPool.QueueUserWorkItem(_ =>
            {
                Bitmap preview;

                try { preview = DownloadAndDownscale(url, Math.Max(1, (int)Math.Round(PreviewSize * decodeScale))); }
                catch { return; } // Keep showing placeholder.

                try { onLoaded(id, preview); }
                catch { preview.Dispose(); }
            });
        }

        private static void LoadWorker(string id, string url, int decodeSize)
        {
            try
            {
                Bitmap thumbnail = DownloadAndDownscale(url, decodeSize);

                lock (Lock)
                {
                    StoreInMemory(id, thumbnail);
                    InFlight.Remove(id);
                    FailedUntil.Remove(id);
                }
            }
            catch
            {
                // URL or connection is bad: back off before this id can be re-requested.
                lock (Lock)
                {
                    InFlight.Remove(id);
                    FailedUntil[id] = DateTime.UtcNow + RetryDelay;
                }

                // Ask for a repaint once the back-off from failure is over.
                Task.Delay(RetryDelay + TimeSpan.FromSeconds(1)).ContinueWith(_ => RaiseImageLoaded(id));
                return;
            }

            RaiseImageLoaded(id);
        }

        private static Bitmap DownloadAndDownscale(string url, int size)
        {
            using (var client = new TimeoutWebClient())
            {
                byte[] bytes = client.DownloadData(url);

                using (var memoryStream = new MemoryStream(bytes))
                using (var fullSize = Image.FromStream(memoryStream))
                {
                    return DownscaleTo(fullSize, size);
                }
            }
        }

        private sealed class TimeoutWebClient : WebClient
        {
            protected override WebRequest GetWebRequest(Uri address)
            {
                WebRequest request = base.GetWebRequest(address);
                if (request != null)
                {
                    request.Timeout = 30000;
                    if (request is HttpWebRequest http)
                        http.ReadWriteTimeout = 30000;
                }

                return request;
            }
        }

        // Notifies every subscriber individually, isolating each one in its own try/catch.
        private static void RaiseImageLoaded(string id)
        {
            var handler = ImageLoaded;
            if (handler == null)
                return;

            foreach (var singleHandler in handler.GetInvocationList())
            {
                try
                {
                    ((Action<string>)singleHandler)(id);
                }
                catch
                {
                    // Only a redraw signal.
                }
            }
        }

        private static Bitmap DownscaleTo(Image source, int maxSize)
        {
            if (source.Width <= maxSize && source.Height <= maxSize)
                return new Bitmap(source);

            double scale = Math.Min((double)maxSize / source.Width, (double)maxSize / source.Height);
            int targetWidth = Math.Max(1, (int)(source.Width * scale));
            int targetHeight = Math.Max(1, (int)(source.Height * scale));

            var result = new Bitmap(targetWidth, targetHeight);
            using (var g = Graphics.FromImage(result))
            {
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.DrawImage(source, 0, 0, targetWidth, targetHeight);
            }

            return result;
        }

        // Must be called while holding ImageCache.Lock.
        private static void StoreInMemory(string id, Image image)
        {
            if (Memory.TryGetValue(id, out var existing))
            {
                existing.Dispose();
                Memory[id] = image;
                Touch(id);
                return;
            }

            Memory[id] = image;
            RecencyNodes[id] = RecencyOrder.AddLast(id);

            while (Memory.Count > MaxMemoryEntries)
            {
                var oldestNode = RecencyOrder.First;
                if (oldestNode == null) break;

                RecencyOrder.RemoveFirst();
                RecencyNodes.Remove(oldestNode.Value);

                if (Memory.TryGetValue(oldestNode.Value, out var oldImage))
                {
                    oldImage.Dispose();
                    Memory.Remove(oldestNode.Value);
                }
            }
        }

        // Returns an independent copy of a cached thumbnail.
        public static Image TryGetCopy(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            lock (Lock)
            {
                if (!Memory.TryGetValue(id, out var image))
                    return null;

                Touch(id);
                return new Bitmap(image);
            }
        }

        // Must be called while holding ImageCache.Lock.
        private static void Touch(string id)
        {
            if (!RecencyNodes.TryGetValue(id, out var node))
                return;

            RecencyOrder.Remove(node);
            RecencyNodes[id] = RecencyOrder.AddLast(id);
        }

        // Drops one cached thumbnail so it is downloaded again.
        public static void Evict(string id)
        {
            if (string.IsNullOrEmpty(id))
                return;

            lock (Lock)
            {
                if (Memory.TryGetValue(id, out var image))
                {
                    image.Dispose();
                    Memory.Remove(id);
                }

                if (RecencyNodes.TryGetValue(id, out var node))
                {
                    RecencyOrder.Remove(node);
                    RecencyNodes.Remove(id);
                }

                FailedUntil.Remove(id);
            }
        }

        public static void ClearMemoryCache()
        {
            lock (Lock)
            {
                foreach (var image in Memory.Values)
                    image.Dispose();

                Memory.Clear();
                RecencyOrder.Clear();
                RecencyNodes.Clear();
            }
        }
    }
}