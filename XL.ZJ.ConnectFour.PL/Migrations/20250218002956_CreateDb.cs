using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace XL.ZJ.ConnectFour.PL.Migrations
{
    /// <inheritdoc />
    public partial class CreateDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblPlayer",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Wins = table.Column<int>(type: "int", nullable: false),
                    Losses = table.Column<int>(type: "int", nullable: false),
                    Draws = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPlayer_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblGame",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Player1Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Player2Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BoardId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    GameDate = table.Column<DateTime>(type: "datetime2", unicode: false, maxLength: 50, nullable: false),
                    Player1_Color = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Player2_Color = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    GameStatus = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    isWinner = table.Column<bool>(type: "bit", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblGame_Id", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblGame_Player1Id",
                        column: x => x.Player1Id,
                        principalTable: "tblPlayer",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblGame_Player2Id",
                        column: x => x.Player2Id,
                        principalTable: "tblPlayer",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "tblBoard",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GameId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Board_Height = table.Column<int>(type: "int", nullable: false),
                    Board_Width = table.Column<int>(type: "int", nullable: false),
                    Board_State = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBoard_Id", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblBoard_GameId",
                        column: x => x.GameId,
                        principalTable: "tblGame",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblMove",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GameId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlayerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Column = table.Column<int>(type: "int", nullable: false),
                    Row = table.Column<int>(type: "int", nullable: false),
                    Player_Turn = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblMove_Id", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblMove_GameId",
                        column: x => x.GameId,
                        principalTable: "tblGame",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblMove_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "tblPlayer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "tblPlayer",
                columns: new[] { "Id", "Draws", "Losses", "Password", "UserName", "Wins" },
                values: new object[,]
                {
                    { new Guid("ae6e3458-1738-4b5a-974d-5b9391a736bc"), 0, 0, "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "Xue", 0 },
                    { new Guid("eca3ca96-52cf-4799-abc8-31d6dbd2686b"), 0, 0, "pYfdnNb8sO0FgS4H0MRSwLGOIME=", "Zachary", 0 }
                });

            migrationBuilder.InsertData(
                table: "tblGame",
                columns: new[] { "Id", "BoardId", "GameDate", "GameStatus", "Player1Id", "Player1_Color", "Player2Id", "Player2_Color", "Title", "isWinner" },
                values: new object[,]
                {
                    { new Guid("a7c281c2-d231-42e1-8cfc-c106695a7396"), new Guid("0821cd82-d2df-4ad2-86a1-17d2c1626839"), new DateTime(2025, 2, 10, 15, 30, 0, 0, DateTimeKind.Unspecified), "Ongoing", new Guid("ae6e3458-1738-4b5a-974d-5b9391a736bc"), "Red", new Guid("eca3ca96-52cf-4799-abc8-31d6dbd2686b"), "Yellow", "Game 2", false },
                    { new Guid("f4806e9a-db7d-48b1-a1b4-613670080cd3"), new Guid("b2dfefdd-792a-46d9-86b3-4bb9cfc3c613"), new DateTime(2025, 2, 10, 13, 30, 0, 0, DateTimeKind.Unspecified), "Ongoing", new Guid("ae6e3458-1738-4b5a-974d-5b9391a736bc"), "Red", new Guid("eca3ca96-52cf-4799-abc8-31d6dbd2686b"), "Yellow", "Game 1", false }
                });

            migrationBuilder.InsertData(
                table: "tblBoard",
                columns: new[] { "Id", "Board_Height", "Board_State", "Board_Width", "GameId" },
                values: new object[,]
                {
                    { new Guid("4a175a86-035a-4c18-83cc-1597fc7e296f"), 6, "?", 7, new Guid("f4806e9a-db7d-48b1-a1b4-613670080cd3") },
                    { new Guid("581fc001-ca40-4030-a3bb-745cb72257b5"), 6, "?", 7, new Guid("a7c281c2-d231-42e1-8cfc-c106695a7396") }
                });

            migrationBuilder.InsertData(
                table: "tblMove",
                columns: new[] { "Id", "Column", "GameId", "PlayerId", "Player_Turn", "Row" },
                values: new object[,]
                {
                    { new Guid("39b490cf-7a97-4c1e-b1e3-ece22daf400b"), 4, new Guid("f4806e9a-db7d-48b1-a1b4-613670080cd3"), new Guid("eca3ca96-52cf-4799-abc8-31d6dbd2686b"), 2, 5 },
                    { new Guid("c5fe0295-a55f-4947-b335-2d353cde5a65"), 3, new Guid("f4806e9a-db7d-48b1-a1b4-613670080cd3"), new Guid("ae6e3458-1738-4b5a-974d-5b9391a736bc"), 1, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblBoard_GameId",
                table: "tblBoard",
                column: "GameId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblGame_Player1Id",
                table: "tblGame",
                column: "Player1Id");

            migrationBuilder.CreateIndex(
                name: "IX_tblGame_Player2Id",
                table: "tblGame",
                column: "Player2Id");

            migrationBuilder.CreateIndex(
                name: "IX_tblMove_GameId",
                table: "tblMove",
                column: "GameId");

            migrationBuilder.CreateIndex(
                name: "IX_tblMove_PlayerId",
                table: "tblMove",
                column: "PlayerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblBoard");

            migrationBuilder.DropTable(
                name: "tblMove");

            migrationBuilder.DropTable(
                name: "tblGame");

            migrationBuilder.DropTable(
                name: "tblPlayer");
        }
    }
}
