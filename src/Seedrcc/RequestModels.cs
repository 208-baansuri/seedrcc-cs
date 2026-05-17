using System.Text.Json.Serialization;

namespace Seedrcc;

/// <summary>
/// Request payload for password-based login.
/// </summary>
public sealed record PasswordLoginPayload
{
    /// <summary>
    /// Gets the Seedr username.
    /// </summary>
    [JsonPropertyName("username")]
    public string Username { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Seedr account password.
    /// </summary>
    [JsonPropertyName("password")]
    public string Password { get; init; } = string.Empty;

    /// <summary>
    /// Gets the OAuth grant type.
    /// </summary>
    [JsonPropertyName("grant_type")]
    public string GrantType { get; init; } = "password";

    /// <summary>
    /// Gets the OAuth client identifier.
    /// </summary>
    [JsonPropertyName("client_id")]
    public string ClientId { get; init; } = "seedr_chrome";

    /// <summary>
    /// Gets the login request type.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "login";
}

/// <summary>
/// Request payload for refreshing an OAuth access token.
/// </summary>
public sealed record RefreshTokenPayload
{
    /// <summary>
    /// Gets the refresh token.
    /// </summary>
    [JsonPropertyName("refresh_token")]
    public string RefreshToken { get; init; } = string.Empty;

    /// <summary>
    /// Gets the OAuth grant type.
    /// </summary>
    [JsonPropertyName("grant_type")]
    public string GrantType { get; init; } = "refresh_token";

    /// <summary>
    /// Gets the OAuth client identifier.
    /// </summary>
    [JsonPropertyName("client_id")]
    public string ClientId { get; init; } = "seedr_chrome";
}

/// <summary>
/// Query parameters used to request a device code.
/// </summary>
public sealed record GetDeviceCodeParams
{
    /// <summary>
    /// Gets the OAuth client identifier.
    /// </summary>
    [JsonPropertyName("client_id")]
    public string ClientId { get; init; } = "seedr_xbmc";
}

/// <summary>
/// Query parameters used to exchange a device code for tokens.
/// </summary>
public sealed record DeviceCodeAuthParams
{
    /// <summary>
    /// Gets the device code value.
    /// </summary>
    [JsonPropertyName("device_code")]
    public string DeviceCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the OAuth client identifier.
    /// </summary>
    [JsonPropertyName("client_id")]
    public string ClientId { get; init; } = "seedr_xbmc";
}

/// <summary>
/// Request payload for listing folder contents.
/// </summary>
public sealed record ListContentsPayload
{
    /// <summary>
    /// Gets the requested content type.
    /// </summary>
    [JsonPropertyName("content_type")]
    public string ContentType { get; init; } = "folder";

    /// <summary>
    /// Gets the requested folder identifier.
    /// </summary>
    [JsonPropertyName("content_id")]
    public string ContentId { get; init; } = "0";
}

/// <summary>
/// Request payload for adding a torrent.
/// </summary>
public sealed record AddTorrentPayload
{
    /// <summary>
    /// Gets the torrent magnet link.
    /// </summary>
    [JsonPropertyName("torrent_magnet")]
    public string? TorrentMagnet { get; init; }

    /// <summary>
    /// Gets the wishlist identifier.
    /// </summary>
    [JsonPropertyName("wishlist_id")]
    public string? WishlistId { get; init; }

    /// <summary>
    /// Gets the destination folder identifier.
    /// </summary>
    [JsonPropertyName("folder_id")]
    public string FolderId { get; init; } = "-1";
}

/// <summary>
/// Request payload for scanning a page for torrents.
/// </summary>
public sealed record ScanPagePayload
{
    /// <summary>
    /// Gets the page URL.
    /// </summary>
    [JsonPropertyName("url")]
    public string Url { get; init; } = string.Empty;
}

/// <summary>
/// Request payload for fetching a file link.
/// </summary>
public sealed record FetchFilePayload
{
    /// <summary>
    /// Gets the folder file identifier.
    /// </summary>
    [JsonPropertyName("folder_file_id")]
    public string FolderFileId { get; init; } = string.Empty;
}

/// <summary>
/// Request payload for creating an archive link.
/// </summary>
public sealed record CreateArchivePayload
{
    /// <summary>
    /// Gets the folder identifier.
    /// </summary>
    [JsonIgnore]
    public string FolderId { get; init; } = string.Empty;

