using BedrockCosmos.App;
using BedrockCosmos.Data;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Titanium.Web.Proxy;
using Titanium.Web.Proxy.EventArguments;
using Titanium.Web.Proxy.Exceptions;
using Titanium.Web.Proxy.Helpers;
using Titanium.Web.Proxy.Http;
using Titanium.Web.Proxy.Models;
using Titanium.Web.Proxy.StreamExtended.Network;

// =============================================================================
// Bedrock Cosmos - Copyright (c) 2026 - 2027
//
// This file is part of Bedrock Cosmos, licensed under the MIT License.
// You must read and agree to the terms of the MIT License before using,
// copying, modifying, or distributing this code.
//
// MIT License - Full terms: https://opensource.org/licenses/MIT
// =============================================================================

namespace BedrockCosmos.Proxy
{
    public class ProxyController : IDisposable
    {
        private readonly ProxyServer proxyServer;
        private readonly CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        private readonly ConcurrentQueue<Tuple<string, string>> consoleMessageQueue
            = new ConcurrentQueue<Tuple<string, string>>();
        private ExplicitProxyEndPoint explicitEndPoint;
        private string consoleSender = "Proxy";

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public ProxyController()
        {
            Task.Run(() => ListenToConsole());

            proxyServer = new ProxyServer();
            proxyServer.CertificateManager.PfxFilePath = Path.Combine(PathDefinitions.CosmosAppData, @"CosmosRootCert.pfx");
            proxyServer.CertificateManager.CertificateStorage = new CertificateStorage(PathDefinitions.CosmosAppData);
            proxyServer.CertificateManager.CertificateValidDays = 90;

            proxyServer.ExceptionFunc = async exception =>
            {
                if (exception is ProxyHttpException)
                    return; // Supresses "errors" for requests that would have originally 404'd before proxy

                if (exception is ProxyHttpException phex)
                    ProxyConsoleWriteLine(consoleSender, $"{exception.GetType().Name}: {exception.Message} - {phex.InnerException?.Message}");
                else
                    ProxyConsoleWriteLine(consoleSender, exception.Message);
            };

            proxyServer.TcpTimeWaitSeconds = 10;
            proxyServer.ConnectionTimeOutSeconds = 15;
            proxyServer.ReuseSocket = false;
            proxyServer.EnableConnectionPool = false;
            proxyServer.ForwardToUpstreamGateway = true;
            proxyServer.CertificateManager.SaveFakeCertificates = true;
        }

        private CancellationToken CancellationToken => cancellationTokenSource.Token;

        public void Dispose()
        {
            cancellationTokenSource.Dispose();
            proxyServer.Dispose();
        }

        public void StartProxy()
        {
            // Hooks for proxy events
            proxyServer.BeforeRequest += OnRequest;
            proxyServer.BeforeResponse += OnResponse;
            proxyServer.AfterResponse += OnAfterResponse;

            explicitEndPoint = new ExplicitProxyEndPoint(IPAddress.Loopback, SettingsManager.PortNumber);

            explicitEndPoint.BeforeTunnelConnectRequest += OnBeforeTunnelConnectRequest;
            explicitEndPoint.BeforeTunnelConnectResponse += OnBeforeTunnelConnectResponse;

            proxyServer.AddEndPoint(explicitEndPoint);
            proxyServer.Start();

            foreach (var endPoint in proxyServer.ProxyEndPoints)
                ProxyConsoleWriteLine(consoleSender, $"Listening on '{endPoint.GetType().Name}' endpoint at Ip {endPoint.IpAddress}" +
                    $" and port: {endPoint.Port}");

            if (RunTime.IsWindows) proxyServer.SetAsSystemProxy(explicitEndPoint, ProxyProtocolType.AllHttp);
        }

        public void Stop()
        {
            explicitEndPoint.BeforeTunnelConnectRequest -= OnBeforeTunnelConnectRequest;
            explicitEndPoint.BeforeTunnelConnectResponse -= OnBeforeTunnelConnectResponse;

            proxyServer.BeforeRequest -= OnRequest;
            proxyServer.BeforeResponse -= OnResponse;
            proxyServer.AfterResponse -= OnAfterResponse;

            proxyServer.Stop();

            // Remove generated certificates
            //proxyServer.CertificateManager.RemoveTrustedRootCertificates();
        }

