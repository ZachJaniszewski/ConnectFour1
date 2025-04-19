using XL.ZJ.ConnectFour.UIConsole;

internal class Program
{
    private static void Main(string[] args)
    {
        // Get hub address
        Console.WriteLine("Enter hub address (or press Enter for default):");
        Console.WriteLine("Default: https://localhost:7120/connectfourhub");
        string hubAddress = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(hubAddress))
        {
            hubAddress = "https://localhost:7120/connectfourhub";
        }

        // Set user name
        Console.WriteLine("Enter your username:");
        string user = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(user))
        {
            user = "TestUser";
        }

        // Initialize SignalR client
        var signalRClient = new ConnectFourSignalRClient(hubAddress);

        string operation = DrawMenu();
        while (operation != "x")
        {
            switch (operation)
            {
                case "c":
                    signalRClient.ConnectToChannel(user);
                    Console.WriteLine("Connected to hub!");
                    break;

                case "s":
                    Console.Write("Enter your message: ");
                    string message = Console.ReadLine();
                    signalRClient.SendMessageToChannel(user, message);
                    break;

                case "g":
                    Console.WriteLine("Testing game creation...");
                    Guid gameId = Guid.NewGuid();
                    string title = $"Test Game {DateTime.Now.ToShortTimeString()}";
                    signalRClient.NotifyGameCreated(gameId, title);
                    Console.WriteLine($"Created game: {title} with ID: {gameId}");
                    break;

                case "p":
                    Console.WriteLine("Testing player move...");
                    Console.Write("Enter game ID (or press Enter for new ID): ");
                    string gameIdStr = Console.ReadLine();
                    Guid moveGameId = string.IsNullOrWhiteSpace(gameIdStr) ? Guid.NewGuid() : Guid.Parse(gameIdStr);

                    Console.Write("Enter row (0-5): ");
                    int row = int.Parse(Console.ReadLine() ?? "0");

                    Console.Write("Enter column (0-6): ");
                    int column = int.Parse(Console.ReadLine() ?? "0");

                    signalRClient.NotifyPlayerMove(moveGameId, row, column, 1);
                    Console.WriteLine($"Player moved to position ({row},{column}) in game {moveGameId}");
                    break;

                case "a":
                    Console.WriteLine("Testing computer move...");
                    Console.Write("Enter game ID (or press Enter for new ID): ");
                    string aiGameIdStr = Console.ReadLine();
                    Guid aiGameId = string.IsNullOrWhiteSpace(aiGameIdStr) ? Guid.NewGuid() : Guid.Parse(aiGameIdStr);

                    Console.Write("Enter row (0-5): ");
                    int aiRow = int.Parse(Console.ReadLine() ?? "0");

                    Console.Write("Enter column (0-6): ");
                    int aiColumn = int.Parse(Console.ReadLine() ?? "0");

                    signalRClient.NotifyComputerMove(aiGameId, aiRow, aiColumn);
                    Console.WriteLine($"Computer moved to position ({aiRow},{aiColumn}) in game {aiGameId}");
                    break;

                case "w":
                    Console.WriteLine("Testing game state change...");
                    Console.Write("Enter game ID (or press Enter for new ID): ");
                    string stateGameIdStr = Console.ReadLine();
                    Guid stateGameId = string.IsNullOrWhiteSpace(stateGameIdStr) ? Guid.NewGuid() : Guid.Parse(stateGameIdStr);

                    Console.Write("Enter status ('Completed', 'Draw'): ");
                    string status = Console.ReadLine() ?? "Completed";

                    Console.Write("Is there a winner? (true/false): ");
                    bool isWinner = bool.Parse(Console.ReadLine() ?? "false");

                    signalRClient.NotifyGameStateChange(stateGameId, status, isWinner);
                    Console.WriteLine($"Game {stateGameId} state changed: {status}, Winner: {isWinner}");
                    break;

                case "x":
                    break;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }

            operation = DrawMenu();
        }

        signalRClient.Stop();
        Console.WriteLine("Disconnected from hub. Press any key to exit.");
        Console.ReadKey();
    }

    private static string DrawMenu()
    {
        Console.WriteLine("\nConnect Four SignalR Test Client");
        Console.WriteLine("==============================");
        Console.WriteLine("Choose an operation:");
        Console.WriteLine("Connect to Channel (c)");
        Console.WriteLine("Send a Message (s)");
        Console.WriteLine("Test Game Creation (g)");
        Console.WriteLine("Test Player Move (p)");
        Console.WriteLine("Test Computer Move (a)");
        Console.WriteLine("Test Game State Change (w)");
        Console.WriteLine("Exit (x)");
        Console.Write("Your choice: ");
        return Console.ReadLine()?.ToLower() ?? "x";
    }
}