using System.ComponentModel;

namespace XL.ZJ.ConnectFour.BL.Models
{
    public class Board
    {
        public Guid Id { get; set; }

        public Guid GameId { get; set; }

        [DisplayName("Height")]
        public int Board_Height { get; set; }

        [DisplayName("Width")]
        public int Board_Width { get; set; }

        [DisplayName("Board State")]
        public string Board_State { get; set; }

        //Get the value of specfic intersection of a row and column on the game board
        public int GetBoardPosition(int row, int column)
        {
            string[] rows = Board_State.Split(',');
            return int.Parse(rows[row][column].ToString());
        }

        //Set the value of a specific position on the gameboard
        public void SetBoardPosition (int row, int column, int value)
        {
            //split the string board into an array
            string[] rows = Board_State.Split(',');

            //character array of game board created 
            char[] rowChars = rows[row].ToCharArray();
            //change that character to a game board value
            rowChars[column] = value.ToString()[0];
            //Turn it back itno a string
            rows[row] = new string(rowChars);
            //Join the value to update to board
            Board_State = string.Join(",", rows);

        }

    }
}
