Console.WriteLine("seedrcc C# Integration Runner");
Console.WriteLine();

Console.WriteLine("Select login method:");
Console.WriteLine("1. Login using password");
Console.WriteLine("2. Login using device code");
Console.WriteLine("3. Login from saved token");
Console.Write("Enter option (1/2/3): ");
var choice = (Console.ReadLine() ?? string.Empty).Trim();

switch (choice)
{
    case "1":
    {
        Console.Write("Enter your Seedr email/username: ");
        var username = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter your Seedr password: ");
        var password = SeedrIntegrationScenarios.ReadSecret();

        var client = await Seedrcc.SeedrClient.FromPasswordAsync(username, password);
        Console.WriteLine("Logged in with password.");
        ShowToken(client);
        await RunIntegrationMenuAsync(client, "[Password]");
        break;
    }
    case "2":
    {
        var codes = await Seedrcc.SeedrClient.GetDeviceCodeAsync();
        Console.WriteLine("Device code received.");
        Console.WriteLine($"Please open this URL in your browser: {codes.VerificationUrl}");
        Console.WriteLine($"And enter this code: {codes.UserCode}");
        Console.WriteLine("When you have authorized the device, the app will complete the login.");

        // Poll using the interval and expiry provided by the device code response.
        var client = await Seedrcc.SeedrClient.FromDeviceCodeAsync(codes.DeviceCodeValue, timeout: null, intervalSeconds: codes.Interval, timeoutSeconds: codes.ExpiresIn);
        Console.WriteLine("Logged in with device code.");
        ShowToken(client);
        await RunIntegrationMenuAsync(client, "[DeviceCode]");
        break;
    }
    case "3":
    {
        Console.Write("Paste base64 token: ");
        var input = (Console.ReadLine() ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Token cannot be empty.");
            return;
        }

        Seedrcc.Token token;
        try
        {
            token = Seedrcc.Token.FromBase64(input);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Invalid base64 token: " + ex.Message);
            return;
        }

        var sessionClient = Seedrcc.SeedrClient.FromToken(token);
        Console.WriteLine("Created session client from saved token.");
    ShowToken(sessionClient);
        await RunIntegrationMenuAsync(sessionClient, "[SavedToken]");
        break;
    }
    default:
        Console.WriteLine("Invalid option. Please run again and choose 1, 2, or 3.");
        break;
}

Console.WriteLine();
Console.WriteLine("Done.");

static async Task RunIntegrationMenuAsync(Seedrcc.SeedrClient client, string label)
{
    try
    {
        await SeedrIntegrationScenarios.RunAsync(client, label);
    }
    finally
    {
        client.Close();
    }
}

static void ShowToken(Seedrcc.SeedrClient client)
{
    Console.WriteLine("Saved token (Base64):");
    Console.WriteLine(client.Token.ToBase64());
}