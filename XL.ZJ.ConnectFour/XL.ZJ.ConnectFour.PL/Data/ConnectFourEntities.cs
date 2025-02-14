using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using XL.ZJ.ConnectFour.PL.Entities;
using Microsoft.EntityFrameworkCore;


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

        public virtual DbSet<tblBoard> tblBoards { get; set; }
        public virtual DbSet<tblGame> tblGames { get; set; }
        public virtual DbSet<tblMove> tblMoves { get; set; }
        public virtual DbSet<tblPlayer> tblPlayers { get; set; }  

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=server-101521082-120524460.database.windows.net;Database=bigprojectdb;User ID=120524460db;Password=Test123!; Connect Timeout=30;Encrypt=True; Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<tblBoard>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("tblBoard");
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Board_State).IsUnicode(false);
            });

            modelBuilder.Entity<tblGame>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("tblGame");
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Player1Id);
                entity.Property(e => e.Player2Id);
                entity.Property(e => e.Title)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.Player1_Color)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Player2_Color)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.GameStatus)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<tblMove>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("tblMove");
                entity.Property(e => e.Id).ValueGeneratedNever();
            });

            modelBuilder.Entity<tblPlayer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("tblPlayer");
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Draw);
                entity.Property(e => e.UserName)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Password)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });
        }
    }
}