    /// <summary>
    /// Gets the encoded archive payload.
    /// </summary>
    [JsonPropertyName("archive_arr")]
    public string ArchiveArr => $"[{{\"type\":\"folder\",\"id\":{FolderId}}}]";
}

/// <summary>
/// Request payload for searching files.
/// </summary>
public sealed record SearchFilesPayload
{
    /// <summary>
    /// Gets the search query.
    /// </summary>
    [JsonPropertyName("search_query")]
    public string SearchQuery { get; init; } = string.Empty;
}

/// <summary>
/// Request payload for adding a folder.
/// </summary>
public sealed record AddFolderPayload
{
    /// <summary>
    /// Gets the folder name.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;
}

/// <summary>
/// Request payload for renaming a file.
/// </summary>
public sealed record RenameFilePayload
{
    /// <summary>
    /// Gets the new name.
    /// </summary>
    [JsonPropertyName("rename_to")]
    public string RenameTo { get; init; } = string.Empty;

    /// <summary>
    /// Gets the file identifier.
    /// </summary>
    [JsonPropertyName("file_id")]
    public string FileId { get; init; } = string.Empty;
}

/// <summary>
/// Request payload for renaming a folder.
/// </summary>
public sealed record RenameFolderPayload
{
    /// <summary>
    /// Gets the new name.
    /// </summary>
    [JsonPropertyName("rename_to")]
    public string RenameTo { get; init; } = string.Empty;

    /// <summary>
    /// Gets the folder identifier.
    /// </summary>
    [JsonPropertyName("folder_id")]
    public string FolderId { get; init; } = string.Empty;
}

/// <summary>
/// Request payload for deleting an item.
/// </summary>
public sealed record DeleteItemPayload
{
    /// <summary>
    /// Gets the item type.
    /// </summary>
    [JsonIgnore]
    public string ItemType { get; init; } = string.Empty;

    /// <summary>
    /// Gets the item identifier.
    /// </summary>
    [JsonIgnore]
    public string ItemId { get; init; } = string.Empty;

    /// <summary>
    /// Gets the encoded delete payload.
    /// </summary>
    [JsonPropertyName("delete_arr")]
    public string DeleteArr => $"[{{\"type\":\"{ItemType}\",\"id\":{ItemId}}}]";
}

/// <summary>
/// Request payload for removing a wishlist item.
/// </summary>
public sealed record RemoveWishlistPayload
{
    /// <summary>
    /// Gets the wishlist identifier.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;
}

/// <summary>
/// Request payload for changing the account name.
/// </summary>
public sealed record ChangeNamePayload
{
    /// <summary>
    /// Gets the new full name.
    /// </summary>
    [JsonPropertyName("fullname")]
    public string Fullname { get; init; } = string.Empty;

    /// <summary>
    /// Gets the current password.
    /// </summary>
    [JsonPropertyName("password")]
    public string Password { get; init; } = string.Empty;

    /// <summary>
    /// Gets the setting identifier.
    /// </summary>
    [JsonPropertyName("setting")]
    public string Setting { get; init; } = "fullname";
}

/// <summary>
/// Request payload for changing the account password.
/// </summary>
public sealed record ChangePasswordPayload
{
    /// <summary>
    /// Gets the current password.
    /// </summary>
    [JsonPropertyName("password")]
    public string Password { get; init; } = string.Empty;

    /// <summary>
    /// Gets the new password.
    /// </summary>
    [JsonPropertyName("new_password")]
    public string NewPassword { get; init; } = string.Empty;

    /// <summary>
    /// Gets the repeated new password.
    /// </summary>
    [JsonPropertyName("new_password_repeat")]
    public string NewPasswordRepeat { get; init; } = string.Empty;

    /// <summary>
    /// Gets the setting identifier.
    /// </summary>
    [JsonPropertyName("setting")]
    public string Setting { get; init; } = "password";
}