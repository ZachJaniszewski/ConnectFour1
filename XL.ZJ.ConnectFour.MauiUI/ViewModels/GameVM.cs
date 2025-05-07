using System.ComponentModel;
using System.Windows.Input;
using XL.ZJ.ConnectFour.MauiUI.Models;
using XL.ZJ.ConnectFour.MauiUI.Services;
using XL.ZJ.ConnectFour.BL.Models;
using System.Diagnostics;

namespace XL.ZJ.ConnectFour.MauiUI.ViewModels
{
    public partial class GameVM : INotifyPropertyChanged
    {
        private IGameService _gameService;
        private GameState _currentGameState;
        private bool _isNewGameInProgress;
        private bool _isProcessingMove;
        private bool _isComputerPlayer2;
        private Random _random = new Random();

        public GameState CurrentGameState
        {
            get => _currentGameState;
            set
            {
                _currentGameState = value;
                OnPropertyChanged(nameof(CurrentGameState));
            }
        }

        public bool IsComputerPlayer2
        {
            get => _isComputerPlayer2;
            set
            {
                _isComputerPlayer2 = value;
                OnPropertyChanged(nameof(IsComputerPlayer2));
                OnPropertyChanged(nameof(PlayComputerButtonText));

                // If turning on computer player and it's already player 2's turn
                if (value && CurrentGameState.CurrentPlayer == 2 && !CurrentGameState.GameOver)
                {
                    MakeComputerMove();
                }
            }
        }

        public string PlayComputerButtonText => IsComputerPlayer2 ? "2-Player Mode" : "Play vs Computer";

        public ICommand MakeMoveCommand { get; }
        public ICommand StartNewGameCommand { get; }
        public ICommand ToggleComputerModeCommand { get; }

        public GameVM()
        {
            // Get the service from dependency injection
            _gameService = IPlatformApplication.Current.Services.GetService<IGameService>();
            if (_gameService == null)
            {
                // Create a simple HttpClient as fallback
                HttpClient httpClient = new HttpClient();
                _gameService = new SignalRGameService(httpClient);
                Debug.WriteLine("Created fallback game service with new HttpClient");
            }

            CurrentGameState = new GameState();
            MakeMoveCommand = new Command<int>(MakeMove);
            StartNewGameCommand = new Command(StartNewGame);
            ToggleComputerModeCommand = new Command(ToggleComputerMode);
            IsComputerPlayer2 = false;
            Debug.WriteLine("GameVM initialized");
            InitializeGame();
        }

