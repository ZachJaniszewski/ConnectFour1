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
    }
}
