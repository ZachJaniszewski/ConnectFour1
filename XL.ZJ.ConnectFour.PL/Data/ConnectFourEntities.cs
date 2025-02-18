using Microsoft.EntityFrameworkCore;
using XL.ZJ.ConnectFour.PL.Entities;

namespace XL.ZJ.ConnectFour.PL.Data
{
    public partial class ConnectFourEntities : DbContext
    {
        public ConnectFourEntities() : base()
        {
        }

        public ConnectFourEntities(DbContextOptions<ConnectFourEntities> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=server-101521082-120524460.database.windows.net;Database=bigprojectdb;User ID=120524460db;Password=Test123!");
            }
        }

        Guid[] playerId = new Guid[2];
        Guid[] gameId = new Guid[2];
        Guid[] boardId = new Guid[2];
        Guid[] moveId = new Guid[2];

        public virtual DbSet<tblBoard> tblBoards { get; set; }
        public virtual DbSet<tblGame> tblGames { get; set; }
        public virtual DbSet<tblMove> tblMoves { get; set; }
        public virtual DbSet<tblPlayer> tblPlayers { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            CreatePlayers(modelBuilder);
            CreateGames(modelBuilder);
            CreateBoards(modelBuilder);
            CreateMoves(modelBuilder);
        }

        private void CreatePlayers(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < playerId.Length; i++)
                playerId[i] = Guid.NewGuid();

            modelBuilder.Entity<tblPlayer>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblPlayer_Id");
                entity.ToTable("tblPlayer");
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.UserName).IsRequired().HasMaxLength(50).IsUnicode(false);
                entity.Property(e => e.Password).IsRequired().HasMaxLength(50).IsUnicode(false);

            });

            List<tblPlayer> Players = new List<tblPlayer>
            {
                new tblPlayer {
                    Id = playerId[0],
                    UserName = "Xue",
                    Password = GetHash("maple"),
                    Wins = 0,
                    Losses = 0,
                    Draws = 0},

                new tblPlayer {
                    Id = playerId[1],
                    UserName = "Zachary",
                    Password = GetHash("maple"),
                    Wins = 0,
                    Losses = 0,
                    Draws = 0}
            };
            modelBuilder.Entity<tblPlayer>().HasData(Players);
        }

        private void CreateGames(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < gameId.Length; i++)
                gameId[i] = Guid.NewGuid();

            modelBuilder.Entity<tblGame>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblGame_Id");
                entity.ToTable("tblGame");
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Title).IsRequired().HasMaxLength(50).IsUnicode(false);
                entity.Property(e => e.GameDate).IsRequired().HasMaxLength(50).IsUnicode(false);
                entity.Property(e => e.Player1_Color).IsRequired().HasMaxLength(50).IsUnicode(false);
                entity.Property(e => e.Player2_Color).IsRequired().HasMaxLength(50).IsUnicode(false);
                entity.Property(e => e.GameStatus).IsRequired().HasMaxLength(50).IsUnicode(false);
                entity.Property(e => e.isWinner).IsRequired().HasMaxLength(50).IsUnicode(false);

                entity.HasOne(d => d.Player1)
                      .WithMany()
                      .HasForeignKey(d => d.Player1Id)
                      .OnDelete(DeleteBehavior.NoAction)
                      .HasConstraintName("FK_tblGame_Player1Id");

                entity.HasOne(d => d.Player2)
                      .WithMany()
                      .HasForeignKey(d => d.Player2Id)
                      .OnDelete(DeleteBehavior.NoAction)
                      .HasConstraintName("FK_tblGame_Player2Id");

                entity.HasOne(d => d.Board)
                      .WithOne(p => p.Game)
                      .HasForeignKey<tblGame>(d => d.BoardId)
                      .HasConstraintName("FK_tblGame_BoardId");

            });

            List<tblGame> Games = new List<tblGame>
            {
                new tblGame {
                    Id = gameId[0],
                    Player1Id = playerId[0],
                    Player2Id = playerId[1],
                    BoardId = boardId[0],
                    Title = "Game 1",
                    GameDate = DateTime.Parse("2025-02-10 13:30:00"),
                    Player1_Color = "Red",
                    Player2_Color = "Yellow",
                    GameStatus = "Ongoing",
                    isWinner = false},

                new tblGame {
                    Id = gameId[1],
                    Player1Id = playerId[0],
                    Player2Id = playerId[1],
                    BoardId = boardId[1],
                    Title = "Game 2",
                    GameDate = DateTime.Parse("2025-02-10 15:30:00"),
                    Player1_Color = "Red",
                    Player2_Color = "Yellow",
                    GameStatus = "Ongoing",
                    isWinner = false}
            };
            modelBuilder.Entity<tblGame>().HasData(Games);
        }

        private void CreateBoards(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < boardId.Length; i++)
                boardId[i] = Guid.NewGuid();

            modelBuilder.Entity<tblBoard>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblBoard_Id");
                entity.ToTable("tblBoard");
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Board_State).IsRequired().HasMaxLength(100).IsUnicode(false);

                entity.HasOne(b => b.Game)
                      .WithOne(g => g.Board)
                      .HasForeignKey<tblBoard>(b => b.GameId)
                      .HasConstraintName("FK_tblBoard_GameId");
            });

            List<tblBoard> Boards = new List<tblBoard>
            {
                new tblBoard {
                    Id = boardId[0],
                    GameId = gameId[0],
                    Board_Height = 6,
                    Board_Width = 7,
                    Board_State = "?"},

                new tblBoard {
                    Id = boardId[1],
                    GameId = gameId[1],
                    Board_Height = 6,
                    Board_Width = 7,
                    Board_State = "?"}
            };
            modelBuilder.Entity<tblBoard>().HasData(Boards);
        }

        private void CreateMoves(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < moveId.Length; i++)
                moveId[i] = Guid.NewGuid();

            modelBuilder.Entity<tblMove>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblMove_Id");
                entity.ToTable("tblMove");
                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.HasOne(d => d.Game)
                      .WithMany(p => p.Moves)
                      .HasForeignKey(d => d.GameId)
                      .HasConstraintName("FK_tblMove_GameId");

                entity.HasOne(d => d.Player)
                      .WithMany()
                      .HasForeignKey(d => d.PlayerId)
                      .HasConstraintName("FK_tblMove_PlayerId");

            });

            List<tblMove> Moves = new List<tblMove>
            {
                new tblMove {
                    Id = moveId[0],
                    GameId = gameId[0],
                    PlayerId = playerId[0],
                    Column = 3, Row = 5,
                    Player_Turn = 1},

                new tblMove {
                    Id = moveId[1],
                    GameId = gameId[0],
                    PlayerId = playerId[1],
                    Column = 4, Row = 5,
                    Player_Turn = 2}
            };
            modelBuilder.Entity<tblMove>().HasData(Moves);
        }

        private static string GetHash(string Password)
        {
            using (var hasher = new System.Security.Cryptography.SHA1Managed())
            {
                var hashbytes = System.Text.Encoding.UTF8.GetBytes(Password);
                return Convert.ToBase64String(hasher.ComputeHash(hashbytes));
            }
        }
    };

}
