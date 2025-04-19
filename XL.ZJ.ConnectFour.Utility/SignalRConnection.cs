using Microsoft.AspNetCore.SignalR.Client;

namespace XL.ZJ.ConnectFour.Utility
{
    public abstract class SignalRConnection
    {
        private string hubAddress;
        protected HubConnection _connection;
        public string User { get; set; }
        public string Message { get; set; }
        private string owner;

        public SignalRConnection(string hubAddress)
        {
            this.hubAddress = hubAddress;
        }

        public SignalRConnection(string hubAddress, string owner)
        {
            this.hubAddress = hubAddress;
            this.owner = owner;
        }

        public HubConnection HubConnection
        {
            get { return _connection; }
        }

        public void Start()
        {
            _connection = new HubConnectionBuilder()
                .WithUrl(hubAddress)
                .Build();

            // Generic message handler
            _connection.On<string, string>("ReceiveMessage", (s1, s2) => OnSend(s1, s2));

            // Additional event handlers with default implementations
            _connection.On<Guid, string>("GameCreated", (gameId, title) => OnGameCreated(gameId, title));
            _connection.On<Guid, int, int, int>("PlayerMoved", (gameId, row, col, playerTurn) =>
                OnPlayerMoved(gameId, row, col, playerTurn));
            _connection.On<Guid, int, int>("ComputerMoved", (gameId, row, col) =>
                OnComputerMoved(gameId, row, col));
            _connection.On<Guid, string, bool>("GameStateChanged", (gameId, status, isWinner) =>
                OnGameStateChanged(gameId, status, isWinner));

            _connection.StartAsync();
        }

        public abstract void OnSend(string user, string message);

        // Default implementations for game-specific methods
        public virtual void OnGameCreated(Guid gameId, string title)
        {
            Console.WriteLine($"Game Created: {title} (ID: {gameId})");
        }

        public virtual void OnPlayerMoved(Guid gameId, int row, int column, int playerTurn)
        {
            Console.WriteLine($"Player {playerTurn} moved to ({row},{column}) in game {gameId}");
        }

        public virtual void OnComputerMoved(Guid gameId, int row, int column)
        {
            Console.WriteLine($"Computer moved to ({row},{column}) in game {gameId}");
        }

        public virtual void OnGameStateChanged(Guid gameId, string status, bool isWinner)
        {
            Console.WriteLine($"Game {gameId} state changed: {status}, Winner: {isWinner}");
        }

        public void Stop()
        {
            _connection.StopAsync();
        }

        public void ConnectToChannel(string user)
        {
            Start();
            string message = user + " connected...";
            try
            {
                _connection.InvokeAsync("SendMessage", "System", message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        public void SendMessageToChannel(string user, string message)
        {
            try
            {
                _connection.InvokeAsync("SendMessage", user, message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        // NEW METHODS TO ADD - These allow clients to call hub methods
        public void NotifyGameCreated(Guid gameId, string title)
        {
            try
            {
                _connection.InvokeAsync("NotifyGameCreated", gameId, title);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        public void NotifyPlayerMove(Guid gameId, int row, int column, int playerTurn)
        {
            try
            {
                _connection.InvokeAsync("NotifyPlayerMove", gameId, row, column, playerTurn);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        public void NotifyComputerMove(Guid gameId, int row, int column)
        {
            try
            {
                _connection.InvokeAsync("NotifyComputerMove", gameId, row, column);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        public void NotifyGameStateChange(Guid gameId, string status, bool isWinner)
        {
            try
            {
                _connection.InvokeAsync("NotifyGameStateChange", gameId, status, isWinner);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}