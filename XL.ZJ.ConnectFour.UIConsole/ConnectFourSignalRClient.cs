using XL.ZJ.ConnectFour.Utility;

namespace XL.ZJ.ConnectFour.UIConsole
{
    public class ConnectFourSignalRClient : SignalRConnection
    {
        public ConnectFourSignalRClient(string hubAddress) : base(hubAddress)
        {
        }

        public ConnectFourSignalRClient(string hubAddress, string owner) : base(hubAddress, owner)
        {
        }

        public override void OnSend(string user, string message)
        {
            // Do UI stuff
            Console.WriteLine($"{user}: {message}");
            User = user;
            Message = message;
        }

        // Override base methods with more specific implementations if needed
        public override void OnGameCreated(Guid gameId, string title)
        {
            base.OnGameCreated(gameId, title);
        }

        public override void OnPlayerMoved(Guid gameId, int row, int column, int playerTurn)
        {
            base.OnPlayerMoved(gameId, row, column, playerTurn);
        }

        public override void OnComputerMoved(Guid gameId, int row, int column)
        {
            base.OnComputerMoved(gameId, row, column);
        }

        public override void OnGameStateChanged(Guid gameId, string status, bool isWinner)
        {
            base.OnGameStateChanged(gameId, status, isWinner);
        }
    }
}