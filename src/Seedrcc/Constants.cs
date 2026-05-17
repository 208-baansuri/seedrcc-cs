namespace Seedrcc;

/// <summary>
/// Defines API endpoints and client identifiers used by Seedr clients.
/// </summary>
public static class Constants
{
    /// <summary>
    /// Base URL for Seedr API endpoints.
    /// </summary>
    public const string BaseApiUrl = "https://www.seedr.cc/api";

    /// <summary>
    /// Base URL for OAuth endpoints.
    /// </summary>
    public const string OAuthUrl = "https://www.seedr.cc/oauth_test";

    /// <summary>
    /// Resource endpoint used for authenticated API operations.
    /// </summary>
    public const string ResourceUrl = OAuthUrl + "/resource.php";

    /// <summary>
    /// OAuth token endpoint.
    /// </summary>
    public const string TokenUrl = OAuthUrl + "/token.php";

    /// <summary>
    /// Endpoint used to obtain a device code.
    /// </summary>
    public const string DeviceCodeUrl = BaseApiUrl + "/device/code";

    /// <summary>
    /// Endpoint used to authorize a device code.
    /// </summary>
    public const string DeviceAuthorizeUrl = BaseApiUrl + "/device/authorize";

    /// <summary>
    /// Client identifier used for device-code authentication.
    /// </summary>
    public const string DeviceClientId = "seedr_xbmc";

    /// <summary>
    /// Client identifier used for username/password authentication.
    /// </summary>
    public const string PswrdClientId = "seedr_chrome";
}