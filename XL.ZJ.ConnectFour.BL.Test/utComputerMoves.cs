namespace XL.ZJ.ConnectFour.BL.Test
{
    [TestClass]
    public class utComputerMoves : utBase<tblMove>
    {
        [TestMethod]
        public async Task ComputerValidMove()
        {
            var boardManager = new BoardManager(options, logger);// Setup test game with board
            Guid gameId = await boardManager.SetupTestGameAsync();
            Move computerMove = await boardManager.MakeComputerMoveAsync(gameId); // Make computer move
            var gameMoves = await new MoveManager(options, logger).LoadAsync(gameId);// Verify move was recorded and board was updated
            Assert.IsTrue(gameMoves.Any());
            Assert.IsNotNull(await boardManager.LoadByGameIdAsync(gameId));
        }
    }
}
