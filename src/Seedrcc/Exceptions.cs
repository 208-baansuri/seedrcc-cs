using System.Net.Http;
using System.Text.Json;

namespace Seedrcc;

/// <summary>
/// Base exception type for Seedr client errors.
/// </summary>
public class SeedrException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SeedrException"/> class.
    /// </summary>
    /// <param name="message">Human-readable error message.</param>
    /// <param name="innerException">Underlying exception, if any.</param>
    public SeedrException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}

/// <summary>
/// Represents errors while encoding or decoding token data.
/// </summary>
public sealed class TokenException : SeedrException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TokenException"/> class.
    /// </summary>
    /// <param name="message">Human-readable error message.</param>
    public TokenException(string message)
        : base(message)
    {
    }
}

/// <summary>
/// Represents network or transport-level failures.
/// </summary>
public sealed class NetworkException : SeedrException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NetworkException"/> class.
    /// </summary>
    /// <param name="message">Human-readable error message.</param>
    /// <param name="innerException">Underlying exception, if any.</param>
    public NetworkException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}

/// <summary>
/// Represents server-side HTTP failures.
/// </summary>
public sealed class ServerException : SeedrException
{
    /// <summary>
    /// Gets the HTTP response that caused the exception, if available.
    /// </summary>
    public HttpResponseMessage? Response { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ServerException"/> class.
    /// </summary>
    /// <param name="defaultMessage">Fallback error message.</param>
    /// <param name="response">HTTP response associated with the error.</param>
    public ServerException(string defaultMessage = "A server error occurred.", HttpResponseMessage? response = null)
        : base(response is null ? defaultMessage : $"{(int)response.StatusCode} {response.ReasonPhrase}")
    {
        Response = response;
    }
}

/// <summary>
/// Represents authentication and authorization failures.
/// </summary>
public sealed class AuthenticationException : SeedrException
{
    /// <summary>
    /// Gets the HTTP response that caused the exception, if available.
    /// </summary>
    public HttpResponseMessage? Response { get; }

    /// <summary>
    /// Gets the API error type parsed from the response when present.
    /// </summary>
    public string? ErrorType { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthenticationException"/> class.
    /// </summary>
    /// <param name="defaultMessage">Fallback error message.</param>
    /// <param name="response">HTTP response associated with the error.</param>
    public AuthenticationException(string defaultMessage = "An authentication error occurred.", HttpResponseMessage? response = null)
        : base(GetMessage(defaultMessage, response, out var errorType))
    {
        Response = response;
        ErrorType = errorType;
    }

    private static string GetMessage(string defaultMessage, HttpResponseMessage? response, out string? errorType)
    {
        errorType = null;

        if (response?.Content is null)
        {
            return defaultMessage;
        }

        try
        {
            var json = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                return defaultMessage;
            }

            if (document.RootElement.TryGetProperty("error_description", out var description))
            {
                if (document.RootElement.TryGetProperty("error", out var error))
                {
                    errorType = error.GetString();
                }

                return description.GetString() ?? defaultMessage;
            }

            if (document.RootElement.TryGetProperty("error", out var errorOnly))
            {
                errorType = errorOnly.GetString();
            }
        }
        catch (JsonException)
        {
        }

        return defaultMessage;
    }
}

/// <summary>
/// Thrown when a torrent cannot be added because the account has no free storage space.
/// Seedr automatically adds the torrent to the wishlist.
/// </summary>
public sealed class NotEnoughStorageException : SeedrException
{
    /// <summary>
    /// Gets the HTTP response that caused the exception, if available.
    /// </summary>
    public HttpResponseMessage? Response { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="NotEnoughStorageException"/> class.
    /// </summary>
    /// <param name="response">HTTP response associated with the error.</param>
    public NotEnoughStorageException(HttpResponseMessage? response = null)
        : base("Not enough storage space to add the torrent. The torrent has been added to the wishlist.")
    {
        Response = response;
    }
}

/// <summary>
/// Thrown when a torrent cannot be added because another torrent is already downloading (queue is full).
/// Seedr automatically adds the torrent to the wishlist.
/// </summary>
public sealed class QueueFullException : SeedrException
{
    /// <summary>
    /// Gets the HTTP response that caused the exception, if available.
    /// </summary>
    public HttpResponseMessage? Response { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="QueueFullException"/> class.
    /// </summary>
    /// <param name="response">HTTP response associated with the error.</param>
    public QueueFullException(HttpResponseMessage? response = null)
        : base("The download queue is full. The torrent has been added to the wishlist.")
    {
        Response = response;
    }
}

/// <summary>
/// Represents a structured API error returned by Seedr endpoints.
/// </summary>
public sealed class ApiException : SeedrException
{
    /// <summary>
    /// Gets the HTTP response that caused the exception, if available.
    /// </summary>
    public HttpResponseMessage? Response { get; }

    /// <summary>
    /// Gets the API numeric error code when present.
    /// </summary>
    public int? Code { get; }

    /// <summary>
    /// Gets the API error type or result value when present.
    /// </summary>
    public string? ErrorType { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ApiException"/> class.
    /// </summary>
    /// <param name="defaultMessage">Fallback error message.</param>
    /// <param name="response">HTTP response associated with the error.</param>
    public ApiException(string defaultMessage = "An API error occurred.", HttpResponseMessage? response = null)
        : base(GetMessage(defaultMessage, response, out var code, out var errorType))
    {
        Response = response;
        Code = code;
        ErrorType = errorType;
    }

    private static string GetMessage(string defaultMessage, HttpResponseMessage? response, out int? code, out string? errorType)
    {
        code = null;
        errorType = null;

        if (response?.Content is null)
        {
            return defaultMessage;
        }

        try
        {
            var json = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                return defaultMessage;
            }

            if (document.RootElement.TryGetProperty("code", out var codeElement) && codeElement.TryGetInt32(out var parsedCode))
            {
                code = parsedCode;
            }

            if (document.RootElement.TryGetProperty("result", out var resultElement))
            {
                errorType = resultElement.ValueKind == JsonValueKind.String ? resultElement.GetString() : resultElement.ToString();
            }

            if (document.RootElement.TryGetProperty("error", out var errorElement))
            {
                return errorElement.GetString() ?? defaultMessage;
            }
        }
        catch (JsonException)
        {
        }

        return defaultMessage;
    }
}