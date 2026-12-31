using System;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

// =============================================================================
// Bedrock Cosmos - Copyright (c) 2026 - 2027
//
// This file is part of Bedrock Cosmos, licensed under the MIT License.
// You must read and agree to the terms of the MIT License before using,
// copying, modifying, or distributing this code.
//
// MIT License - Full terms: https://opensource.org/licenses/MIT
// =============================================================================

namespace BedrockCosmos.App
{
    internal static class AsyncHttpOperations
    {
        private static readonly HttpClient httpClient = new HttpClient();

        internal static async Task DownloadFileAsync(string fileUrl, string downloadPath)
        {
            CosmosConsole.WriteLine($"Downloading file from {fileUrl}");

            using (var response = await httpClient.GetAsync(fileUrl, HttpCompletionOption.ResponseHeadersRead))
            {
                response.EnsureSuccessStatusCode();

                using (var stream = await response.Content.ReadAsStreamAsync())
                using (var fileStream = new FileStream(downloadPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    byte[] buffer = new byte[8192];
                    int bytesRead;

                    while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                        await fileStream.WriteAsync(buffer, 0, bytesRead);
                }
            }

            CosmosConsole.WriteLine($"Successfully downloaded file to {downloadPath}");
        }

        internal static async Task ExtractFileAsync(string zipFilePath, string extractPath, bool deleteAfterExtracting, bool stripRootFolder = false)
        {
            if (!Directory.Exists(extractPath))
                Directory.CreateDirectory(extractPath);

            CosmosConsole.WriteLine($"Extracting {Path.GetFileName(zipFilePath)}");

            await Task.Run(() =>
            {
                string normalizedExtractRoot = Path.GetFullPath(extractPath);
                if (!normalizedExtractRoot.EndsWith(Path.DirectorySeparatorChar.ToString()))
                    normalizedExtractRoot += Path.DirectorySeparatorChar;

                using (ZipArchive archive = ZipFile.OpenRead(zipFilePath))
                {
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        string relativeName = entry.FullName;

                        if (stripRootFolder)
                        {
                            int slash = relativeName.IndexOf('/');
                            if (slash < 0)
                                continue; // Stray root-level file.
                            relativeName = relativeName.Substring(slash + 1);
                            if (relativeName.Length == 0)
                                continue; // Root folder entry itself.
                        }

                        string destinationFilePath = Path.GetFullPath(Path.Combine(normalizedExtractRoot, relativeName));

                        if (!destinationFilePath.StartsWith(normalizedExtractRoot, StringComparison.OrdinalIgnoreCase))
                            throw new IOException($"Zip entry is outside of the target extraction directory: {entry.FullName}");

                        if (relativeName.EndsWith("/"))
                            Directory.CreateDirectory(destinationFilePath);
                        else
                        {
                            Directory.CreateDirectory(Path.GetDirectoryName(destinationFilePath));
                            entry.ExtractToFile(destinationFilePath, overwrite: true);
                        }
                    }
                }

                if (deleteAfterExtracting)
                {
                    File.Delete(zipFilePath);
                    CosmosConsole.WriteLine($"Removed {Path.GetFileName(zipFilePath)} file.");
                }
            });

            CosmosConsole.WriteLine($"Successfully extracted {Path.GetFileName(zipFilePath)} to {extractPath}");
        }

        internal static async Task MoveDirectoryAsync(string source, string destination, int retries = 1)
        {
            for (int attempt = 1; attempt <= retries; attempt++)
            {
                try
                {
                    if (!Directory.Exists(destination))
                        Directory.Move(source, destination);
                    else
                        await MoveFolderContentsAsync(source, destination, true); // Workaround if old directory was not deleted due to accessing elsewhere.
                    return;
                }
                catch (IOException) when (attempt < retries)
                {
                    await Task.Delay(500 * attempt);
                }
                catch (UnauthorizedAccessException) when (attempt < retries)
                {
                    await Task.Delay(500 * attempt);
                }
            }
        }

        internal static async Task MoveFolderContentsAsync(string sourcePath, string destinationPath, bool deleteSourceDir)
        {
            if (Directory.Exists(sourcePath))
            {
                Directory.CreateDirectory(destinationPath);

                foreach (string filePath in Directory.GetFiles(sourcePath))
                {
                    string fileName = Path.GetFileName(filePath);
                    string destFilePath = Path.Combine(destinationPath, fileName);

                    // Overwrite if a file with the same name already exists.
                    if (File.Exists(destFilePath))
                        File.Delete(destFilePath);

                    File.Move(filePath, destFilePath);
                }

                // Recursively move all subdirectories.
                foreach (string subDirPath in Directory.GetDirectories(sourcePath))
                {
                    string subDirName = Path.GetFileName(subDirPath);
                    string destSubDirPath = Path.Combine(destinationPath, subDirName);

                    await MoveFolderContentsAsync(subDirPath, destSubDirPath, true);
                }

                if (deleteSourceDir)
                    Directory.Delete(sourcePath);
            }
        }

        internal static async Task TrackSessionStartAsync()
        {
            try
            {
                HttpResponseMessage response = await httpClient.GetAsync("https://bedrockcosmos.app/api/v1.0/session/start");
            }
            catch
            {

            }
        }

        internal static async Task<(string version, string responsesVersion)> ReadVersionFileAsync()
        {
            string xml = await httpClient.GetStringAsync("https://raw.githubusercontent.com/Bedrock-Cosmos/Website/refs/heads/main/CurrentVersion.xml");

            XDocument doc = XDocument.Parse(xml);

            string version = doc.Root.Element("version").Value;
            string responsesVersion = doc.Root.Element("responses_version").Value;
            return (version, responsesVersion);
        }

        internal static async Task<string> GetCosmosEntitlementsAsync(string requestBody)
        {
            var url = "https://bedrock-cosmos.app/api/v1.0/player/inventory?includeReceipt=true";
            var content = new StringContent(requestBody, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            string responseBody = await response.Content.ReadAsStringAsync();
            return responseBody;
        }

        internal static void Dispose()
        {
            httpClient?.Dispose();
        }
    }
}