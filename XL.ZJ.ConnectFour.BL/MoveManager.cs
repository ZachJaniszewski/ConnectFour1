namespace XL.ZJ.ConnectFour.BL
{
    public class MoveManager : GenericManager<tblMove>
    {
        public MoveManager(DbContextOptions<ConnectFourEntities> options, ILogger logger)
            : base(options, logger) { }

        public async Task<Guid> InsertAsync(Move move, bool rollback = false)
        {
            try
            {
                tblMove row = Map<Move, tblMove>(move);
                return await base.InsertAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> UpdateAsync(Move move, bool rollback = false)
        {
            try
            {
                tblMove row = Map<Move, tblMove>(move);
                return await base.UpdateAsync(row, null, rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Move>> LoadAsync(Guid? gameId = null)
        {
            try
            {
                // Create list to store results
                List<Move> moves = new List<Move>();

                // Include Player data in the query
                Expression<Func<tblMove, object>>[] includeProperties = new Expression<Func<tblMove, object>>[1];
                includeProperties[0] = x => x.Player;

                // Filter by game if gameId is provided
                Expression<Func<tblMove, bool>> filter = null;
                if (gameId != null)
                    filter = m => m.GameId == gameId;

                // Get moves from database and map to BL.Model
                (await base.LoadAsync(filter, includeProperties))
                    .ForEach(m =>
                    {
                        Move move = Map<tblMove, Move>(m);
                        move.PlayerName = m.Player.UserName;
                        moves.Add(move);
                    });

                return moves;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