        private async void InitializeGame()
        {
            Debug.WriteLine("Initializing game...");
            try
            {
                bool success = await _gameService.ConnectToGameAsync();
                if (success)
                {
                    Debug.WriteLine("Successfully connected to game service");
                    _gameService.GameStateUpdated += OnGameStateUpdated;
                }
                else
                {
                    Debug.WriteLine("Failed to connect to game service - using local mode");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in InitializeGame: {ex.Message}");
            }
        }

        private void ToggleComputerMode()
        {
            IsComputerPlayer2 = !IsComputerPlayer2;
            Debug.WriteLine($"Computer player mode toggled: {IsComputerPlayer2}");
            if (IsComputerPlayer2)
            {
                CurrentGameState.GameStatus = "Player 1 (Human) vs Player 2 (Computer)";
                // IsComputerPlayer2 setter will handle making the computer move if needed
            }
            else
            {
                CurrentGameState.GameStatus = "Player 1 (Human) vs Player 2 (Human)";
            }
            OnPropertyChanged(nameof(CurrentGameState));
        }

        private async void MakeMove(int column)
        {
            Debug.WriteLine($"MakeMove called for column {column} by Player {CurrentGameState.CurrentPlayer}");

            // Don't allow moves if game is over or new game is being created or move is being processed
            if (CurrentGameState.GameOver || _isNewGameInProgress || _isProcessingMove)
            {
                Debug.WriteLine("Game is over, new game is in progress, or move is being processed");
                return;
            }

            // In AI mode, only allow Player 1 (human) to make moves
            if (IsComputerPlayer2 && CurrentGameState.CurrentPlayer == 2)
            {
                Debug.WriteLine("It's the computer's turn - human can't make this move");
                return;
            }

            try
            {
                _isProcessingMove = true;

                // Get the current player
                int currentPlayer = CurrentGameState.CurrentPlayer;

                // Make the move for the current player
                bool moveSuccess = CurrentGameState.MakeMove(column, currentPlayer);

                // Update UI binding
                OnPropertyChanged(nameof(CurrentGameState));

                if (!moveSuccess)
                {
                    Debug.WriteLine($"Player {currentPlayer}'s move was invalid");
                    _isProcessingMove = false;
                    return;
                }

                // Check if game is over after player's move
                if (CurrentGameState.GameOver)
                {
                    Debug.WriteLine("Game is over after the move");
                    _isProcessingMove = false;
                    return;
                }

                // Send human player move to server if connected (we'll keep this part)
                if (_gameService != null)
                {
                    await _gameService.MakePlayerMoveAsync(column);
                }

                // If it's now Player 2's turn and we're in computer mode, make computer move automatically after a short delay
                if (IsComputerPlayer2 && CurrentGameState.CurrentPlayer == 2)
                {
                    // Add a short delay so the player can see their move before the computer responds
                    await Task.Delay(100);

                    // Make computer move - the computer move is now fully local and will be executed automatically
                    MakeComputerMove();
                }
                else
                {
                    // Update status message for next player
                    if (CurrentGameState.CurrentPlayer == 1)
                    {
                        CurrentGameState.GameStatus = "Player 1's turn (Red)";
                    }
                    else
                    {
                        CurrentGameState.GameStatus = "Player 2's turn (Yellow)";
                    }
                    OnPropertyChanged(nameof(CurrentGameState));
                    _isProcessingMove = false;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error making move: {ex.Message}");
                _isProcessingMove = false;
            }
        }

        private void MakeComputerMove()
        {
            try
            {
                Debug.WriteLine("Computer making move automatically...");
                // Update status briefly
                CurrentGameState.GameStatus = "Computer is making a move...";
                OnPropertyChanged(nameof(CurrentGameState));

                // Execute local computer move directly
                ExecuteComputerMove();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in computer move: {ex.Message}");
                CurrentGameState.GameStatus = "Error during computer move";
                OnPropertyChanged(nameof(CurrentGameState));
            }
            finally
            {
                _isProcessingMove = false;
            }
        }

        // Method to calculate and execute the computer's move locally
        private void ExecuteComputerMove()
        {
            // Current player (should be 2 for computer)
            int currentPlayer = CurrentGameState.CurrentPlayer;
            int selectedColumn = -1;

            // First check if computer can win in one move
            for (int col = 0; col < 7; col++)
            {
                if (IsValidMove(col) && LeadsToWin(col, currentPlayer))
                {
                    Debug.WriteLine($"Computer found winning move in column {col}");
                    selectedColumn = col;
                    break;
                }
            }

            // If no winning move, check if opponent can win in next move and block
            if (selectedColumn == -1)
            {
                int opponentPlayer = (currentPlayer == 1) ? 2 : 1;
                for (int col = 0; col < 7; col++)
                {
                    if (IsValidMove(col) && LeadsToWin(col, opponentPlayer))
                    {
                        Debug.WriteLine($"Computer blocked opponent's winning move in column {col}");
                        selectedColumn = col;
                        break;
                    }
                }
            }

            // If no critical move, use weighted selection for columns
            if (selectedColumn == -1)
            {
                // Get all valid columns
                List<int> validColumns = new List<int>();
                for (int col = 0; col < 7; col++)
                {
                    if (IsValidMove(col))
                    {
                        validColumns.Add(col);
                    }
                }

                if (validColumns.Count > 0)
                {
                    // Add weight to center columns but keep some randomness
                    Dictionary<int, int> columnWeights = new Dictionary<int, int>
                    {
                        { 0, 1 }, // leftmost column
                        { 1, 2 },
                        { 2, 3 },
                        { 3, 4 }, // center column (gets highest weight)
                        { 4, 3 },
                        { 5, 2 },
                        { 6, 1 } // rightmost column
                    };

                    // Calculate total weight for available columns
                    int totalWeight = 0;
                    foreach (int col in validColumns)
                    {
                        totalWeight += columnWeights[col];
                    }

                    // Random weighted selection
                    int randomWeight = _random.Next(totalWeight) + 1;
                    int weightSum = 0;
                    foreach (int col in validColumns)
                    {
                        weightSum += columnWeights[col];
                        if (randomWeight <= weightSum)
                        {
                            Debug.WriteLine($"Computer chose column {col} with weighted randomness");
                            selectedColumn = col;
                            break;
                        }
                    }

                    // Fallback to a random column if something goes wrong
                    if (selectedColumn == -1)
                    {
                        selectedColumn = validColumns[_random.Next(validColumns.Count)];
                        Debug.WriteLine($"Computer chose random column {selectedColumn}");
                    }
                }
            }

            // Automatically execute the selected move
            if (selectedColumn != -1)
            {
                // Actually make the move in the game state
                CurrentGameState.MakeMove(selectedColumn, currentPlayer);

                // Update the UI to reflect the move
                OnPropertyChanged(nameof(CurrentGameState));

                // Check for game over after computer's move
                if (CurrentGameState.GameOver)
                {
                    Debug.WriteLine("Game is over after computer's move");
                    return;
                }

                // Update status for the next player (should be Player 1 now)
                CurrentGameState.GameStatus = "Player 1's turn (Red)";
                OnPropertyChanged(nameof(CurrentGameState));
            }
            else
            {
                // If we get here, no valid move was found
                Debug.WriteLine("Computer couldn't find a valid move");
                CurrentGameState.GameStatus = "No valid moves available";
                OnPropertyChanged(nameof(CurrentGameState));
            }
        }

        private bool IsValidMove(int column)
        {
            // Check if column is in range and not full
            return column >= 0 && column < 7 && CurrentGameState.Board[0, column] == 0;
        }

        private bool LeadsToWin(int column, int player)
        {
            // Make a copy of the current board
            int[,] boardCopy = new int[6, 7];
            for (int r = 0; r < 6; r++)
            {
                for (int c = 0; c < 7; c++)
                {
                    boardCopy[r, c] = CurrentGameState.Board[r, c];
                }
            }

            // Find where the piece would land
            int row = -1;
            for (int r = 5; r >= 0; r--)
            {
                if (boardCopy[r, column] == 0)
                {
                    row = r;
                    break;
                }
            }

            if (row == -1)
                return false; // Column is full

            // Place the piece
            boardCopy[row, column] = player;

            // Check for horizontal win
            for (int c = 0; c <= 3; c++)
            {
                int count = 0;
                for (int i = 0; i < 4; i++)
                {
                    if (boardCopy[row, c + i] == player)
                        count++;
                }
                if (count == 4)
                    return true;
            }

            // Check for vertical win
            if (row <= 2)
            {
                int count = 0;
                for (int r = row; r < row + 4 && r < 6; r++)
                {
                    if (boardCopy[r, column] == player)
                        count++;
                }
                if (count == 4)
                    return true;
            }

            // Check diagonal (top-left to bottom-right)
            for (int r = 0; r <= 2; r++)
            {
                for (int c = 0; c <= 3; c++)
                {
                    if (boardCopy[r, c] == player &&
                        boardCopy[r + 1, c + 1] == player &&
                        boardCopy[r + 2, c + 2] == player &&
                        boardCopy[r + 3, c + 3] == player)
                    {
                        return true;
                    }
                }
            }

            // Check diagonal (bottom-left to top-right)
            for (int r = 3; r < 6; r++)
            {
                for (int c = 0; c <= 3; c++)
                {
                    if (boardCopy[r, c] == player &&
                        boardCopy[r - 1, c + 1] == player &&
                        boardCopy[r - 2, c + 2] == player &&
                        boardCopy[r - 3, c + 3] == player)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private async void StartNewGame()
        {
            if (_isNewGameInProgress)
            {
                Debug.WriteLine("New game already in progress");
                return;
            }

            _isNewGameInProgress = true;
            Debug.WriteLine("Starting new game...");

            try
            {
                // Reset the current game state immediately
                CurrentGameState.ResetGame();
                CurrentGameState.GameStatus = "Creating new game...";
                OnPropertyChanged(nameof(CurrentGameState));

                // Try to create a new game on server (keeping this for multiplayer mode)
                bool success = await _gameService.StartNewGameAsync();
                if (success)
                {
                    Debug.WriteLine("Successfully created new game");
                    if (IsComputerPlayer2)
                    {
                        CurrentGameState.GameStatus = "Game in progress - Player 1 (Human) vs Player 2 (Computer)";
                    }
                    else
                    {
                        CurrentGameState.GameStatus = "Game in progress - Player 1's turn (Red)";
                    }
                    CurrentGameState.CurrentPlayer = 1; // Player 1 starts
                }
                else
                {
                    Debug.WriteLine("Failed to create new game on server, using local mode");
                    if (IsComputerPlayer2)
                    {
                        CurrentGameState.GameStatus = "Local game - Player 1 (Human) vs Player 2 (Computer)";
                    }
                    else
                    {
                        CurrentGameState.GameStatus = "Local game - Player 1's turn (Red)";
                    }
                    CurrentGameState.CurrentPlayer = 1; // Player 1 starts
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in StartNewGame: {ex.Message}");
                CurrentGameState.GameStatus = "Error starting game";
            }
            finally
            {
                _isNewGameInProgress = false;
            }

            OnPropertyChanged(nameof(CurrentGameState));
        }

        private void OnGameStateUpdated(Game gameState)
        {
            Debug.WriteLine($"Game state updated: {gameState.GameStatus}");
            try
            {
                CurrentGameState.GameId = gameState.Id;
                CurrentGameState.GameStatus = gameState.GameStatus;

                // Update current player based on game state
                if (gameState.CurrentPlayer > 0)
                {
                    CurrentGameState.CurrentPlayer = gameState.CurrentPlayer;
                }

                OnPropertyChanged(nameof(CurrentGameState));
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error updating game state: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}