        private async Task OnBeforeTunnelConnectRequest(object sender, TunnelConnectSessionEventArgs e)
        {
            var hostname = e.HttpClient.Request.RequestUri.Host;
            //e.GetState().PipelineInfo.AppendLine(nameof(OnBeforeTunnelConnectRequest) + ":" + hostname);

            var clientLocalIp = e.ClientLocalEndPoint.Address;
            if (!clientLocalIp.Equals(IPAddress.Loopback) && !clientLocalIp.Equals(IPAddress.IPv6Loopback))
                e.HttpClient.UpStreamEndPoint = new IPEndPoint(clientLocalIp, 0);

            bool existsInAllowedUrls = IsUrlAllowed(hostname);
            if (!existsInAllowedUrls)
            {
                if (SettingsManager.DetailedLogging)
                    ProxyConsoleWriteLine(consoleSender, "Tunnel to: " + hostname);

                e.DecryptSsl = false; // Exempts Non-Allowed Urls from proxy
            }
        }

        private bool IsRequestHttp(SessionEventArgs e)
        {
            // Used for letting HTTP traffic also pass through if not in the AllowedUrls.json
            if (e.HttpClient.Request.RequestUri.Scheme == "http")
                return true;
            else
                return false;
        }

        private bool IsUrlAllowed(string hostname)
        {
            bool existsInAllowedUrls = JsonData.AllowedUrls.Any(url => url == hostname);
            if (existsInAllowedUrls)
                return true;
            else
                return false;
        }

        private void WebSocket_DataSent(object sender, DataEventArgs e)
        {
            var args = (SessionEventArgs)sender;
            WebSocketDataSentReceived(args, e, true);
        }

        private void WebSocket_DataReceived(object sender, DataEventArgs e)
        {
            var args = (SessionEventArgs)sender;
            WebSocketDataSentReceived(args, e, false);
        }

        private void WebSocketDataSentReceived(SessionEventArgs args, DataEventArgs e, bool sent)
        {
            var decoder = sent
                ? args.WebSocketDecoderSend
                : args.WebSocketDecoderReceive;

            foreach (var frame in decoder.Decode(e.Buffer, e.Offset, e.Count))
            {
                if (frame.OpCode == WebsocketOpCode.Binary)
                {
                    var data = frame.Data.ToArray();
                    var str = string.Join(",", data.Select(x => x.ToString("X2")));
                    ProxyConsoleWriteLine(consoleSender, str);
                }
                else if (frame.OpCode == WebsocketOpCode.Text)
                {
                    ProxyConsoleWriteLine(consoleSender, frame.GetText());
                }
            }
        }

        private Task OnBeforeTunnelConnectResponse(object sender, TunnelConnectSessionEventArgs e)
        {
            //e.GetState().PipelineInfo
            //    .AppendLine(nameof(OnBeforeTunnelConnectResponse) + ":" + e.HttpClient.Request.RequestUri);

            return Task.CompletedTask;
        }

        private async Task OnRequest(object sender, SessionEventArgs e)
        {
            //e.GetState().PipelineInfo.AppendLine(nameof(OnRequest) + ":" + e.HttpClient.Request.RequestUri);

            if (IsRequestHttp(e) && !IsUrlAllowed(e.HttpClient.Request.RequestUri.Host))
                return;

            try
            {
                e.UserData = new CustomUserData
                {
                    RequestBodyString = await e.GetRequestBodyAsString(),
                    RequestLogs = $"Processed Request: {e.HttpClient.Request.RequestUri.AbsoluteUri}\n" +
                        $"└── Active Client Connections: {((ProxyServer)sender).ClientConnectionCount}\n" +
                        $"└── On Request: Saved response body.\n"
                };
            }
            catch (Exception)
            {
                e.UserData = new CustomUserData
                {
                    RequestBodyString = string.Empty,
                    RequestLogs = $"Processed Request: {e.HttpClient.Request.RequestUri.AbsoluteUri}\n" +
                        $"└── Active Client Connections: {((ProxyServer)sender).ClientConnectionCount}\n" +
                        $"└── On Request: Response body was empty.\n"
                };
            }

            //ProxyConsoleWriteLine(consoleSender, "Active Client Connections:" + ((ProxyServer)sender).ClientConnectionCount);
        }

