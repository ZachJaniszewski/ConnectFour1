using Microsoft.AspNetCore.SignalR.Client;
using System.Net.Http.Json;
using XL.ZJ.ConnectFour.BL.Models;

namespace XL.ZJ.ConnectFour.MauiUI.Services
{
    public class SignalRGameService : IGameService
    {
        private HubConnection _hubConnection;
        private readonly HttpClient _httpClient;
        private Game _currentGame;

        public event Action<Game> GameStateUpdated;

        public SignalRGameService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _currentGame = new Game
            {
                Id = Guid.NewGuid(),
                Title = "Connect Four Game",
                GameStatus = "Not Started"
            };

            // Make sure the base address is set
            if (_httpClient.BaseAddress == null)
            {
                _httpClient.BaseAddress = new Uri("https://localhost:7120/");
                System.Diagnostics.Debug.WriteLine($"Set base address to: https://localhost:7120/");
            }
        }

        public async Task<bool> ConnectToGameAsync()
        {
            try
            {
                string hubUrl = "https://localhost:7120/connectfourhub";
                System.Diagnostics.Debug.WriteLine($"Connecting to SignalR hub at: {hubUrl}");

                _hubConnection = new HubConnectionBuilder()
                    .WithUrl(hubUrl)
                    .WithAutomaticReconnect()
                    .Build();

                // Register the event handlers
                _hubConnection.On<Guid, int, int, int>("PlayerMoved", HandlePlayerMove);
                _hubConnection.On<Guid, int, int>("ComputerMoved", HandleComputerMove);
                _hubConnection.On<Guid, string, bool>("GameStateChanged", HandleGameStateChange);

                await _hubConnection.StartAsync();
                System.Diagnostics.Debug.WriteLine("Successfully connected to SignalR hub");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SignalR connection error: {ex.Message}");
                return false;
            }
        }

        private void HandlePlayerMove(Guid gameId, int row, int column, int playerTurn)
        {
            System.Diagnostics.Debug.WriteLine($"Player {playerTurn} moved to position ({row},{column}) in game {gameId}");

            _currentGame.Id = gameId;
            _currentGame.CurrentPlayer = playerTurn == 1 ? 2 : 1; // Switch to the other player's turn

            InvokeGameStateUpdated();
        }

        private void HandleComputerMove(Guid gameId, int row, int column)
        {
            System.Diagnostics.Debug.WriteLine($"Computer moved to position ({row},{column}) in game {gameId}");

            _currentGame.Id = gameId;
            _currentGame.CurrentPlayer = 1; // Back to player 1's turn after computer move

            InvokeGameStateUpdated();
        }

        private void HandleGameStateChange(Guid gameId, string status, bool isWinner)
        {
            System.Diagnostics.Debug.WriteLine($"Game state changed: {status}, Winner: {isWinner} for game {gameId}");

            _currentGame.Id = gameId;
            _currentGame.GameStatus = status;
            _currentGame.isWinner = isWinner;

            InvokeGameStateUpdated();
        }

        private void InvokeGameStateUpdated()
        {
            GameStateUpdated?.Invoke(_currentGame);
        }

        public async Task<bool> MakePlayerMoveAsync(int column)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Making move in column {column} for game {_currentGame.Id}");

                // Create the move object
                var move = new Move
                {
                    GameId = _currentGame.Id,
                    Column = column,
                    PlayerTurn = _currentGame.CurrentPlayer
                };

                // Send the move to the API
                var response = await _httpClient.PostAsJsonAsync("api/Move", move);

                if (response.IsSuccessStatusCode)
                {
                    System.Diagnostics.Debug.WriteLine("Move successfully sent to server");
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"Error sending move: {response.StatusCode}, {errorContent}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error making move: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> MakeComputerMoveAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Requesting computer move for game {_currentGame.Id}");

                // Call the API to make a computer move
                var response = await _httpClient.PostAsync($"api/Board/ComputerMove/{_currentGame.Id}", null);

                if (response.IsSuccessStatusCode)
                {
                    System.Diagnostics.Debug.WriteLine("Computer move successfully requested");
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"Error requesting computer move: {response.StatusCode}, {errorContent}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error requesting computer move: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> StartNewGameAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("Starting a new game");

                // Create a new game model
                var game = new Game
                {
                    Title = $"Connect Four Game - {DateTime.Now:g}",
                    GameDate = DateTime.Now,
                    GameStatus = "In Progress",
                    Player1Id = Guid.NewGuid(), 
                    Player2Id = Guid.NewGuid(), 
                    Player1_Color = "Red",
                    Player2_Color = "Yellow",
                    CurrentPlayer = 1 // Human starts
                };

                // Send the request to create a new game
                var response = await _httpClient.PostAsJsonAsync("api/Game", game);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"Game created successfully: {responseContent}");

                    try
                    {
                        // Try to parse the response to get the game ID
                        var result = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(responseContent);
                        if (result != null && result.TryGetValue("id", out string gameId))
                        {
                            game.Id = Guid.Parse(gameId);
                            System.Diagnostics.Debug.WriteLine($"Game created with ID: {gameId}");

                            // Create a board for this game
                            var board = new Board
                            {
                                GameId = game.Id,
                                Board_Height = 6,
                                Board_Width = 7,
                                Board_State = "0000000,0000000,0000000,0000000,0000000,0000000"
                            };

                            await _httpClient.PostAsJsonAsync("api/Board", board);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error processing game ID: {ex.Message}");
                    }

                    _currentGame = game;
                    InvokeGameStateUpdated();
                    return true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"Error creating game: {response.StatusCode}, {errorContent}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error starting new game: {ex.Message}");
                return false;
            }
        }
    }
}