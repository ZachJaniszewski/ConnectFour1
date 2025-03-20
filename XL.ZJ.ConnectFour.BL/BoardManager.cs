namespace XL.ZJ.ConnectFour.BL
{
    public class BoardManager : GenericManager<tblBoard>
    {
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
        public async Task<Board> LoadByGameIdAsync (Guid gameId)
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

        // Create a method so computer can make a move 
        public async Task<Move> MakeComputerMoveAsync(Guid gameId)
        {
            try
            {
                //Pull up the game board
                Game game = await new GameManager(options, logger).LoadByIdAsync(gameId);
                Board board = await LoadByGameIdAsync(gameId);


                //Computer chooses a colimn for the move
                int[] tryColumns = new int[] { 3, 2, 4, 1, 5, 0, 6 };
                int selectedColumn = -1;
                int selectedRow = -1;

                //Make sure the column is open
                foreach (int col in tryColumns)
                {

                    for (int row = board.Board_Height - 1; row >= 0; row--)
                    {
                        if (board.GetBoardPosition(row, col) == 0)
                        {
                            selectedColumn = col;
                            selectedRow = row;
                            board.SetBoardPosition(row, col, 2);
                            break;
                        }
                    }

                    //Once column is found- stop the search
                    if (selectedColumn != -1)
                        break;
                }

             
                await UpdateAsync(board, false);

                //Create the computer move and save it
                Move move = new Move
                {
                    GameId = gameId,
                    PlayerId = game.Player2Id,
                    Column = selectedColumn,
                    Row = selectedRow,
                    PlayerTurn = 2
                };

                await new MoveManager(options, logger).InsertAsync(move, false);

                //Push back to the Player after computer move
                game.CurrentPlayer = 1;
                await new GameManager(options, logger).UpdateAsync(game, false);

                return move;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Computer can't make a move");
                throw;
            }
        }

    }

}


   
