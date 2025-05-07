using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace XL.ZJ.ConnectFour.MauiUI.Models
{
    public partial class GameState : INotifyPropertyChanged
    {
        private int[,] _board;
        private int _currentPlayer;
        private bool _gameOver;
        private string _gameStatus;
        private Guid _gameId;

        public Guid GameId
        {
            get => _gameId;
            set
            {
                _gameId = value;
                OnPropertyChanged();
            }
        }

        public int[,] Board
        {
            get => _board;
            set
            {
                _board = value;
                OnPropertyChanged();
            }
        }

        public int CurrentPlayer
        {
            get => _currentPlayer;
            set
            {
                _currentPlayer = value;
                OnPropertyChanged();
            }
        }

        public bool GameOver
        {
            get => _gameOver;
            set
            {
                _gameOver = value;
                OnPropertyChanged();
            }
        }

        public string GameStatus
        {
            get => _gameStatus;
            set
            {
                _gameStatus = value;
                OnPropertyChanged();
            }
        }

        public GameState()
        {
            // Initialize a 6x7 Connect Four board
            Board = new int[6, 7];
            CurrentPlayer = 1; // Player 1 starts
            GameOver = false;
            GameStatus = "Click New Game to start";
            GameId = Guid.NewGuid();
        }

        // Method to reset the game state
        public void ResetGame()
        {
            // Create a new 6x7 board filled with zeros
            Board = new int[6, 7];

            // Reset game state
            CurrentPlayer = 1;
            GameOver = false;
            GameStatus = "New game started";
            GameId = Guid.NewGuid();
        }

        // Method to make a move - returns true if move was valid
        public bool MakeMove(int column, int player)
        {
            // Don't allow moves if game is over
            if (GameOver)
            {
                System.Diagnostics.Debug.WriteLine("Game is over, no more moves allowed");
                return false;
            }

            // Validate column is in range
            if (column < 0 || column >= 7)
            {
                System.Diagnostics.Debug.WriteLine($"Invalid column: {column}");
                return false;
            }

            // Check if column is full
            if (Board[0, column] != 0)
            {
                System.Diagnostics.Debug.WriteLine($"Column {column} is full");
                return false;
            }

            // Find the lowest empty row in the column (gravity effect)
            int row = -1;
            for (int r = 5; r >= 0; r--)
            {
                if (Board[r, column] == 0)
                {
                    row = r;
                    break;
                }
            }

            if (row == -1)
            {
                System.Diagnostics.Debug.WriteLine($"No empty space found in column {column}");
                return false;
            }

            // Place the piece
            System.Diagnostics.Debug.WriteLine($"Placing player {player} piece at ({row}, {column})");
            Board[row, column] = player;

            // Check for win
            if (CheckForWin(row, column, player))
            {
                GameOver = true;
                GameStatus = $"Player {player} Wins!";
                System.Diagnostics.Debug.WriteLine($"Player {player} wins!");
            }
            else if (IsBoardFull())
            {
                GameOver = true;
                GameStatus = "Game is a draw!";
                System.Diagnostics.Debug.WriteLine("Game ends in a draw");
            }
            else
            {
                // Switch players
                CurrentPlayer = (player == 1) ? 2 : 1;
                GameStatus = $"Player {CurrentPlayer}'s turn";
                System.Diagnostics.Debug.WriteLine($"Switched to player {CurrentPlayer}");
            }

            // Notify that the board property has changed
            OnPropertyChanged(nameof(Board));

            return true;
        }

        // Check if the board is full (draw condition)
        private bool IsBoardFull()
        {
            for (int col = 0; col < 7; col++)
            {
                if (Board[0, col] == 0)
                    return false;
            }
            return true;
        }

        // Public win condition check for use by other classes
        public bool CheckForWin(int row, int col, int player)
        {
            // Check horizontal
            int count = 0;
            for (int c = 0; c < 7; c++)
            {
                if (Board[row, c] == player)
                {
                    count++;
                    if (count >= 4) return true;
                }
                else
                {
                    count = 0;
                }
            }

            // Check vertical
            count = 0;
            for (int r = 0; r < 6; r++)
            {
                if (Board[r, col] == player)
                {
                    count++;
                    if (count >= 4) return true;
                }
                else
                {
                    count = 0;
                }
            }

            // Check diagonal (top-left to bottom-right)
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 4; c++)
                {
                    if (Board[r, c] == player &&
                        Board[r + 1, c + 1] == player &&
                        Board[r + 2, c + 2] == player &&
                        Board[r + 3, c + 3] == player)
                    {
                        return true;
                    }
                }
            }

            // Check diagonal (bottom-left to top-right)
            for (int r = 3; r < 6; r++)
            {
                for (int c = 0; c < 4; c++)
                {
                    if (Board[r, c] == player &&
                        Board[r - 1, c + 1] == player &&
                        Board[r - 2, c + 2] == player &&
                        Board[r - 3, c + 3] == player)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // Debug method to print the current board state
        public void PrintBoard()
        {
            System.Diagnostics.Debug.WriteLine("Current Board State:");
            for (int r = 0; r < 6; r++)
            {
                string row = "";
                for (int c = 0; c < 7; c++)
                {
                    row += Board[r, c] + " ";
                }
                System.Diagnostics.Debug.WriteLine(row);
            }
        }

        // INotifyPropertyChanged Implementation
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}