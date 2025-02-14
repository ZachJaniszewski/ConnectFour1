using Microsoft.EntityFrameworkCore;
using XL.ZJ.ConnectFour.PL.Entities;

namespace XL.ZJ.ConnectFour.PL.Data
{
    public class ConnectFourEntities : DbContext
    {
        Guid[] playerId = new Guid[4];
        Guid[] gameId = new Guid[4];
        Guid[] boardId = new Guid[4];
        Guid[] moveId = new Guid[4];

        public virtual DbSet<tblBoard> tblBoards { get; set; }
        public virtual DbSet<tblMove> tblMoves { get; set; }
        public virtual DbSet<tblGame> tblGames { get; set; }
        public virtual DbSet<tblPlayer> tblPlayers { get; set; }

        public ConnectFourEntities(DbContextOptions<ConnectFourEntities> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
        }

        public ConnectFourEntities()
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            CreatePlayers(modelBuilder);
            CreateGames(modelBuilder);
            CreateBoards(modelBuilder);
            CreateMoves(modelBuilder);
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

                entity.HasOne(e => e.Board)
                      .WithOne(b => b.Game)
                      .HasForeignKey<tblBoard>(b => b.GameId);

                entity.HasOne(e => e.Players)
                      .WithMany(p => p.Games)
                      .HasForeignKey(e => e.Player1Id)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Players)
                      .WithMany(p => p.Games)
                      .HasForeignKey(e => e.Player2Id)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(e => e.Moves)
                      .WithOne(m => m.Game)
                      .HasForeignKey(m => m.GameId);
            });

            List<tblGame> Games = new List<tblGame>
            {
                new tblGame {Id = gameId[0], Player1Id = playerId[0], Player2Id = playerId[1], BoardId = boardId[0], Title = "Game 1", GameDate = DateTime.Now, Player1_Color = "Red", Player2_Color = "Yellow", GameStatus = "Ongoing", isWinner = false},
                new tblGame {Id = gameId[1], Player1Id = playerId[2], Player2Id = playerId[3], BoardId = boardId[1], Title = "Game 2", GameDate = DateTime.Now, Player1_Color = "Red", Player2_Color = "Yellow", GameStatus = "Ongoing", isWinner = false}
            };
            modelBuilder.Entity<tblGame>().HasData(Games);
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
                entity.Property(e => e.playerName).IsRequired().HasMaxLength(50).IsUnicode(false);
                entity.Property(e => e.Password).IsRequired().HasMaxLength(50).IsUnicode(false);

                entity.HasMany(p => p.Moves)
                      .WithOne(m => m.Player)
                      .HasForeignKey(m => m.PlayerId);
            });

            List<tblPlayer> Players = new List<tblPlayer>
            {
                new tblPlayer {Id = playerId[0], playerName = "Xue", Password = GetHash("maple"), Wins = 0, Losses = 0, Draw = 0},
                new tblPlayer {Id = playerId[1], playerName = "Zachary", Password = GetHash("maple"), Wins = 0, Losses = 0, Draw = 0}
            };
            modelBuilder.Entity<tblPlayer>().HasData(Players);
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
                entity.Property(e => e.Column).IsRequired();
                entity.Property(e => e.Row).IsRequired();
                entity.Property(e => e.Player_Turn).IsRequired();

                entity.HasOne(m => m.Games)
                      .WithMany(g => g.Moves)
                      .HasForeignKey(m => m.GameId);

                entity.HasOne(m => m.Player)
                      .WithMany(p => p.Moves)
                      .HasForeignKey(m => m.PlayerId);
            });

            List<tblMove> Moves = new List<tblMove>
            {
                new tblMove {Id = moveId[0], GameId = gameId[0], PlayerId = playerId[0], Column = 3, Row = 5, Player_Turn = 1},
                new tblMove {Id = moveId[1], GameId = gameId[0], PlayerId = playerId[1], Column = 4, Row = 5, Player_Turn = 2}
            };
            modelBuilder.Entity<tblMove>().HasData(Moves);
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
                entity.Property(e => e.Board_Height).IsRequired();
                entity.Property(e => e.Board_Width).IsRequired();
                entity.Property(e => e.Board_State).IsRequired().HasMaxLength(1000).IsUnicode(false);

                // One-to-One relationship with Game
                entity.HasOne(b => b.Game)
                      .WithOne(g => g.Board)
                      .HasForeignKey<tblBoard>(b => b.GameId);
            });

            List<tblBoard> Boards = new List<tblBoard>
            {
                new tblBoard {Id = boardId[0], GameId = gameId[0], Board_Height = 6, Board_Width = 7, Board_State = "?"},
                new tblBoard {Id = boardId[1], GameId = gameId[1], Board_Height = 6, Board_Width = 7, Board_State = "?"}
            };
            modelBuilder.Entity<tblBoard>().HasData(Boards);
        }

        private static string GetHash(string Password)
        {
            using (var hasher = new System.Security.Cryptography.SHA1Managed())
            {
                var hashbytes = System.Text.Encoding.UTF8.GetBytes(Password);
                return Convert.ToBase64String(hasher.ComputeHash(hashbytes));
            }
        }
    }
}