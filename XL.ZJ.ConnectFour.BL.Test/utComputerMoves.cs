using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XL.ZJ.ConnectFour.PL;
using XL.ZJ.ConnectFour.BL.Models;

namespace XL.ZJ.ConnectFour.BL.Test
{
    [TestClass]
    public class utComputerMoves : utBase<tblMove>
    {

        [TestMethod]
        public async Task ComputerValidMove()
        {
            //Gameboard loaded for player
            var playerManager = new PlayerManager(options, logger);
            var players = await playerManager.LoadAsync();
            Assert.IsTrue(players.Any(), "Players needed in database");

            //New game created
            Game newGame = new Game()
            {
                // Human player
                Player1Id = players.First().Id,
                //Computer Player
                Player2Id = players.First().Id,
                Title = "Connect Four Test Game",
                GameDate = DateTime.Now,
                Player1_Color = "black",
                Player2_Color = "red",
                GameStatus = "In progress",
                isWinner = false,
                CurrentPlayer = 2


            };

            //Save game against computer
            var gameManager = new GameManager(options, logger);
            Guid gameId = await gameManager.InsertAsync(newGame, false);

            //Create a board for the test game
            Board board = new Board()
            {
                GameId = gameId,
                Board_Height = 6,
                Board_Width = 7,
                Board_State = "0000000,0000000,0000000,0000000,0000000,0000000"

            };

            var boardManager = new BoardManager(options, logger);
            await boardManager.InsertAsync(board, false);


            //Prompt computer to make a move
            BoardManager computer = new BoardManager(options, logger);
            Move computerMove = await computer.MakeComputerMoveAsync(gameId);
            Assert.IsNotNull(computerMove);
            Assert.AreEqual(2, computerMove.PlayerTurn);
            Assert.IsTrue(computerMove.Column >= 0 && computerMove.Column < 7);

            //Record the move
            var moveManager = new MoveManager(options, logger);
            var gameMoves = await moveManager.LoadAsync(gameId);
            Assert.IsTrue(gameMoves.Any());

            //Check board for updated move
            Board changedBoard = await boardManager.LoadByGameIdAsync(gameId);
            Assert.IsNotNull(changedBoard);
            
            //Switch turn to human plyer
            Game changedGame = await gameManager.LoadByIdAsync(gameId);
            Assert.AreEqual(0, changedGame.CurrentPlayer);

        }

    }
}
