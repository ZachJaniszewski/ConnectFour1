namespace XL.ZJ.ConnectFour.BL
{
    public class GameManager : GenericManager<tblGame>
    {
        public GameManager(DbContextOptions<ConnectFourEntities> options, ILogger logger)
            : base(options, logger) { }

        public async Task<Guid> InsertAsync(Game game, bool rollback = false)
        {
            try
            {
                tblGame row = Map<Game, tblGame>(game);
                return await base.InsertAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> UpdateAsync(Game game, bool rollback = false)
        {
            try
            {
                tblGame row = Map<Game, tblGame>(game);
                return await base.UpdateAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Game>> LoadAsync(Guid? playerId = null)
        {
            try
            {
                // Create list to store results
                List<Game> games = new List<Game>();

                // Include Player1, Player2, and Moves data in the query
                Expression<Func<tblGame, object>>[] includeProperties = new Expression<Func<tblGame, object>>[3];
                includeProperties[0] = x => x.Player1;
                includeProperties[1] = x => x.Player2;
                includeProperties[2] = x => x.Moves;

                // Filter by player if playerId is provided
                Expression<Func<tblGame, bool>> filter = null;
                if (playerId != null)
                    filter = g => g.Player1Id == playerId || g.Player2Id == playerId;

                // Get games from database and map to BL.Models
                (await base.LoadAsync(filter, includeProperties))
                    .ForEach(g =>
                    {
                        Game game = Map<tblGame, Game>(g);
                        game.Player1Name = g.Player1.UserName;
                        game.Player2Name = g.Player2.UserName;
                        games.Add(game);
                    });

                return games;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Game> LoadByIdAsync(Guid id)
        {
            try
            {
                // Include Player1, Player2, and Moves data in the query
                Expression<Func<tblGame, object>>[] includeProperties = new Expression<Func<tblGame, object>>[3];
                includeProperties[0] = x => x.Player1;
                includeProperties[1] = x => x.Player2;
                includeProperties[2] = x => x.Moves;

                // Get the game with the specified ID
                List<tblGame> rows = await base.LoadAsync(e => e.Id == id, includeProperties);

                if (rows.Count > 0)
                {
                    // Map to BL.Model and set player names
                    Game game = Map<tblGame, Game>(rows[0]);
                    game.Player1Name = rows[0].Player1.UserName;
                    game.Player2Name = rows[0].Player2.UserName;
                    return game;
                }
                else
                {
                    throw new Exception("No row");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        
    }
}
