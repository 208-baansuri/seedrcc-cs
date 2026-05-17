namespace Seedrcc;

/// <summary>
/// Delegate invoked when a client refreshes and updates its token.
/// </summary>
/// <param name="token">Updated token value.</param>
public delegate void TokenRefreshHandler(Token token);

/// <summary>
/// Async delegate invoked when a client refreshes and updates its token.
/// </summary>
/// <param name="token">Updated token value.</param>
public delegate Task AsyncTokenRefreshHandler(Token token);

/// <summary>
/// Base type for Seedr clients that manages shared HTTP and token state.
/// </summary>
public abstract class SeedrClientBase : IDisposable
{
    /// <summary>
    /// HTTP client used to make requests to the Seedr API.
    /// </summary>
    protected readonly HttpClient HttpClient;
    /// <summary>
    /// Indicates whether this instance created the <see cref="HttpClient"/> and is responsible for disposing it.
    /// </summary>
    protected readonly bool ManagesClientLifecycle;

    /// <summary>
    /// Optional callback invoked after the token is refreshed.
    /// </summary>
    protected readonly TokenRefreshHandler? OnTokenRefresh;

    /// <summary>
    /// Initializes a new instance of the <see cref="SeedrClientBase"/> class.
    /// </summary>
    /// <param name="token">Initial authentication token.</param>
    /// <param name="onTokenRefresh">Optional callback invoked after token refresh.</param>
    /// <param name="httpClient">Optional externally managed HTTP client.</param>
    /// <param name="timeout">Optional timeout used when creating an internal HTTP client.</param>
    protected SeedrClientBase(Token token, TokenRefreshHandler? onTokenRefresh = null, HttpClient? httpClient = null, TimeSpan? timeout = null)
    {
        Token = token;
        OnTokenRefresh = onTokenRefresh;

        if (httpClient is not null)
        {
            HttpClient = httpClient;
            ManagesClientLifecycle = false;
        }
        else
        {
            HttpClient = new HttpClient
            {
                Timeout = timeout ?? TimeSpan.FromSeconds(30),
            };
            ManagesClientLifecycle = true;
        }

        HttpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token.AccessToken);
    }

    /// <summary>
    /// Gets the current token used for authenticated requests.
    /// </summary>
    public Token Token { get; protected set; }

    /// <summary>
    /// Releases resources used by the client.
    /// </summary>
    public virtual void Dispose()
    {
        if (ManagesClientLifecycle)
        {
            HttpClient.Dispose();
        }

        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Update the client's current token and refresh the Authorization header.
    /// </summary>
    /// <param name="token">New token value.</param>
    protected void UpdateToken(Token token)
    {
        Token = token;
        HttpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token.AccessToken);
        OnTokenRefresh?.Invoke(token);
    }
}