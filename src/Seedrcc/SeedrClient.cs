using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace Seedrcc;

/// <summary>
/// Primary client for interacting with the Seedr API.
/// </summary>
public sealed class SeedrClient : SeedrClientBase
{
    private sealed record DevicesResponse
    {
        public List<Device> Devices { get; init; } = [];
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SeedrClient"/> class.
    /// </summary>
    /// <param name="token">Initial authentication token.</param>
    /// <param name="onTokenRefresh">Optional callback invoked after token refresh.</param>
    /// <param name="httpClient">Optional externally managed HTTP client.</param>
    /// <param name="timeout">Optional timeout used when creating an internal HTTP client.</param>
    public SeedrClient(Token token, TokenRefreshHandler? onTokenRefresh = null, HttpClient? httpClient = null, TimeSpan? timeout = null)
        : base(token, onTokenRefresh, httpClient, timeout)
    {
    }

    /// <summary>
    /// Closes the underlying HTTP client.
    /// </summary>
    public void Close() => Dispose();

    private static JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true,
    };

    static SeedrClient()
    {
        _jsonOptions.Converters.Add(new SeedrDateTimeConverter());
        _jsonOptions.Converters.Add(new SeedrDateTimeListConverter());
    }

    /// <summary>
    /// Creates a client by authenticating with username and password.
    /// </summary>
    /// <param name="username">Seedr account username.</param>
    /// <param name="password">Seedr account password.</param>
    /// <param name="onTokenRefresh">Optional callback invoked after token refresh.</param>
    /// <param name="httpClient">Optional externally managed HTTP client.</param>
    /// <param name="timeout">Optional timeout used when creating an internal HTTP client.</param>
    /// <returns>An authenticated <see cref="SeedrClient"/> instance.</returns>
    public static async Task<SeedrClient> FromPasswordAsync(string username, string password, TokenRefreshHandler? onTokenRefresh = null, HttpClient? httpClient = null, TimeSpan? timeout = null)
    {
        var client = httpClient ?? new HttpClient { Timeout = timeout ?? TimeSpan.FromSeconds(30) };
        var payload = new PasswordLoginPayload { Username = username, Password = password };
        var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["username"] = payload.Username,
            ["password"] = payload.Password,
            ["grant_type"] = payload.GrantType,
            ["client_id"] = payload.ClientId,
            ["type"] = payload.Type,
        });

        HttpResponseMessage response;
        try
        {
            response = await client.PostAsync(Constants.TokenUrl, content).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            throw new NetworkException(ex.Message, ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new AuthenticationException("Authentication failed.", response);
        }

        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("access_token", out var at))
        {
            throw new AuthenticationException("Authentication failed: no access token in response.", response);
        }

        var accessToken = at.GetString() ?? string.Empty;
        var refreshToken = root.TryGetProperty("refresh_token", out var rt) ? rt.GetString() : null;

        var token = new Token(accessToken, refreshToken, null);
        return new SeedrClient(token, onTokenRefresh, client, timeout);
    }

    /// <summary>
    /// Requests a device code for out-of-band user authorization.
    /// </summary>
    /// <param name="httpClient">Optional externally managed HTTP client.</param>
    /// <param name="timeout">Optional timeout used when creating an internal HTTP client.</param>
    /// <returns>Device code response from Seedr.</returns>
    public static async Task<DeviceCode> GetDeviceCodeAsync(HttpClient? httpClient = null, TimeSpan? timeout = null)
    {
        var client = httpClient ?? new HttpClient { Timeout = timeout ?? TimeSpan.FromSeconds(30) };
        var query = $"client_id={Uri.EscapeDataString(Constants.DeviceClientId)}";
        var url = $"{Constants.DeviceCodeUrl}?{query}";

        HttpResponseMessage response;
        try
        {
            response = await client.GetAsync(url).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            throw new NetworkException(ex.Message, ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new ApiException("Failed to get device code.", response);
        }

        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        var result = JsonSerializer.Deserialize<DeviceCode>(json, _jsonOptions);
        if (result is null)
        {
            throw new ApiException("Failed to parse device code response.", response);
        }

        return result;
    }

    /// <summary>
    /// Creates a client by exchanging an authorized device code for tokens.
    /// </summary>
    /// <param name="deviceCode">Device code issued by Seedr.</param>
    /// <param name="onTokenRefresh">Optional callback invoked after token refresh.</param>
    /// <param name="httpClient">Optional externally managed HTTP client.</param>
    /// <param name="timeout">Optional timeout used when creating an internal HTTP client.</param>
    /// <param name="intervalSeconds">Polling interval in seconds between authorization attempts.</param>
    /// <param name="timeoutSeconds">Maximum seconds to wait for authorization before timing out.</param>
    /// <returns>An authenticated <see cref="SeedrClient"/> instance.</returns>
    public static async Task<SeedrClient> FromDeviceCodeAsync(string deviceCode, TokenRefreshHandler? onTokenRefresh = null, HttpClient? httpClient = null, TimeSpan? timeout = null, int intervalSeconds = 5, int timeoutSeconds = 600)
    {
        var client = httpClient ?? new HttpClient { Timeout = timeout ?? TimeSpan.FromSeconds(30) };

        var queryBase = $"device_code={Uri.EscapeDataString(deviceCode)}&client_id={Uri.EscapeDataString(Constants.DeviceClientId)}";

        var deadline = DateTime.UtcNow.AddSeconds(timeoutSeconds);
        var currentInterval = Math.Max(1, intervalSeconds);

        while (true)
        {
            HttpResponseMessage response;
            try
            {
                response = await client.GetAsync($"{Constants.DeviceAuthorizeUrl}?{queryBase}").ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw new NetworkException(ex.Message, ex);
            }

            var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            JsonElement root;
            try
            {
                using var doc = JsonDocument.Parse(json);
                root = doc.RootElement.Clone();
            }
            catch (JsonException)
            {
                throw new AuthenticationException("Device authorization failed: invalid JSON response.", response);
            }

            if (response.IsSuccessStatusCode && root.ValueKind == JsonValueKind.Object && root.TryGetProperty("access_token", out var at))
            {
                var accessToken = at.GetString() ?? string.Empty;
                var refreshToken = root.TryGetProperty("refresh_token", out var rt) ? rt.GetString() : null;
                var token = new Token(accessToken, refreshToken, deviceCode);
                return new SeedrClient(token, onTokenRefresh, client, timeout);
            }

            // Handle common device-flow error responses
            if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("error", out var err))
            {
                var errStr = err.GetString() ?? string.Empty;
                if (errStr == "authorization_pending" || errStr == "pending")
                {
                    if (DateTime.UtcNow >= deadline)
                    {
                        throw new AuthenticationException("Device authorization timed out.", response);
                    }
                    await Task.Delay(TimeSpan.FromSeconds(currentInterval)).ConfigureAwait(false);
                    continue;
                }

                if (errStr == "slow_down")
                {
                    // increase interval slightly and retry
                    currentInterval = Math.Min(60, currentInterval + 5);
                    if (DateTime.UtcNow >= deadline)
                    {
                        throw new AuthenticationException("Device authorization timed out.", response);
                    }
                    await Task.Delay(TimeSpan.FromSeconds(currentInterval)).ConfigureAwait(false);
                    continue;
                }

                // access_denied or expired_token -> fail
                if (errStr == "access_denied" || errStr == "expired_token")
                {
                    throw new AuthenticationException("Device authorization failed.", response);
                }
            }

            // Fallback: if not authorized yet, wait and retry until timeout
            if (DateTime.UtcNow >= deadline)
            {
                throw new AuthenticationException("Device authorization timed out.", response);
            }

            await Task.Delay(TimeSpan.FromSeconds(currentInterval)).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Creates a client from an existing token.
    /// </summary>
    /// <param name="token">Existing token value.</param>
    /// <param name="onTokenRefresh">Optional callback invoked after token refresh.</param>
    /// <param name="httpClient">Optional externally managed HTTP client.</param>
    /// <param name="timeout">Optional timeout used when creating an internal HTTP client.</param>
    /// <returns>A <see cref="SeedrClient"/> instance using the provided token.</returns>
    public static SeedrClient FromToken(Token token, TokenRefreshHandler? onTokenRefresh = null, HttpClient? httpClient = null, TimeSpan? timeout = null)
    {
        var client = httpClient ?? new HttpClient { Timeout = timeout ?? TimeSpan.FromSeconds(30) };
        return new SeedrClient(token, onTokenRefresh, client, timeout);
    }

    /// <summary>
    /// Manually refreshes the current access token.
    /// </summary>
    /// <returns>The refresh token response.</returns>
    public Task<RefreshTokenResult> RefreshTokenAsync() => RefreshTokenCoreAsync();

    /// <summary>
    /// Refreshes the current access token using a refresh token or device code.
    /// </summary>
    /// <returns>A task that completes when refresh succeeds.</returns>
    public async Task RefreshAccessTokenAsync()
    {
        await RefreshTokenCoreAsync().ConfigureAwait(false);
    }

    private async Task<RefreshTokenResult> RefreshTokenCoreAsync()
    {
        if (Token.RefreshToken is null && Token.DeviceCode is null)
        {
            throw new AuthenticationException("No refresh token or device code available to refresh the session.");
        }

        HttpResponseMessage response;
        if (Token.RefreshToken is not null)
        {
            var payload = new RefreshTokenPayload { RefreshToken = Token.RefreshToken };
            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["refresh_token"] = payload.RefreshToken,
                ["grant_type"] = payload.GrantType,
                ["client_id"] = payload.ClientId,
            });

            try
            {
                response = await HttpClient.PostAsync(Constants.TokenUrl, content).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw new NetworkException(ex.Message, ex);
            }
        }
        else
        {
            var query = string.Join("&", new[]
            {
                $"device_code={Uri.EscapeDataString(Token.DeviceCode!)}",
                $"client_id={Uri.EscapeDataString(Constants.DeviceClientId)}",
            });

            try
            {
                response = await HttpClient.GetAsync($"{Constants.DeviceAuthorizeUrl}?{query}").ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw new NetworkException(ex.Message, ex);
            }
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new AuthenticationException("Failed to refresh token.", response);
        }

        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        var result = JsonSerializer.Deserialize<RefreshTokenResult>(json, _jsonOptions);
        if (result is null || string.IsNullOrWhiteSpace(result.AccessToken))
        {
            throw new AuthenticationException("Token refresh failed. The response did not contain a new access token.", response);
        }

        var updated = new Token(result.AccessToken, Token.RefreshToken, Token.DeviceCode);
        UpdateToken(updated);
        return result;
    }

    private async Task<JsonElement> MakeApiRequestAsync(HttpMethod method, string func, IDictionary<string, string>? form = null, Func<HttpContent?>? contentFactory = null)
    {
        var url = Constants.ResourceUrl + $"?func={Uri.EscapeDataString(func)}&access_token={Uri.EscapeDataString(Token.AccessToken)}";
        var request = new HttpRequestMessage(method, url);

        if (contentFactory is not null)
        {
            request.Content = contentFactory();
        }
        else if (form is not null)
        {
            request.Content = new FormUrlEncodedContent(form);
        }

        HttpResponseMessage response;
        try
        {
            response = await HttpClient.SendAsync(request).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            throw new NetworkException(ex.Message, ex);
        }

        var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        // Conditional logging for troubleshooting: log full exchange for add_torrent
        if (string.Equals(func, "add_torrent", StringComparison.OrdinalIgnoreCase) || !response.IsSuccessStatusCode)
        {
            _ = LogHttpExchangeAsync(func, request, response, body);
        }
        JsonDocument doc;
        try
        {
            doc = JsonDocument.Parse(body);
        }
        catch (JsonException)
        {
            throw new ApiException("Invalid JSON response from API.", response);
        }

        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("error", out var errorProp) && errorProp.GetString() == "expired_token")
        {
            await RefreshTokenCoreAsync().ConfigureAwait(false);
            url = Constants.ResourceUrl + $"?func={Uri.EscapeDataString(func)}&access_token={Uri.EscapeDataString(Token.AccessToken)}";
            request = new HttpRequestMessage(method, url);

            if (contentFactory is not null)
            {
                request.Content = contentFactory();
            }
            else if (form is not null)
            {
                request.Content = new FormUrlEncodedContent(form);
            }

            response = await HttpClient.SendAsync(request).ConfigureAwait(false);
            body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            if (string.Equals(func, "add_torrent", StringComparison.OrdinalIgnoreCase) || !response.IsSuccessStatusCode)
            {
                _ = LogHttpExchangeAsync(func, request, response, body);
            }
            try
            {
                doc = JsonDocument.Parse(body);
            }
            catch (JsonException)
            {
                throw new ApiException("Invalid JSON response from API.", response);
            }

            root = doc.RootElement;
        }

        if (!response.IsSuccessStatusCode)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new AuthenticationException("Authentication failed.", response);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.RequestEntityTooLarge)
            {
                try
                {
                    using var doc413 = JsonDocument.Parse(body);
                    if (doc413.RootElement.TryGetProperty("reason_phrase", out var reasonProp))
                    {
                        var reason = reasonProp.GetString();
                        if (reason is not null && reason.StartsWith("not_enough_space", StringComparison.OrdinalIgnoreCase))
                        {
                            throw new NotEnoughStorageException(response);
                        }
                        if (reason is not null && reason.StartsWith("queue_full", StringComparison.OrdinalIgnoreCase))
                        {
                            throw new QueueFullException(response);
                        }
                    }
                }
                catch (JsonException)
                {
                    // body is not JSON; fall through to generic ApiException
                }
            }

            throw new ApiException("API request failed.", response);
        }

        if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("result", out var res) && res.ValueKind != JsonValueKind.True)
        {
            throw new ApiException("API operation failed.", response);
        }

        return root;
    }

    private static async Task LogHttpExchangeAsync(string func, HttpRequestMessage request, HttpResponseMessage response, string responseBody)
    {
        try
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("---- API EXCHANGE ----");
            sb.AppendLine($"Func: {func}");
            sb.AppendLine($"Time: {DateTime.UtcNow:O}");
            sb.AppendLine($"Request: {request.Method} {RemoveQueryParameter(request.RequestUri?.ToString() ?? string.Empty, "access_token")}");
            foreach (var h in request.Headers)
            {
                sb.AppendLine($"ReqHdr: {h.Key}: {string.Join(',', h.Value)}");
            }
            if (request.Content is not null)
            {
                try
                {
                    var reqBody = await request.Content.ReadAsStringAsync().ConfigureAwait(false);
                    sb.AppendLine("RequestBody:\n" + reqBody);
                }
                catch
                {
                    sb.AppendLine("RequestBody: <binary or unreadable>");
                }
            }

            sb.AppendLine($"ResponseStatus: {(int)response.StatusCode} {response.ReasonPhrase}");
            foreach (var h in response.Headers)
            {
                sb.AppendLine($"RespHdr: {h.Key}: {string.Join(',', h.Value)}");
            }
            sb.AppendLine("ResponseBody:\n" + responseBody);
            sb.AppendLine("---- END EXCHANGE ----\n");

                var path = Path.Combine(Directory.GetCurrentDirectory(), "integration_http.log");
                await System.IO.File.AppendAllTextAsync(path, sb.ToString()).ConfigureAwait(false);
        }
        catch
        {
            // best-effort logging; swallow any logging exceptions
        }
    }

    private async Task<T> ExecuteApiRequestAsync<T>(HttpMethod method, string func, IDictionary<string, string>? form = null, Func<HttpContent?>? contentFactory = null)
    {
        var root = await MakeApiRequestAsync(method, func, form, contentFactory).ConfigureAwait(false);
        try
        {
            return DeserializeResponse<T>(root, $"Failed to parse {func} response.");
        }
        catch (Exception ex)
        {
            try
            {
                var raw = root.GetRawText();
                var path = Path.Combine(Directory.GetCurrentDirectory(), "integration_http.log");
                var entry = $"---- DESERIALIZE ERROR ----\nFunc: {func}\nTime: {DateTime.UtcNow:O}\nRawResponse:\n{raw}\nError: {ex}\n---- END ----\n";
                await System.IO.File.AppendAllTextAsync(path, entry).ConfigureAwait(false);
            }
            catch
            {
                // ignore logging failures
            }

            throw;
        }
    }

    private async Task<APIResult> DeleteApiItemAsync(string itemType, string itemId)
    {
        var payload = new DeleteItemPayload { ItemType = itemType, ItemId = itemId };
        var form = new Dictionary<string, string>
        {
            ["delete_arr"] = payload.DeleteArr,
        };

        return await ExecuteApiRequestAsync<APIResult>(HttpMethod.Post, "delete", form).ConfigureAwait(false);
    }

    private static T DeserializeResponse<T>(JsonElement root, string errorMessage)
    {
        var result = JsonSerializer.Deserialize<T>(root.GetRawText(), _jsonOptions);
        if (result is null)
        {
            throw new ApiException(errorMessage);
        }

        return result;
    }

    private static string RemoveQueryParameter(string url, string parameterName)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return url;
        }

        var query = uri.Query;
        if (string.IsNullOrWhiteSpace(query))
        {
            return url;
        }

        var parts = query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries);
        var filtered = new List<string>();
        foreach (var part in parts)
        {
            var equalsIndex = part.IndexOf('=');
            var key = equalsIndex >= 0 ? part[..equalsIndex] : part;
            if (!string.Equals(Uri.UnescapeDataString(key), parameterName, StringComparison.OrdinalIgnoreCase))
            {
                filtered.Add(part);
            }
        }

        var builder = new UriBuilder(uri)
        {
            Query = string.Join("&", filtered),
        };

        return builder.Uri.ToString();
    }

    private static async Task<(byte[] Bytes, string FileName)> ReadTorrentFileAsync(string torrentFile)
    {
        if (Uri.TryCreate(torrentFile, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            using var http = new HttpClient();
            var bytes = await http.GetByteArrayAsync(uri).ConfigureAwait(false);
            var nameFromUri = Path.GetFileName(uri.LocalPath);
            return (bytes, string.IsNullOrWhiteSpace(nameFromUri) ? "upload.torrent" : nameFromUri);
        }

        var fileBytes = await System.IO.File.ReadAllBytesAsync(torrentFile).ConfigureAwait(false);
        var fileName = Path.GetFileName(torrentFile);
        return (fileBytes, string.IsNullOrWhiteSpace(fileName) ? "upload.torrent" : fileName);
    }

    private static MultipartFormDataContent CreateTorrentUploadContent(AddTorrentPayload payload, byte[] torrentBytes)
    {
        var content = new MultipartFormDataContent
        {
            { new StringContent(payload.FolderId), "folder_id" },
        };

        if (!string.IsNullOrWhiteSpace(payload.TorrentMagnet))
        {
            content.Add(new StringContent(payload.TorrentMagnet), "torrent_magnet");
        }

        if (!string.IsNullOrWhiteSpace(payload.WishlistId))
        {
            content.Add(new StringContent(payload.WishlistId), "wishlist_id");
        }

        var fileContent = new ByteArrayContent(torrentBytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/x-bittorrent");
        content.Add(fileContent, "torrent_file");
        return content;
    }

    /// <summary>
    /// Lists folder, file, and torrent contents for a folder.
    /// </summary>
    /// <param name="folderId">Folder identifier. Defaults to root folder <c>0</c>.</param>
    /// <returns>Structured listing result.</returns>
    public async Task<ListContentsResult> ListContentsAsync(string folderId = "0")
    {
        var payload = new ListContentsPayload { ContentId = folderId };
        var form = new Dictionary<string, string>
        {
            ["content_type"] = payload.ContentType,
            ["content_id"] = payload.ContentId,
        };

        return await ExecuteApiRequestAsync<ListContentsResult>(HttpMethod.Post, "list_contents", form).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the user settings.
    /// </summary>
    public async Task<UserSettings> GetSettingsAsync()
    {
        return await ExecuteApiRequestAsync<UserSettings>(HttpMethod.Get, "get_settings").ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the memory and bandwidth usage.
    /// </summary>
    public async Task<MemoryBandwidth> GetMemoryBandwidthAsync()
    {
        return await ExecuteApiRequestAsync<MemoryBandwidth>(HttpMethod.Get, "get_memory_bandwidth").ConfigureAwait(false);
    }

    /// <summary>
    /// Adds a torrent to the seedr account for downloading.
    /// </summary>
    public async Task<AddTorrentResult> AddTorrentAsync(string? magnetLink = null, string? torrentFile = null, string? wishlistId = null, string folderId = "0", byte[]? torrentBytes = null)
    {
        if (string.IsNullOrWhiteSpace(magnetLink) && string.IsNullOrWhiteSpace(torrentFile) && string.IsNullOrWhiteSpace(wishlistId) && torrentBytes is null)
        {
            throw new ArgumentException("At least one of magnetLink, torrentFile, wishlistId, or torrentBytes must be provided.", nameof(magnetLink));
        }

        var payload = new AddTorrentPayload
        {
            TorrentMagnet = magnetLink,
            WishlistId = wishlistId,
            FolderId = folderId,
        };

        byte[]? tBytes = null;
        if (!string.IsNullOrWhiteSpace(torrentFile))
        {
            tBytes = (await ReadTorrentFileAsync(torrentFile).ConfigureAwait(false)).Bytes;
        }
        else if (torrentBytes is not null)
        {
            tBytes = torrentBytes;
        }


        if (tBytes is not null)
        {
            return await ExecuteApiRequestAsync<AddTorrentResult>(
                HttpMethod.Post,
                "add_torrent",
                contentFactory: () => CreateTorrentUploadContent(payload, tBytes)).ConfigureAwait(false);
        }
        var form = new Dictionary<string, string>
        {
            ["folder_id"] = payload.FolderId,
            ["wishlist_id"] = payload.WishlistId ?? string.Empty,
        };

        if (!string.IsNullOrWhiteSpace(payload.TorrentMagnet))
        {
            form["torrent_magnet"] = payload.TorrentMagnet;
        }

        return await ExecuteApiRequestAsync<AddTorrentResult>(HttpMethod.Post, "add_torrent", form).ConfigureAwait(false);
    }

    /// <summary>
    /// Scans a page for torrents and magnet links.
    /// </summary>
    public async Task<ScanPageResult> ScanPageAsync(string url)
    {
        var payload = new ScanPagePayload { Url = url };
        var form = new Dictionary<string, string>
        {
            ["url"] = payload.Url,
        };

        return await ExecuteApiRequestAsync<ScanPageResult>(HttpMethod.Post, "scan_page", form).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a link for a file.
    /// </summary>
    public async Task<FetchFileResult> FetchFileAsync(string fileId)
    {
        var payload = new FetchFilePayload { FolderFileId = fileId };
        var form = new Dictionary<string, string>
        {
            ["folder_file_id"] = payload.FolderFileId,
        };

        return await ExecuteApiRequestAsync<FetchFileResult>(HttpMethod.Post, "fetch_file", form).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates an archive link of a folder.
    /// </summary>
    public async Task<CreateArchiveResult> CreateArchiveAsync(string folderId)
    {
        var payload = new CreateArchivePayload { FolderId = folderId };
        var form = new Dictionary<string, string>
        {
            ["archive_arr"] = payload.ArchiveArr,
        };

        return await ExecuteApiRequestAsync<CreateArchiveResult>(HttpMethod.Post, "create_empty_archive", form).ConfigureAwait(false);
    }

    /// <summary>
    /// Searches for files.
    /// </summary>
    public async Task<Folder> SearchFilesAsync(string query)
    {
        var payload = new SearchFilesPayload { SearchQuery = query };
        var form = new Dictionary<string, string>
        {
            ["search_query"] = payload.SearchQuery,
        };

        return await ExecuteApiRequestAsync<Folder>(HttpMethod.Post, "search_files", form).ConfigureAwait(false);
    }

    /// <summary>
    /// Adds a folder.
    /// </summary>
    public async Task<APIResult> AddFolderAsync(string name)
    {
        var payload = new AddFolderPayload { Name = name };
        var form = new Dictionary<string, string>
        {
            ["name"] = payload.Name,
        };

        return await ExecuteApiRequestAsync<APIResult>(HttpMethod.Post, "add_folder", form).ConfigureAwait(false);
    }

    /// <summary>
    /// Renames a file.
    /// </summary>
    public async Task<APIResult> RenameFileAsync(string fileId, string renameTo)
    {
        var payload = new RenameFilePayload { FileId = fileId, RenameTo = renameTo };
        var form = new Dictionary<string, string>
        {
            ["file_id"] = payload.FileId,
            ["rename_to"] = payload.RenameTo,
        };

        return await ExecuteApiRequestAsync<APIResult>(HttpMethod.Post, "rename", form).ConfigureAwait(false);
    }

    /// <summary>
    /// Renames a folder.
    /// </summary>
    public async Task<APIResult> RenameFolderAsync(string folderId, string renameTo)
    {
        var payload = new RenameFolderPayload { FolderId = folderId, RenameTo = renameTo };
        var form = new Dictionary<string, string>
        {
            ["folder_id"] = payload.FolderId,
            ["rename_to"] = payload.RenameTo,
        };

        return await ExecuteApiRequestAsync<APIResult>(HttpMethod.Post, "rename", form).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a file.
    /// </summary>
    public async Task<APIResult> DeleteFileAsync(string fileId)
    {
        return await DeleteApiItemAsync("file", fileId).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a folder.
    /// </summary>
    public async Task<APIResult> DeleteFolderAsync(string folderId)
    {
        return await DeleteApiItemAsync("folder", folderId).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes an active downloading torrent.
    /// </summary>
    public async Task<APIResult> DeleteTorrentAsync(string torrentId)
    {
        return await DeleteApiItemAsync("torrent", torrentId).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes an item from the wishlist.
    /// </summary>
    public async Task<APIResult> DeleteWishlistAsync(string wishlistId)
    {
        var payload = new RemoveWishlistPayload { Id = wishlistId };
        var form = new Dictionary<string, string>
        {
            ["id"] = payload.Id,
        };

        return await ExecuteApiRequestAsync<APIResult>(HttpMethod.Post, "remove_wishlist", form).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the devices connected to the seedr account.
    /// </summary>
    public async Task<List<Device>> GetDevicesAsync()
    {
        var root = await MakeApiRequestAsync(HttpMethod.Get, "get_devices").ConfigureAwait(false);
        var response = DeserializeResponse<DevicesResponse>(root, "Failed to parse get_devices response.");
        return response.Devices;
    }

    /// <summary>
    /// Fetches and parses the progress data for an active torrent download.
    /// </summary>
    public async Task<TorrentProgress> GetTorrentProgressAsync(string progressUrl)
    {
        var cleanedUrl = RemoveQueryParameter(progressUrl, "callback");
        HttpResponseMessage response;
        try
        {
            response = await HttpClient.GetAsync(cleanedUrl).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            throw new NetworkException(ex.Message, ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new ApiException("Failed to fetch torrent progress.", response);
        }

        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        TorrentProgress? result;
        try
        {
            result = JsonSerializer.Deserialize<TorrentProgress>(json, _jsonOptions);
        }
        catch (JsonException)
        {
            throw new ApiException("Invalid JSON response from progress URL.", response);
        }

        if (result is null)
        {
            throw new ApiException("Failed to parse torrent progress response.", response);
        }

        return result;
    }

    /// <summary>
    /// Changes the name of the account.
    /// </summary>
    public async Task<APIResult> ChangeNameAsync(string name, string password)
    {
        var payload = new ChangeNamePayload { Fullname = name, Password = password };
        var form = new Dictionary<string, string>
        {
            ["fullname"] = payload.Fullname,
            ["password"] = payload.Password,
            ["setting"] = payload.Setting,
        };

        return await ExecuteApiRequestAsync<APIResult>(HttpMethod.Post, "user_account_modify", form).ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the password of the account.
    /// </summary>
    public async Task<APIResult> ChangePasswordAsync(string oldPassword, string newPassword)
    {
        var payload = new ChangePasswordPayload
        {
            Password = oldPassword,
            NewPassword = newPassword,
            NewPasswordRepeat = newPassword,
        };

        var form = new Dictionary<string, string>
        {
            ["password"] = payload.Password,
            ["new_password"] = payload.NewPassword,
            ["new_password_repeat"] = payload.NewPasswordRepeat,
            ["setting"] = payload.Setting,
        };

        return await ExecuteApiRequestAsync<APIResult>(HttpMethod.Post, "user_account_modify", form).ConfigureAwait(false);
    }
}