        private async Task MultipartRequestPartSent(object sender, MultipartRequestPartSentEventArgs e)
        {
            //e.GetState().PipelineInfo.AppendLine(nameof(MultipartRequestPartSent));

            var session = (SessionEventArgs)sender;
            ProxyConsoleWriteLine(consoleSender, "Multipart form data headers:");
            foreach (var header in e.Headers) ProxyConsoleWriteLine(consoleSender, header.ToString());
        }

        private async Task OnResponse(object sender, SessionEventArgs e)
        {
            //e.GetState().PipelineInfo.AppendLine(nameof(OnResponse));

            if (IsRequestHttp(e) && !IsUrlAllowed(e.HttpClient.Request.RequestUri.Host))
                return;

            if (e.HttpClient.ConnectRequest?.TunnelType == TunnelType.Websocket)
            {
                e.DataSent += WebSocket_DataSent;
                e.DataReceived += WebSocket_DataReceived;
            }

            //ProxyConsoleWriteLine(consoleSender, "Active Server Connections:" + ((ProxyServer)sender).ServerConnectionCount);

            Endpoint urlData = JsonData.MainPages.FirstOrDefault(o => o.url == e.HttpClient.Request.RequestUri.AbsoluteUri);
            var userData = e.UserData as CustomUserData;
            string requestBody = userData.RequestBodyString;
            string currentUri = e.HttpClient.Request.RequestUri.AbsoluteUri;

            if (urlData != null)
            {
                try
                {
                    e.HttpClient.Response.StatusCode = 200; // Set to OK, otherwise stays at a not found error
                    string localPath = Path.Combine(PathDefinitions.ResponsesDirectory + urlData.response);
                    localPath = Path.GetFullPath(localPath);

                    switch (currentUri)
                    {
                        case ProxyUrlDefinitions.PlayfabGetPublishedItemUrl:
                            await HandleGetPublishedItemRequest(requestBody, e);
                            break;

                        case ProxyUrlDefinitions.PlayfabSearchUrl:
                            await HandlePlayfabSearchRequest(requestBody, e);
                            break;

                        case ProxyUrlDefinitions.SkinsRootUrl:
                        case ProxyUrlDefinitions.StoreRootUrl:
                        //case ProxyUrlDefinitions.PopCultureUrl:
                        //case ProxyUrlDefinitions.TopSellersUrl:
                        //case ProxyUrlDefinitions.PopularUrl:
                        case ProxyUrlDefinitions.PauseMenuUrl:
                        case ProxyUrlDefinitions.CubeCraftUrl:
                        case ProxyUrlDefinitions.EnchantedUrl:
                        case ProxyUrlDefinitions.GalaxiteUrl:
                        case ProxyUrlDefinitions.LifeboatUrl:
                        case ProxyUrlDefinitions.OneBlockUrl:
                        case ProxyUrlDefinitions.MegaSmpUrl:
                        case ProxyUrlDefinitions.MinevilleUrl:
                        case ProxyUrlDefinitions.MobMazeUrl:
                        case ProxyUrlDefinitions.SoulSteelUrl:
                        case ProxyUrlDefinitions.TheHiveUrl:
                            await HandleAppendStoreButtonRequest(localPath, e);
                            break;

                        case ProxyUrlDefinitions.EntitlementsUrl:
                            await HandleEntitlementsRequest(localPath, e);
                            break;

                        case ProxyUrlDefinitions.SessionStartUrl:
                            await HandleSessionStartRequest(localPath, e);
                            break;

                        case ProxyUrlDefinitions.MessagesEventUrl:
                            await HandleMessagesEventRequest(localPath, e);
                            break;

                        case ProxyUrlDefinitions.DressingRoomPersonaProfileUrl:
                            await HandleDressingRoomPersonaProfileRequest(localPath, e);
                            break;

                        case ProxyUrlDefinitions.PersonaCharacterCreatorUrl:
                            await HandlePersonaCharacterCreatorRequest(localPath, e);
                            break;

                        case ProxyUrlDefinitions.PersonaSkinSelectorUrl:
                            await HandlePersonaSkinSelectorRequest(localPath, e);
                            break;
                        case ProxyUrlDefinitions.EmotesMenuUrl:
                            await HandleEmotesMenuRequest(localPath, e);
                            break;


                        default:
                            HandleDefaultRequest(localPath, e);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    //ProxyConsoleWriteLine("Parser", $"Error replacing response: {ex.Message}");
                    userData.RequestLogs = userData.RequestLogs + $"└── On Response: Error replacing response - {ex.Message}\n";
                }
            }
            else
            {
                userData.RequestLogs = userData.RequestLogs + $"└── On Response: No corresponding Json file was found. Processed request normally.\n";
            }
        }

        private async Task OnAfterResponse(object sender, SessionEventArgs e)
        {
            //ProxyConsoleWriteLine(consoleSender, $"Pipelineinfo: {e.GetState().PipelineInfo}");

            if (IsRequestHttp(e) && !IsUrlAllowed(e.HttpClient.Request.RequestUri.Host))
            {
                if (SettingsManager.DetailedLogging)
                    ProxyConsoleWriteLine(consoleSender, "Pass through: " + e.HttpClient.Request.RequestUri.Host);
                return;
            }

            if (e == null)
            {
                ProxyConsoleWriteLine(consoleSender, "Unable to log request. userData was null.");
                return;
            }

            var userData = e.UserData as CustomUserData;
            ProxyConsoleWriteLine(consoleSender, userData.RequestLogs);
        }

        private void ProxyConsoleWriteLine(string sender, string message)
        {
            consoleMessageQueue.Enqueue(new Tuple<string, string>(sender, message));
        }

        private async Task ListenToConsole()
        {
            while (!CancellationToken.IsCancellationRequested)
            {
                while (consoleMessageQueue.TryDequeue(out var item))
                {
                    var sender = item.Item1;
                    var message = item.Item2;

                    CosmosConsole.WriteLine(sender, message);
                }

                // Reduce CPU usage
                await Task.Delay(50);
            }
        }

        private async Task HandleGetPublishedItemRequest(string requestBody, SessionEventArgs e)
        {
            // Search for UUID if a PlayFab Get Item endpoint and use as response
            var userData = e.UserData as CustomUserData;

            PlayfabGetPublishedItemBody getItemBody = JsonSerializer.Deserialize<PlayfabGetPublishedItemBody>(requestBody, _jsonOptions);
            MarketItem mItem = JsonData.MarketItems.FirstOrDefault(o => o.uuid == getItemBody.itemid);
            if (mItem != null)
            {
                userData.RequestLogs = userData.RequestLogs + $"└── Get Item: Found local Json for item {getItemBody.itemid}\n";
                string localPath = Path.Combine(PathDefinitions.ResponsesDirectory + mItem.response);
                localPath = Path.GetFullPath(localPath);
                SetResponseBodyFromFile(localPath, e);
            }
            else
            {
                if (getItemBody.itemid.Length < 1)
                    userData.RequestLogs = userData.RequestLogs + $"└── On Response: No local Json file was found from Playfab Get Item " +
                        $"search of item [NONE]. Processed request normally.\n";
                else
                    userData.RequestLogs = userData.RequestLogs + $"└── On Response: No local Json file was found from Playfab Get Item " +
                        $"search of item {getItemBody.itemid}. Processed request normally.\n";
            }
        }

        private async Task HandlePlayfabSearchRequest(string requestBody, SessionEventArgs e)
        {
            // Search for UUID if a PlayFab Search Item endpoint and use as response
            var userData = e.UserData as CustomUserData;

            PlayfabGetSearchedItemBody getSearchBody = JsonSerializer.Deserialize<PlayfabGetSearchedItemBody>(requestBody, _jsonOptions);
            string searchUuid = JsonParser.ExtractPlayfabSearchId(getSearchBody.filter);
            MarketItem mItem = JsonData.PackSearchIds.FirstOrDefault(o => o.uuid == searchUuid);
            if (mItem != null)
            {
                userData.RequestLogs = userData.RequestLogs + $"└── Search: Found local Json for item {searchUuid}\n";
                string localPath = Path.Combine(PathDefinitions.ResponsesDirectory + mItem.response);
                localPath = Path.GetFullPath(localPath);
                SetResponseBodyFromFile(localPath, e);
            }
            else
            {
                if (searchUuid.Length < 1)
                    userData.RequestLogs = userData.RequestLogs + $"└── On Response: No local Json file was found from Playfab Search " +
                        $"of item [NONE]. Processed request normally.\n";
                else
                    userData.RequestLogs = userData.RequestLogs + $"└── On Response: No local Json file was found from Playfab Search " +
                        $"of item {searchUuid}. Processed request normally.\n";
            }
        }

        private async Task HandleAppendStoreButtonRequest(string localPath, SessionEventArgs e)
        {
            // Append custom marketplace button to response if accessing a specified marketplace page
            string responseBody = await e.GetResponseBodyAsString();
            string appendedJson = JsonParser.AppendJsonToSpecificRows(responseBody, localPath, 0);
            e.SetResponseBodyString(appendedJson);
            //CosmosConsole.WriteLine("Parser", $"Appended response for {e.HttpClient.Request.Url} using {Path.GetFileName(localPath)}");

            var userData = e.UserData as CustomUserData;
            userData.RequestLogs = userData.RequestLogs + $"└── On Response: Appended original response using {Path.GetFileName(localPath)}\n";
        }

        private async Task HandleEntitlementsRequest(string localPath, SessionEventArgs e)
        {
            // Append Bedrock Cosmos entitlements (for custom texture packs and worlds)
            string responseBody = await e.GetResponseBodyAsString();
            string cosmosEnts = await AsyncHttpOperations.GetCosmosEntitlementsAsync(responseBody);
            e.SetResponseBodyString(cosmosEnts);

            var userData = e.UserData as CustomUserData;
            userData.RequestLogs = userData.RequestLogs + $"└── On Response: Retrieved Bedrock Cosmos entitlements from API.\n";
        }

        private async Task HandleSessionStartRequest(string localPath, SessionEventArgs e)
        {
            var userData = e.UserData as CustomUserData;

            if (!SettingsManager.News)
            {
                userData.RequestLogs = userData.RequestLogs + $"└── On Response: News setting is disabled. Performed no actions.\n";
                return;
            }

            string responseBody = await e.GetResponseBodyAsString();

            await Task.Run(() =>
            {
                NewsManager.RetrieveNewsHistory();
                NewsManager.RetrieveCurrentNews();
                if (NewsManager.SendToNewsAnnouncement)
                    NewsManager.QueueLoginAnnouncementIfNew();
            });

            string appendedJson = JsonParser.AppendNews(responseBody);
            e.SetResponseBodyString(appendedJson);
            //CosmosConsole.WriteLine("Parser", $"Appended response for {e.HttpClient.Request.Url} using {Path.GetFileName(localPath)}");

            userData.RequestLogs = userData.RequestLogs + $"└── On Response: Appended inbox data.\n";
        }

        private async Task HandleMessagesEventRequest(string localPath, SessionEventArgs e)
        {
            var userData = e.UserData as CustomUserData;

            if (!SettingsManager.News)
            {
                userData.RequestLogs = userData.RequestLogs + $"└── On Response: News setting is disabled. Performed no actions.\n";
                return;
            }

            NewsManager.InterpretNewsEvent(userData.RequestBodyString);
            userData.RequestLogs = userData.RequestLogs + $"└── On Response: Handled news action in launcher.\n";
        }

        private async Task HandleDressingRoomPersonaProfileRequest(string localPath, SessionEventArgs e)
        {
            // Append Bedrock Cosmos items to main Dressing Room screen
            string responseBody = await e.GetResponseBodyAsString();
            string appendedJson = JsonParser.AppendPersonaProfile(responseBody);
            e.SetResponseBodyString(appendedJson);
            //CosmosConsole.WriteLine("Parser", $"Appended response for {e.HttpClient.Request.Url} using {Path.GetFileName(localPath)}");

            var userData = e.UserData as CustomUserData;
            userData.RequestLogs = userData.RequestLogs + $"└── On Response: Appended original response using DressingRoom_PersonaProfile Jsons.\n";
        }

        private async Task HandlePersonaCharacterCreatorRequest(string localPath, SessionEventArgs e)
        {
            // Append custom dropdown to persona menu
            string responseBody = await e.GetResponseBodyAsString();
            string appendedJson = JsonParser.AppendJsonToPersonaMenu(responseBody, localPath);
            e.SetResponseBodyString(appendedJson);
            //CosmosConsole.WriteLine("Parser", $"Appended response for {e.HttpClient.Request.Url} using {Path.GetFileName(localPath)}");

            var userData = e.UserData as CustomUserData;
            userData.RequestLogs = userData.RequestLogs + $"└── On Response: Appended original response using {Path.GetFileName(localPath)}\n";
        }

        private async Task HandlePersonaSkinSelectorRequest(string localPath, SessionEventArgs e)
        {
            if (File.Exists(PathDefinitions.CustomSkinPackMenuFile))
                localPath = PathDefinitions.CustomSkinPackMenuFile;

            string responseBody = await e.GetResponseBodyAsString();
            string appendedJson = JsonParser.AppendJsonToSkinPackMenu(responseBody, localPath);
            e.SetResponseBodyString(appendedJson);
            //CosmosConsole.WriteLine("Parser", $"Appended response for {e.HttpClient.Request.Url} using {Path.GetFileName(localPath)}");

            var userData = e.UserData as CustomUserData;
            userData.RequestLogs = userData.RequestLogs + $"└── On Response: Appended original response using {Path.GetFileName(localPath)}\n";
        }

        private async Task HandleEmotesMenuRequest(string localPath, SessionEventArgs e)
        {
            string responseBody = await e.GetResponseBodyAsString();
            string emotesPath = localPath;
            string dividerPath = PathDefinitions.ResponsesDirectory + @"MainPages\VerticalLineDivider_append.json";

            string appendedJson = JsonParser.AppendJsonToEmotesMenu(responseBody, emotesPath, dividerPath);
            e.SetResponseBodyString(appendedJson);

            var userData = e.UserData as CustomUserData;
            userData.RequestLogs += $"└── On Response: Appended original response using {Path.GetFileName(localPath)}\n";
        }

        private void HandleDefaultRequest(string localPath, SessionEventArgs e)
        {
            SetResponseBodyFromFile(localPath, e);
        }

        private void SetResponseBodyFromFile(string localPath, SessionEventArgs e)
        {
            if (localPath.EndsWith("Capes.json") && File.Exists(Path.Combine(PathDefinitions.CustomJsonsDirectory, @"Capes.json")))
                localPath = (Path.Combine(PathDefinitions.CustomJsonsDirectory, @"Capes.json"));

            string jsonContent = JsonParser.ReadJsonFileContent(localPath);

            if (localPath.EndsWith("Capes.json") && !JsonParser.ContainsNodes(jsonContent))
            {
                var emptyUserData = e.UserData as CustomUserData;
                emptyUserData.RequestLogs = emptyUserData.RequestLogs + $"└── On Response: {Path.GetFileName(localPath)} has no nodes, so the original response was left as is.\n";
                return;
            }

            e.SetResponseBodyString(jsonContent);
            //CosmosConsole.WriteLine("Parser", $"Replaced response for {e.HttpClient.Request.Url} using {Path.GetFileName(localPath)}");


            var userData = e.UserData as CustomUserData;
            userData.RequestLogs = userData.RequestLogs + $"└── On Response: Replaced original response using {Path.GetFileName(localPath)}\n";
        }

        public class CustomUserData
        {
            public string RequestBodyString { get; set; }
            public string RequestLogs { get; set; }
        }
    }
}