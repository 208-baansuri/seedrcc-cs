using System.Text.Json;
using System.Text.Json.Serialization;

namespace Seedrcc;

/// <summary>
/// Represents the SeedrModel model.
/// </summary>
public abstract record SeedrModel
{
    /// <summary>
    /// Gets any additional JSON properties that are not mapped to typed members.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Raw { get; init; }
}

/// <summary>
/// Represents the File model.
/// </summary>
public sealed record File : SeedrModel
{
    /// <summary>
    /// Gets the FileId value.
    /// </summary>
    [JsonPropertyName("file_id")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long FileId { get; init; }

    /// <summary>
    /// Gets the Name value.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Size value.
    /// </summary>
    [JsonPropertyName("size")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long Size { get; init; }

    /// <summary>
    /// Gets the FolderId value.
    /// </summary>
    [JsonPropertyName("folder_id")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long FolderId { get; init; }

    /// <summary>
    /// Gets the FolderFileId value.
    /// </summary>
    [JsonPropertyName("folder_file_id")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long FolderFileId { get; init; }

    /// <summary>
    /// Gets the Hash value.
    /// </summary>
    [JsonPropertyName("hash")]
    public string Hash { get; init; } = string.Empty;

    /// <summary>
    /// Gets the LastUpdate value.
    /// </summary>
    [JsonPropertyName("last_update")]
    [JsonConverter(typeof(SeedrDateTimeConverter))]
    public DateTime? LastUpdate { get; init; }

    /// <summary>
    /// Gets the PlayAudio value.
    /// </summary>
    [JsonPropertyName("play_audio")]
    public bool PlayAudio { get; init; }

    /// <summary>
    /// Gets the PlayVideo value.
    /// </summary>
    [JsonPropertyName("play_video")]
    public bool PlayVideo { get; init; }

    /// <summary>
    /// Gets the VideoProgress value.
    /// </summary>
    [JsonPropertyName("video_progress")]
    public string? VideoProgress { get; init; }

    /// <summary>
    /// Gets the IsLost value.
    /// </summary>
    [JsonPropertyName("is_lost")]
    public int IsLost { get; init; }

    /// <summary>
    /// Gets the Thumb value.
    /// </summary>
    [JsonPropertyName("thumb")]
    public string? Thumb { get; init; }
}

/// <summary>
/// Represents the Torrent model.
/// </summary>
public sealed record Torrent : SeedrModel
{
    /// <summary>
    /// Gets the Id value.
    /// </summary>
    [JsonPropertyName("id")]
    public long Id { get; init; }

    /// <summary>
    /// Gets the Name value.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Size value.
    /// </summary>
    [JsonPropertyName("size")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long Size { get; init; }

    /// <summary>
    /// Gets the Hash value.
    /// </summary>
    [JsonPropertyName("hash")]
    public string Hash { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Progress value.``
    /// </summary>
    [JsonPropertyName("progress")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public double Progress { get; init; }

    /// <summary>
    /// Gets the LastUpdate value.
    /// </summary>
    [JsonPropertyName("last_update")]
    [JsonConverter(typeof(SeedrDateTimeConverter))]
    public DateTime? LastUpdate { get; init; }

    /// <summary>
    /// Gets the Folder value.
    /// </summary>
    [JsonPropertyName("folder")]
    public string Folder { get; init; } = string.Empty;

    /// <summary>
    /// Gets the DownloadRate value.
    /// </summary>
    [JsonPropertyName("download_rate")]
    public int DownloadRate { get; init; }

    /// <summary>
    /// Gets the UploadRate value.
    /// </summary>
    [JsonPropertyName("upload_rate")]
    public int UploadRate { get; init; }

    /// <summary>
    /// Gets the TorrentQuality value.
    /// </summary>
    [JsonPropertyName("torrent_quality")]
    public int? TorrentQuality { get; init; }

    /// <summary>
    /// Gets the ConnectedTo value.
    /// </summary>
    [JsonPropertyName("connected_to")]
    public int ConnectedTo { get; init; }

    /// <summary>
    /// Gets the DownloadingFrom value.
    /// </summary>
    [JsonPropertyName("downloading_from")]
    public int DownloadingFrom { get; init; }

    /// <summary>
    /// Gets the UploadingTo value.
    /// </summary>
    [JsonPropertyName("uploading_to")]
    public int UploadingTo { get; init; }

    /// <summary>
    /// Gets the Seeders value.
    /// </summary>
    [JsonPropertyName("seeders")]
    public int Seeders { get; init; }

    /// <summary>
    /// Gets the Leechers value.
    /// </summary>
    [JsonPropertyName("leechers")]
    public int Leechers { get; init; }

    /// <summary>
    /// Gets the Warnings value.
    /// </summary>
    [JsonPropertyName("warnings")]
    [JsonConverter(typeof(SeedrStringListConverter))]
    public List<string>? Warnings { get; init; }

    /// <summary>
    /// Gets the Stopped value.
    /// </summary>
    [JsonPropertyName("stopped")]
    public int Stopped { get; init; }

    /// <summary>
    /// Gets the ProgressUrl value.
    /// </summary>
    [JsonPropertyName("progress_url")]
    public string? ProgressUrl { get; init; }
}

/// <summary>
/// Represents the Folder model.
/// </summary>
public record Folder : SeedrModel
{
    /// <summary>
    /// Gets the Id value.
    /// </summary>
    [JsonPropertyName("id")]
    public long Id { get; init; }

    /// <summary>
    /// Gets the Name value.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Fullname value.
    /// </summary>
    [JsonPropertyName("fullname")]
    public string Fullname { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Size value.
    /// </summary>
    [JsonPropertyName("size")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long Size { get; init; }

    /// <summary>
    /// Gets the LastUpdate value.
    /// </summary>
    [JsonPropertyName("last_update")]
    [JsonConverter(typeof(SeedrDateTimeConverter))]
    public DateTime? LastUpdate { get; init; }

    /// <summary>
    /// Gets the IsShared value.
    /// </summary>
    [JsonPropertyName("is_shared")]
    public bool IsShared { get; init; }

    /// <summary>
    /// Gets the PlayAudio value.
    /// </summary>
    [JsonPropertyName("play_audio")]
    public bool PlayAudio { get; init; }

    /// <summary>
    /// Gets the PlayVideo value.
    /// </summary>
    [JsonPropertyName("play_video")]
    public bool PlayVideo { get; init; }

    /// <summary>
    /// Gets the Folders value.
    /// </summary>
    [JsonPropertyName("folders")]
    public List<Folder> Folders { get; init; } = new List<Folder>();

    /// <summary>
    /// Gets the Files value.
    /// </summary>
    [JsonPropertyName("files")]
    public List<File> Files { get; init; } = new List<File>();

    /// <summary>
    /// Gets the Torrents value.
    /// </summary>
    [JsonPropertyName("torrents")]
    public List<Torrent> Torrents { get; init; } = new List<Torrent>();

    /// <summary>
    /// Gets the Parent value.
    /// </summary>
    [JsonPropertyName("parent")]
    public int? Parent { get; init; }

    /// <summary>
    /// Gets the Timestamp value.
    /// </summary>
    [JsonPropertyName("timestamp")]
    [JsonConverter(typeof(SeedrDateTimeConverter))]
    public DateTime? Timestamp { get; init; }

    /// <summary>
    /// Gets the Indexes value.
    /// </summary>
    [JsonPropertyName("indexes")]
    public List<object> Indexes { get; init; } = new List<object>();
}

/// <summary>
/// Represents the AccountSettings model.
/// </summary>
public sealed record AccountSettings : SeedrModel
{
    /// <summary>
    /// Gets the AllowRemoteAccess value.
    /// </summary>
    [JsonPropertyName("allow_remote_access")]
    public bool AllowRemoteAccess { get; init; }

    /// <summary>
    /// Gets the SiteLanguage value.
    /// </summary>
    [JsonPropertyName("site_language")]
    public string SiteLanguage { get; init; } = string.Empty;

    /// <summary>
    /// Gets the SubtitlesLanguage value.
    /// </summary>
    [JsonPropertyName("subtitles_language")]
    public string SubtitlesLanguage { get; init; } = string.Empty;

    /// <summary>
    /// Gets the EmailAnnouncements value.
    /// </summary>
    [JsonPropertyName("email_announcements")]
    public bool EmailAnnouncements { get; init; }

    /// <summary>
    /// Gets the EmailNewsletter value.
    /// </summary>
    [JsonPropertyName("email_newsletter")]
    public bool EmailNewsletter { get; init; }
}

/// <summary>
/// Represents the AccountInfo model.
/// </summary>
public sealed record AccountInfo : SeedrModel
{
    /// <summary>
    /// Gets the Username value.
    /// </summary>
    [JsonPropertyName("username")]
    public string Username { get; init; } = string.Empty;

    /// <summary>
    /// Gets the UserId value.
    /// </summary>
    [JsonPropertyName("user_id")]
    public int UserId { get; init; }

    /// <summary>
    /// Gets the Premium value.
    /// </summary>
    [JsonPropertyName("premium")]
    public bool Premium { get; init; }

    /// <summary>
    /// Gets the PackageId value.
    /// </summary>
    [JsonPropertyName("package_id")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public int PackageId { get; init; }

    /// <summary>
    /// Gets the PackageName value.
    /// </summary>
    [JsonPropertyName("package_name")]
    public string PackageName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the SpaceUsed value.
    /// </summary>
    [JsonPropertyName("space_used")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long SpaceUsed { get; init; }

    /// <summary>
    /// Gets the SpaceMax value.
    /// </summary>
    [JsonPropertyName("space_max")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long SpaceMax { get; init; }

    /// <summary>
    /// Gets the BandwidthUsed value.
    /// </summary>
    [JsonPropertyName("bandwidth_used")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public int BandwidthUsed { get; init; }

    /// <summary>
    /// Gets the Email value.
    /// </summary>
    [JsonPropertyName("email")]
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Wishlist value.
    /// </summary>
    [JsonPropertyName("wishlist")]
    public List<object> Wishlist { get; init; } = [];

    /// <summary>
    /// Gets the Invites value.
    /// </summary>
    [JsonPropertyName("invites")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public int Invites { get; init; }

    /// <summary>
    /// Gets the InvitesAccepted value.
    /// </summary>
    [JsonPropertyName("invites_accepted")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public int InvitesAccepted { get; init; }

    /// <summary>
    /// Gets the MaxInvites value.
    /// </summary>
    [JsonPropertyName("max_invites")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public int MaxInvites { get; init; }
}

/// <summary>
/// Represents the UserSettings model.
/// </summary>
public sealed record UserSettings : SeedrModel
{
    /// <summary>
    /// Gets the Result value.
    /// </summary>
    [JsonPropertyName("result")]
    public bool Result { get; init; }

    /// <summary>
    /// Gets the Code value.
    /// </summary>
    [JsonPropertyName("code")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public int Code { get; init; }

    /// <summary>
    /// Gets the Settings value.
    /// </summary>
    [JsonPropertyName("settings")]
    public AccountSettings Settings { get; init; } = new();

    /// <summary>
    /// Gets the Account value.
    /// </summary>
    [JsonPropertyName("account")]
    public AccountInfo Account { get; init; } = new();

    /// <summary>
    /// Gets the Country value.
    /// </summary>
    [JsonPropertyName("country")]
    public string Country { get; init; } = string.Empty;
}

/// <summary>
/// Represents the MemoryBandwidth model.
/// </summary>
public sealed record MemoryBandwidth : SeedrModel
{
    /// <summary>
    /// Gets the BandwidthUsed value.
    /// </summary>
    [JsonPropertyName("bandwidth_used")]
    public int BandwidthUsed { get; init; }

    /// <summary>
    /// Gets the BandwidthMax value.
    /// </summary>
    [JsonPropertyName("bandwidth_max")]
    public int BandwidthMax { get; init; }

    /// <summary>
    /// Gets the SpaceUsed value.
    /// </summary>
    [JsonPropertyName("space_used")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long SpaceUsed { get; init; }

    /// <summary>
    /// Gets the SpaceMax value.
    /// </summary>
    [JsonPropertyName("space_max")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long SpaceMax { get; init; }

    /// <summary>
    /// Gets the IsPremium value.
    /// </summary>
    [JsonPropertyName("is_premium")]
    public bool IsPremium { get; init; }
}

/// <summary>
/// Represents the Device model.
/// </summary>
public sealed record Device : SeedrModel
{
    /// <summary>
    /// Gets the ClientId value.
    /// </summary>
    [JsonPropertyName("client_id")]
    public string ClientId { get; init; } = string.Empty;

    /// <summary>
    /// Gets the ClientName value.
    /// </summary>
    [JsonPropertyName("client_name")]
    public string ClientName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the DeviceCode value.
    /// </summary>
    [JsonPropertyName("device_code")]
    public string DeviceCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Tk value.
    /// </summary>
    [JsonPropertyName("tk")]
    public string Tk { get; init; } = string.Empty;
}

/// <summary>
/// Represents the DeviceCode model.
/// </summary>
public sealed record DeviceCode : SeedrModel
{
    /// <summary>
    /// Gets the ExpiresIn value.
    /// </summary>
    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; init; }

    /// <summary>
    /// Gets the Interval value.
    /// </summary>
    [JsonPropertyName("interval")]
    public int Interval { get; init; }

    /// <summary>
    /// Gets the DeviceCodeValue value.
    /// </summary>
    [JsonPropertyName("device_code")]
    public string DeviceCodeValue { get; init; } = string.Empty;

    /// <summary>
    /// Gets the UserCode value.
    /// </summary>
    [JsonPropertyName("user_code")]
    public string UserCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the VerificationUrl value.
    /// </summary>
    [JsonPropertyName("verification_url")]
    public string VerificationUrl { get; init; } = string.Empty;
}

/// <summary>
/// Represents the ScannedTorrent model.
/// </summary>
public sealed record ScannedTorrent : SeedrModel
{
    /// <summary>
    /// Gets the Id value.
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; init; }

    /// <summary>
    /// Gets the Hash value.
    /// </summary>
    [JsonPropertyName("hash")]
    public string Hash { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Size value.
    /// </summary>
    [JsonPropertyName("size")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long Size { get; init; }

    /// <summary>
    /// Gets the Title value.
    /// </summary>
    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Magnet value.
    /// </summary>
    [JsonPropertyName("magnet")]
    public string Magnet { get; init; } = string.Empty;

    /// <summary>
    /// Gets the LastUse value.
    /// </summary>
    [JsonPropertyName("last_use")]
    [JsonConverter(typeof(SeedrDateTimeConverter))]
    public DateTime? LastUse { get; init; }

    /// <summary>
    /// Gets the Pct value.
    /// </summary>
    [JsonPropertyName("pct")]
    public double Pct { get; init; }

    /// <summary>
    /// Gets the Filenames value.
    /// </summary>
    [JsonPropertyName("filenames")]
    public List<string> Filenames { get; init; } = new List<string>();

    /// <summary>
    /// Gets the Filesizes value.
    /// </summary>
    [JsonPropertyName("filesizes")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public List<long> Filesizes { get; init; } = new List<long>();
}

/// <summary>
/// Represents the ListContentsResult model.
/// </summary>
public sealed record ListContentsResult : Folder
{
    /// <summary>
    /// Gets the SpaceUsed value.
    /// </summary>
    [JsonPropertyName("space_used")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long SpaceUsed { get; init; }

    /// <summary>
    /// Gets the SpaceMax value.
    /// </summary>
    [JsonPropertyName("space_max")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long SpaceMax { get; init; }

    /// <summary>
    /// Gets the SawWalkthrough value.
    /// </summary>
    [JsonPropertyName("saw_walkthrough")]
    public int SawWalkthrough { get; init; }

    /// <summary>
    /// Gets the Type value.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    /// <summary>
    /// Gets the T value.
    /// </summary>
    [JsonPropertyName("t")]
    [JsonConverter(typeof(SeedrDateTimeListConverter))]
    public List<DateTime?> T { get; init; } = new List<DateTime?>();
}

/// <summary>
/// Represents the AddTorrentResult model.
/// </summary>
public sealed record AddTorrentResult : SeedrModel
{
    /// <summary>
    /// Gets the Result value.
    /// </summary>
    [JsonPropertyName("result")]
    public bool Result { get; init; }

    /// <summary>
    /// Gets the UserTorrentId value.
    /// </summary>
    [JsonPropertyName("user_torrent_id")]
    public int? UserTorrentId { get; init; }

    /// <summary>
    /// Gets the Title value.
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Gets the TorrentHash value.
    /// </summary>
    [JsonPropertyName("torrent_hash")]
    public string? TorrentHash { get; init; }

    /// <summary>
    /// Gets the Code value.
    /// </summary>
    [JsonPropertyName("code")]
    public int? Code { get; init; }
}

/// <summary>
/// Represents the CreateArchiveResult model.
/// </summary>
public sealed record CreateArchiveResult : SeedrModel
{
    /// <summary>
    /// Gets the Result value.
    /// </summary>
    [JsonPropertyName("result")]
    public bool Result { get; init; }

    /// <summary>
    /// Gets the ArchiveId value.
    /// </summary>
    [JsonPropertyName("archive_id")]
    public int ArchiveId { get; init; }

    /// <summary>
    /// Gets the ArchiveUrl value.
    /// </summary>
    [JsonPropertyName("archive_url")]
    public string ArchiveUrl { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Code value.
    /// </summary>
    [JsonPropertyName("code")]
    public int? Code { get; init; }
}

/// <summary>
/// Represents the FetchFileResult model.
/// </summary>
public sealed record FetchFileResult : SeedrModel
{
    /// <summary>
    /// Gets the Result value.
    /// </summary>
    [JsonPropertyName("result")]
    public bool Result { get; init; }

    /// <summary>
    /// Gets the Url value.
    /// </summary>
    [JsonPropertyName("url")]
    public string Url { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Name value.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;
}

/// <summary>
/// Represents the ScanPageResult model.
/// </summary>
public sealed record ScanPageResult : SeedrModel
{
    /// <summary>
    /// Gets the Result value.
    /// </summary>
    [JsonPropertyName("result")]
    public bool Result { get; init; }

    /// <summary>
    /// Gets the Torrents value.
    /// </summary>
    [JsonPropertyName("torrents")]
    public List<ScannedTorrent> Torrents { get; init; } = [];
}

/// <summary>
/// Represents the TorrentProgressStats model.
/// </summary>
public sealed record TorrentProgressStats : SeedrModel
{
    /// <summary>
    /// Gets the TorrentHash value.
    /// </summary>
    [JsonPropertyName("torrent_hash")]
    public string TorrentHash { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Progress value.
    /// </summary>
    [JsonPropertyName("progress")]
    public double Progress { get; init; }

    /// <summary>
    /// Gets the Title value.
    /// </summary>
    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Gets the DownloadingFrom value.
    /// </summary>
    [JsonPropertyName("downloading_from")]
    public int DownloadingFrom { get; init; }

    /// <summary>
    /// Gets the UploadingTo value.
    /// </summary>
    [JsonPropertyName("uploading_to")]
    public int UploadingTo { get; init; }

    /// <summary>
    /// Gets the Warnings value.
    /// </summary>
    [JsonPropertyName("warnings")]
    public string Warnings { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Stopped value.
    /// </summary>
    [JsonPropertyName("stopped")]
    public int Stopped { get; init; }

    /// <summary>
    /// Gets the FolderCreated value.
    /// </summary>
    [JsonPropertyName("folder_created")]
    public int FolderCreated { get; init; }

    /// <summary>
    /// Gets the DownloadRate value.
    /// </summary>
    [JsonPropertyName("download_rate")]
    public double DownloadRate { get; init; }

    /// <summary>
    /// Gets the Size value.
    /// </summary>
    [JsonPropertyName("size")]
    public int Size { get; init; }

    /// <summary>
    /// Gets the TorrentQuality value.
    /// </summary>
    [JsonPropertyName("torrent_quality")]
    public int? TorrentQuality { get; init; }

    /// <summary>
    /// Gets the Seeders value.
    /// </summary>
    [JsonPropertyName("seeders")]
    public int Seeders { get; init; }

    /// <summary>
    /// Gets the Leechers value.
    /// </summary>
    [JsonPropertyName("leechers")]
    public int Leechers { get; init; }

    /// <summary>
    /// Gets the SeedRatio value.
    /// </summary>
    [JsonPropertyName("seed_ratio")]
    public double SeedRatio { get; init; }
}

/// <summary>
/// Represents the TorrentProgress model.
/// </summary>
public sealed record TorrentProgress : SeedrModel
{
    /// <summary>
    /// Gets the Title value.
    /// </summary>
    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Size value.
    /// </summary>
    [JsonPropertyName("size")]
    public int Size { get; init; }

    /// <summary>
    /// Gets the Progress value.
    /// </summary>
    [JsonPropertyName("progress")]
    public double Progress { get; init; }

    /// <summary>
    /// Gets the Hash value.
    /// </summary>
    [JsonPropertyName("hash")]
    public string Hash { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Stopped value.
    /// </summary>
    [JsonPropertyName("stopped")]
    public int Stopped { get; init; }

    /// <summary>
    /// Gets the DownloadRate value.
    /// </summary>
    [JsonPropertyName("download_rate")]
    public double DownloadRate { get; init; }

    /// <summary>
    /// Gets the Stats value.
    /// </summary>
    [JsonPropertyName("stats")]
    public TorrentProgressStats Stats { get; init; } = new();

    /// <summary>
    /// Gets the TorrentQuality value.
    /// </summary>
    [JsonPropertyName("torrent_quality")]
    public int? TorrentQuality { get; init; }

    /// <summary>
    /// Gets the Warnings value.
    /// </summary>
    [JsonPropertyName("warnings")]
    public string Warnings { get; init; } = string.Empty;

    /// <summary>
    /// Gets the FilesProgress value.
    /// </summary>
    [JsonPropertyName("files_progress")]
    public List<object> FilesProgress { get; init; } = new List<object>();
}

/// <summary>
/// Represents the APIResult model.
/// </summary>
public sealed record APIResult : SeedrModel
{
    /// <summary>
    /// Gets the Result value.
    /// </summary>
    [JsonPropertyName("result")]
    public bool Result { get; init; }

    /// <summary>
    /// Gets the Code value.
    /// </summary>
    [JsonPropertyName("code")]
    public int? Code { get; init; }
}

/// <summary>
/// Represents the RefreshTokenResult model.
/// </summary>
public sealed record RefreshTokenResult : SeedrModel
{
    /// <summary>
    /// Gets the AccessToken value.
    /// </summary>
    [JsonPropertyName("access_token")]
    public string AccessToken { get; init; } = string.Empty;

    /// <summary>
    /// Gets the ExpiresIn value.
    /// </summary>
    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; init; }

    /// <summary>
    /// Gets the TokenType value.
    /// </summary>
    [JsonPropertyName("token_type")]
    public string TokenType { get; init; } = string.Empty;

    /// <summary>
    /// Gets the Scope value.
    /// </summary>
    [JsonPropertyName("scope")]
    public string? Scope { get; init; }
}