using System.Text.Json;

internal static class SeedrIntegrationScenarios
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
    };

    public static async Task RunAsync(Seedrcc.SeedrClient client, string label)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"{label} Integration options:");
            Console.WriteLine("0. Exit");
            Console.WriteLine("1. Get settings");
            Console.WriteLine("2. Get memory bandwidth");
            Console.WriteLine("3. List contents");
            Console.WriteLine("4. Refresh token");
            Console.WriteLine("5. Add torrent");
            Console.WriteLine("6. Scan page");
            Console.WriteLine("7. Fetch file");
            Console.WriteLine("8. Create archive");
            Console.WriteLine("9. Search files");
            Console.WriteLine("10. Add folder");
            Console.WriteLine("11. Rename file");
            Console.WriteLine("12. Rename folder");
            Console.WriteLine("13. Delete file");
            Console.WriteLine("14. Delete folder");
            Console.WriteLine("15. Delete torrent");
            Console.WriteLine("16. Delete wishlist item");
            Console.WriteLine("17. Get devices");
            Console.WriteLine("18. Get torrent progress");
            Console.WriteLine("19. Change name");
            Console.WriteLine("20. Change password");
            Console.Write($"{label} Select an option: ");

            var choice = (Console.ReadLine() ?? string.Empty).Trim();
            if (choice == "0")
            {
                return;
            }

            await ExecuteAsync(choice, client, label).ConfigureAwait(false);
        }
    }

    public static string ReadSecret()
    {
        if (Console.IsInputRedirected)
        {
            return Console.ReadLine() ?? string.Empty;
        }

        var secret = new System.Text.StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                break;
            }

            if ((key.Key == ConsoleKey.Backspace || key.Key == ConsoleKey.Delete || key.KeyChar == '\b' || key.KeyChar == '\u007f') && secret.Length > 0)
            {
                secret.Length -= 1;
                Console.Write("\b \b");
                continue;
            }

            if (!char.IsControl(key.KeyChar))
            {
                secret.Append(key.KeyChar);
                Console.Write("*");
            }
        }

        return secret.ToString();
    }

    private static async Task ExecuteAsync(string choice, Seedrcc.SeedrClient client, string label)
    {
        switch (choice)
        {
            case "1":
                await RunWithHandlingAsync(label, () => ShowSettingsAsync(client, label)).ConfigureAwait(false);
                break;
            case "2":
                await RunWithHandlingAsync(label, () => ShowMemoryBandwidthAsync(client, label)).ConfigureAwait(false);
                break;
            case "3":
                await RunWithHandlingAsync(label, () => ShowContentsAsync(client, label)).ConfigureAwait(false);
                break;
            case "4":
                await RunWithHandlingAsync(label, () => RefreshTokenAsync(client, label)).ConfigureAwait(false);
                break;
            case "5":
                await RunWithHandlingAsync(label, () => AddTorrentAsync(client, label)).ConfigureAwait(false);
                break;
            case "6":
                await RunWithHandlingAsync(label, () => ScanPageAsync(client, label)).ConfigureAwait(false);
                break;
            case "7":
                await RunWithHandlingAsync(label, () => FetchFileAsync(client, label)).ConfigureAwait(false);
                break;
            case "8":
                await RunWithHandlingAsync(label, () => CreateArchiveAsync(client, label)).ConfigureAwait(false);
                break;
            case "9":
                await RunWithHandlingAsync(label, () => SearchFilesAsync(client, label)).ConfigureAwait(false);
                break;
            case "10":
                await RunWithHandlingAsync(label, () => AddFolderAsync(client, label)).ConfigureAwait(false);
                break;
            case "11":
                await RunWithHandlingAsync(label, () => RenameFileAsync(client, label)).ConfigureAwait(false);
                break;
            case "12":
                await RunWithHandlingAsync(label, () => RenameFolderAsync(client, label)).ConfigureAwait(false);
                break;
            case "13":
                await RunWithHandlingAsync(label, () => DeleteFileAsync(client, label)).ConfigureAwait(false);
                break;
            case "14":
                await RunWithHandlingAsync(label, () => DeleteFolderAsync(client, label)).ConfigureAwait(false);
                break;
            case "15":
                await RunWithHandlingAsync(label, () => DeleteTorrentAsync(client, label)).ConfigureAwait(false);
                break;
            case "16":
                await RunWithHandlingAsync(label, () => DeleteWishlistAsync(client, label)).ConfigureAwait(false);
                break;
            case "17":
                await RunWithHandlingAsync(label, () => GetDevicesAsync(client, label)).ConfigureAwait(false);
                break;
            case "18":
                await RunWithHandlingAsync(label, () => GetTorrentProgressAsync(client, label)).ConfigureAwait(false);
                break;
            case "19":
                await RunWithHandlingAsync(label, () => ChangeNameAsync(client, label)).ConfigureAwait(false);
                break;
            case "20":
                await RunWithHandlingAsync(label, () => ChangePasswordAsync(client, label)).ConfigureAwait(false);
                break;
            default:
                Console.WriteLine($"{label} Invalid option. Please choose a number from the menu.");
                break;
        }
    }

    private static async Task RunWithHandlingAsync(string label, Func<Task> action)
    {
        try
        {
            await action().ConfigureAwait(false);
        }
        catch (Seedrcc.AuthenticationException ex)
        {
            WriteException(label, "Authentication", ex.Message, ex.Response);
        }
        catch (Seedrcc.ApiException ex)
        {
            WriteException(label, "API", ex.Message, ex.Response);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{label} Error: {ex.Message}");
        }
    }

    private static void WriteException(string label, string kind, string message, System.Net.Http.HttpResponseMessage? response)
    {
        Console.WriteLine($"{label} {kind} error: {message}");
        if (response is null)
        {
            return;
        }

        try
        {
            var body = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            Console.WriteLine($"{label} Response ({(int)response.StatusCode}): {body}");
        }
        catch
        {
            Console.WriteLine($"{label} Response ({(int)response.StatusCode}): <unavailable>");
        }
    }

    private static string Prompt(string label, string message)
    {
        Console.Write($"{label} {message}: ");
        return (Console.ReadLine() ?? string.Empty).Trim();
    }

    private static string PromptRequired(string label, string message)
    {
        while (true)
        {
            var value = Prompt(label, message);
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine($"{label} Value is required.");
        }
    }

    private static bool Confirm(string label, string action)
    {
        var confirmation = Prompt(label, $"Type YES to confirm {action}");
        return string.Equals(confirmation, "YES", StringComparison.OrdinalIgnoreCase);
    }

    private static async Task ShowSettingsAsync(Seedrcc.SeedrClient client, string label)
    {
        var settings = await client.GetSettingsAsync().ConfigureAwait(false);
        Console.WriteLine($"{label} Username: {settings.Account.Username}");
        Console.WriteLine(JsonSerializer.Serialize(settings, JsonOptions));
    }

    private static async Task ShowMemoryBandwidthAsync(Seedrcc.SeedrClient client, string label)
    {
        var usage = await client.GetMemoryBandwidthAsync().ConfigureAwait(false);
        Console.WriteLine($"{label} Space used: {usage.SpaceUsed}/{usage.SpaceMax}");
        Console.WriteLine($"{label} Bandwidth used: {usage.BandwidthUsed}/{usage.BandwidthMax}");
        Console.WriteLine(JsonSerializer.Serialize(usage, JsonOptions));
    }

    private static async Task ShowContentsAsync(Seedrcc.SeedrClient client, string label)
    {
        var folderId = Prompt(label, "Folder id (default 0)");
        if (string.IsNullOrWhiteSpace(folderId))
        {
            folderId = "0";
        }

        var contents = await client.ListContentsAsync(folderId).ConfigureAwait(false);
        Console.WriteLine($"{label} Root folder: {contents.Name} (id={contents.Id})");
        Console.WriteLine($"{label} Folders: {contents.Folders.Count}, Files: {contents.Files.Count}, Torrents: {contents.Torrents.Count}");
        Console.WriteLine(JsonSerializer.Serialize(contents, JsonOptions));
    }

    private static async Task RefreshTokenAsync(Seedrcc.SeedrClient client, string label)
    {
        var refreshed = await client.RefreshTokenAsync().ConfigureAwait(false);
        Console.WriteLine($"{label} Token refreshed. Expires in: {refreshed.ExpiresIn}");
        Console.WriteLine(JsonSerializer.Serialize(refreshed, JsonOptions));
    }

    private static async Task AddTorrentAsync(Seedrcc.SeedrClient client, string label)
    {
        var magnetLink = Prompt(label, "Magnet link (leave blank if using torrent file)");
        var torrentFile = Prompt(label, "Torrent file path or URL (leave blank if using magnet link)");
        var wishlistId = Prompt(label, "Wishlist id (optional)");
        var folderId = Prompt(label, "Folder id (default 0)");

        if (string.IsNullOrWhiteSpace(folderId))
        {
            folderId = "0";
        }

        var result = await client.AddTorrentAsync(
            string.IsNullOrWhiteSpace(magnetLink) ? null : magnetLink,
            string.IsNullOrWhiteSpace(torrentFile) ? null : torrentFile,
            string.IsNullOrWhiteSpace(wishlistId) ? null : wishlistId,
            folderId).ConfigureAwait(false);

        Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
    }

    private static async Task ScanPageAsync(Seedrcc.SeedrClient client, string label)
    {
        var url = PromptRequired(label, "Page URL");
        var result = await client.ScanPageAsync(url).ConfigureAwait(false);
        Console.WriteLine($"{label} Torrents found: {result.Torrents.Count}");
        Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
    }

    private static async Task FetchFileAsync(Seedrcc.SeedrClient client, string label)
    {
        var fileId = PromptRequired(label, "File id");
        var result = await client.FetchFileAsync(fileId).ConfigureAwait(false);
        Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
    }

    private static async Task CreateArchiveAsync(Seedrcc.SeedrClient client, string label)
    {
        var folderId = PromptRequired(label, "Folder id");
        var result = await client.CreateArchiveAsync(folderId).ConfigureAwait(false);
        Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
    }

    private static async Task SearchFilesAsync(Seedrcc.SeedrClient client, string label)
    {
        var query = PromptRequired(label, "Search query");
        var result = await client.SearchFilesAsync(query).ConfigureAwait(false);
        Console.WriteLine($"{label} Matches: folders={result.Folders.Count}, files={result.Files.Count}, torrents={result.Torrents.Count}");
        Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
    }

    private static async Task AddFolderAsync(Seedrcc.SeedrClient client, string label)
    {
        var name = PromptRequired(label, "Folder name");
        var result = await client.AddFolderAsync(name).ConfigureAwait(false);
        Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
    }

    private static async Task RenameFileAsync(Seedrcc.SeedrClient client, string label)
    {
        var fileId = PromptRequired(label, "File id");
        var renameTo = PromptRequired(label, "New file name");
        var result = await client.RenameFileAsync(fileId, renameTo).ConfigureAwait(false);
        Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
    }

    private static async Task RenameFolderAsync(Seedrcc.SeedrClient client, string label)
    {
        var folderId = PromptRequired(label, "Folder id");
        var renameTo = PromptRequired(label, "New folder name");
        var result = await client.RenameFolderAsync(folderId, renameTo).ConfigureAwait(false);
        Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
    }

    private static async Task DeleteFileAsync(Seedrcc.SeedrClient client, string label)
    {
        var fileId = PromptRequired(label, "File id");
        if (!Confirm(label, $"delete file {fileId}"))
        {
            Console.WriteLine($"{label} Cancelled.");
            return;
        }

        var result = await client.DeleteFileAsync(fileId).ConfigureAwait(false);
        Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
    }

    private static async Task DeleteFolderAsync(Seedrcc.SeedrClient client, string label)
    {
        var folderId = PromptRequired(label, "Folder id");
        if (!Confirm(label, $"delete folder {folderId}"))
        {
            Console.WriteLine($"{label} Cancelled.");
            return;
        }

        var result = await client.DeleteFolderAsync(folderId).ConfigureAwait(false);
        Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
    }

    private static async Task DeleteTorrentAsync(Seedrcc.SeedrClient client, string label)
    {
        var torrentId = PromptRequired(label, "Torrent id");
        if (!Confirm(label, $"delete torrent {torrentId}"))
        {
            Console.WriteLine($"{label} Cancelled.");
            return;
        }

        var result = await client.DeleteTorrentAsync(torrentId).ConfigureAwait(false);
        Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
    }

    private static async Task DeleteWishlistAsync(Seedrcc.SeedrClient client, string label)
    {
        var wishlistId = PromptRequired(label, "Wishlist id");
        if (!Confirm(label, $"delete wishlist item {wishlistId}"))
        {
            Console.WriteLine($"{label} Cancelled.");
            return;
        }

        var result = await client.DeleteWishlistAsync(wishlistId).ConfigureAwait(false);
        Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
    }

    private static async Task GetDevicesAsync(Seedrcc.SeedrClient client, string label)
    {
        var devices = await client.GetDevicesAsync().ConfigureAwait(false);
        Console.WriteLine($"{label} Devices: {devices.Count}");
        Console.WriteLine(JsonSerializer.Serialize(devices, JsonOptions));
    }

    private static async Task GetTorrentProgressAsync(Seedrcc.SeedrClient client, string label)
    {
        var progressUrl = PromptRequired(label, "Torrent progress URL");
        var result = await client.GetTorrentProgressAsync(progressUrl).ConfigureAwait(false);
        Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
    }

    private static async Task ChangeNameAsync(Seedrcc.SeedrClient client, string label)
    {
        var name = PromptRequired(label, "New account name");
        Console.Write($"{label} Current password: ");
        var currentPassword = ReadSecret();
        var result = await client.ChangeNameAsync(name, currentPassword).ConfigureAwait(false);
        Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
    }

    private static async Task ChangePasswordAsync(Seedrcc.SeedrClient client, string label)
    {
        Console.Write($"{label} Current password: ");
        var oldPassword = ReadSecret();
        Console.Write($"{label} New password: ");
        var newPassword = ReadSecret();
        var result = await client.ChangePasswordAsync(oldPassword, newPassword).ConfigureAwait(false);
        Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions));
    }
}