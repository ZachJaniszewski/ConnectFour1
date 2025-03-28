namespace XL.ZJ.ConnectFour.BL
{
    public class BoardManager : GenericManager<tblBoard>
    {
        private const int EMPTY = 0;
        private const int HUMAN = 1;
        private const int COMPUTER = 2;

        public BoardManager(DbContextOptions<ConnectFourEntities> options, ILogger logger)
            : base(options, logger) { }

        public async Task<Guid> InsertAsync(Board board, bool rollback = false)
        {
            try
            {
                tblBoard row = Map<Board, tblBoard>(board);
                return await base.InsertAsync(row,
                                              e => e.GameId == board.GameId,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> UpdateAsync(Board board, bool rollback = false)
        {
            try
            {
                tblBoard row = Map<Board, tblBoard>(board);
                return await base.UpdateAsync(row,
                                              e => e.GameId == board.GameId,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Board>> LoadAsync()
        {
            try
            {
                List<Board> rows = new List<Board>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblBoard, Board>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

        //Load board specifc board for a game
        public async Task<Board> LoadByGameIdAsync(Guid gameId)
        {
            try
            {
                // Initialize the database
                using (ConnectFourEntities dc = new ConnectFourEntities(options))
                {
                    //Find the game board with the needed Id
                    tblBoard row = await dc.tblBoards.FirstOrDefaultAsync(b => b.GameId == gameId);

                    //Make sure the correct board is found
                    if (row != null)
                        return Map<tblBoard, Board>(row);

                    //Return null if no board found
                    return null;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Game board could not load");
                throw;
            }
        }

        // Get the next computer move and return the updated board state
        public async Task<Board> GetComputerMoveAsync(Guid gameId)
        {
            try
            {
                // Pull up the game board
                Game game = await new GameManager(options, logger).LoadByIdAsync(gameId);
                Board board = await LoadByGameIdAsync(gameId);

                if (board == null || game == null)
                    throw new Exception("Game or board not found");

                // find a winning move for computer
                int winningColumn = FindWinningMove(board, COMPUTER);
                if (winningColumn != -1)
                {
                    MakeMoveInColumn(board, winningColumn, COMPUTER);
                    return board;
                }

                // Block human's winning move
                int blockingColumn = FindWinningMove(board, HUMAN);
                if (blockingColumn != -1)
                {
                    MakeMoveInColumn(board, blockingColumn, COMPUTER);
                    return board;
                }

                // Find the best strategic move
                int bestColumn = FindBestStrategicMove(board, COMPUTER);
                if (bestColumn != -1)
                {
                    MakeMoveInColumn(board, bestColumn, COMPUTER);
                    return board;
                }

                // Fall back to the center preference if nothing else works
                int[] preferredColumns = new int[] { 3, 2, 4, 1, 5, 0, 6 };
                foreach (int col in preferredColumns)
                {
                    if (IsColumnValid(board, col))
                    {
                        MakeMoveInColumn(board, col, COMPUTER);
                        return board;
                    }
                }

                // If we get here, no valid move was found
                throw new Exception("No valid moves available");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Computer can't decide on a move");
                throw;
            }
        }

        // Find if there's a winning move for the specified player
        private int FindWinningMove(Board board, int player)
        {
            // Try each column
            for (int col = 0; col < board.Board_Width; col++)
            {
                if (!IsColumnValid(board, col)) continue;

                // Find the row where the piece would land
                int row = GetLandingRow(board, col);
                if (row == -1) continue;

                // Temporarily place piece
                board.SetBoardPosition(row, col, player);

                // Check if this creates a win
                bool isWinning = CheckForWin(board, row, col, player);

                // Remove the piece
                board.SetBoardPosition(row, col, EMPTY);

                if (isWinning)
                {
                    return col;
                }
            }

            return -1; // No winning 
        }

        // Check if placing a piece in this column creates a win
        private bool CheckForWin(Board board, int row, int col, int player)
        {
            // Define the four directions to check
            (int rowDelta, int colDelta)[] directions = new[]
            {
                (0, 1),  // horizontal
                (1, 0),  // vertical
                (1, 1),  // diagonal down-right
                (-1, 1)  // diagonal up-right
            };

            // Check each direction
            foreach (var (rowDelta, colDelta) in directions)
            {
                int count = 0;

                // Check 7 positions (3 before, position itself, 3 after)
                for (int i = -3; i <= 3; i++)
                {
                    int r = row + (i * rowDelta);
                    int c = col + (i * colDelta);

                    // Skip if outside the board
                    if (r < 0 || r >= board.Board_Height || c < 0 || c >= board.Board_Width)
                    {
                        count = 0;
                        continue;
                    }

                    if (board.GetBoardPosition(r, c) == player)
                    {
                        count++;
                        if (count >= 4) return true;
                    }
                    else
                    {
                        count = 0;
                    }
                }
            }

            return false;
        }

        // Find the best strategic move based on potential connections
        private int FindBestStrategicMove(Board board, int player)
        {
            int[] columnScores = new int[board.Board_Width];

            // Evaluate each possible move
            for (int col = 0; col < board.Board_Width; col++)
            {
                if (!IsColumnValid(board, col)) continue;

                int row = GetLandingRow(board, col);
                if (row == -1) continue;

                // Place the piece temporarily
                board.SetBoardPosition(row, col, player);

                // Score this position
                columnScores[col] = EvaluatePosition(board, row, col, player);

                // Remove the piece
                board.SetBoardPosition(row, col, EMPTY);
            }

            // Find column with highest score
            int bestScore = -1;
            int bestColumn = -1;

            for (int col = 0; col < columnScores.Length; col++)
            {
                if (IsColumnValid(board, col) && columnScores[col] > bestScore)
                {
                    bestScore = columnScores[col];
                    bestColumn = col;
                }
            }

            return bestColumn;
        }

        // Evaluate how good a position is for building toward a win
        private int EvaluatePosition(Board board, int row, int col, int player)
        {
            int score = 0;

            // Define the four directions to check
            (int rowDelta, int colDelta)[] directions = new[]
            {
                (0, 1),  // horizontal
                (1, 0),  // vertical
                (1, 1),  // diagonal down-right
                (-1, 1)  // diagonal up-right
            };

            // Check each direction
            foreach (var (rowDelta, colDelta) in directions)
            {
                // Count how many of our pieces are in each direction
                int consecutiveCount = 0;
                int openEnds = 0;

                // Check in both directions along this line
                for (int direction = -1; direction <= 1; direction += 2)
                {
                    if (direction == -1)
                    {
                        // Reset for backward check
                        consecutiveCount = 0;
                        openEnds = 0;
                    }

                    // Check up to 3 spaces away
                    for (int distance = 1; distance <= 3; distance++)
                    {
                        int r = row + (direction * distance * rowDelta);
                        int c = col + (direction * distance * colDelta);

                        // Stop if we're off the board
                        if (r < 0 || r >= board.Board_Height || c < 0 || c >= board.Board_Width)
                            break;

                        int cell = board.GetBoardPosition(r, c);
                        if (cell == player)
                        {
                            consecutiveCount++;
                        }
                        else if (cell == EMPTY)
                        {
                            // Check if this empty space is playable (has support below it or is bottom row)
                            bool isPlayable = (r == board.Board_Height - 1) ||
                                            (board.GetBoardPosition(r + 1, c) != EMPTY);

                            if (isPlayable)
                            {
                                openEnds++;
                                break;
                            }
                            else
                            {
                                // Empty but not playable yet
                                break;
                            }
                        }
                        else
                        {
                            // Opponent's piece
                            break;
                        }
                    }
                }

                // Score based on consecutive pieces and open ends
                // More consecutive pieces and more open ends are better
                if (consecutiveCount >= 2 && openEnds > 0)
                {
                    score += consecutiveCount * openEnds * 10;
                }
                else if (consecutiveCount > 0 && openEnds > 0)
                {
                    score += consecutiveCount * openEnds * 5;
                }
                else if (openEnds > 0)
                {
                    score += openEnds;
                }
            }

            // Prefer center columns slightly
            int distanceFromCenter = Math.Abs(col - (board.Board_Width / 2));
            score += (board.Board_Width / 2) - distanceFromCenter;

            return score;
        }

        // Check if a column is valid for placing a piece
        private bool IsColumnValid(Board board, int col)
        {
            // Check if column is within bounds
            if (col < 0 || col >= board.Board_Width)
                return false;

            // Check if column has an empty spot
            return board.GetBoardPosition(0, col) == 0;
        }

        // Get the row where a piece would land in a column
        private int GetLandingRow(Board board, int col)
        {
            for (int row = board.Board_Height - 1; row >= 0; row--)
            {
                if (board.GetBoardPosition(row, col) == 0)
                {
                    return row;
                }
            }
            return -1; // Column is full
        }

        // Make a move in the specified column
        private void MakeMoveInColumn(Board board, int col, int player)
        {
            int row = GetLandingRow(board, col);
            if (row != -1)
            {
                board.SetBoardPosition(row, col, player);
            }
        }

        // Execute the computer move by updating the board and creating a move record
        public async Task<Move> MakeComputerMoveAsync(Guid gameId)
        {
            try
            {
                //Pull up the game and original board
                Game game = await new GameManager(options, logger).LoadByIdAsync(gameId);
                Board originalBoard = await LoadByGameIdAsync(gameId);

                if (originalBoard == null || game == null)
                    throw new Exception("Game or board not found");

                // Get the updated board with computer's move
                Board updatedBoard = await GetComputerMoveAsync(gameId);

                // Find which position changed to determine the move
                int selectedRow = -1;
                int selectedColumn = -1;

                for (int row = 0; row < updatedBoard.Board_Height; row++)
                {
                    for (int col = 0; col < updatedBoard.Board_Width; col++)
                    {
                        if (originalBoard.GetBoardPosition(row, col) == 0 &&
                            updatedBoard.GetBoardPosition(row, col) == COMPUTER)
                        {
                            selectedRow = row;
                            selectedColumn = col;
                            break;
                        }
                    }
                    if (selectedRow != -1) break;
                }

                // Update the board state in database
                await UpdateAsync(updatedBoard, false);

                //Create the computer move and save it
                Move move = new Move
                {
                    GameId = gameId,
                    PlayerId = game.Player2Id,
                    Column = selectedColumn,
                    Row = selectedRow,
                    PlayerTurn = COMPUTER
                };

                await new MoveManager(options, logger).InsertAsync(move, false);

                //Push back to the Player after computer move
                game.CurrentPlayer = HUMAN;
                await new GameManager(options, logger).UpdateAsync(game, false);

                return move;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Computer can't make a move");
                throw;
            }
        }

        public async Task<Guid> SetupTestGameAsync()
        {
            try
            {
                // Get players
                var playerManager = new PlayerManager(options, logger);
                var players = await playerManager.LoadAsync();
                if (!players.Any())
                    throw new Exception("No players found in database");

                // Create game with computer as current player
                Game newGame = new Game()
                {
                    Player1Id = players.First().Id,
                    Player2Id = players.First().Id,
                    Title = "Connect Four Test Game",
                    GameDate = DateTime.Now,
                    Player1_Color = "black",
                    Player2_Color = "red",
                    GameStatus = "In progress",
                    isWinner = false,
                    CurrentPlayer = 2
                };

                // Save game
                var gameManager = new GameManager(options, logger);
                Guid gameId = await gameManager.InsertAsync(newGame, false);

                // Create empty board
                Board board = new Board()
                {
                    GameId = gameId,
                    Board_Height = 6,
                    Board_Width = 7,
                    Board_State = "0000000,0000000,0000000,0000000,0000000,0000000"
                };
                await InsertAsync(board, false);

                return gameId;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to setup test game");
                throw;
            }
        }
    }
}