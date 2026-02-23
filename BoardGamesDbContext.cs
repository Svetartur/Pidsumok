using Pidsumok.entitiies;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace Pidsumok
{
    public class BoardGamesDbContext : DbContext
    {
        public DbSet<Game> Games { get; set; }
        [cite: 1]
        public DbSet<Member> Members { get; set; }
        public DbSet<Session> Sessions { get; set; }

        private readonly string _connectionString;

        public BoardGamesDbContext()
        {
             var config = new ConfigurationBuilder().AddJsonFile("appconfig.json").Build();
         _connectionString = config.GetConnectionString("DefaultConnection"); 
    }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
             optionsBuilder.UseSqlite(_connectionString); 
    }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Game>(b =>
            {
             b.Property(g => g.Title).IsRequired().HasMaxLength(100);
            b.ToTable(t =>
            {
             t.HasCheckConstraint("CK_MinPlayers", "[MinPlayers] > 0"); 
               t.HasCheckConstraint("CK_MaxPlayers", "[MaxPlayers] > 0"); 
            });
            });

        modelBuilder.Entity<Session>(b =>
            {
             b.HasOne(s => s.Game).WithMany(g => g.Sessions).HasForeignKey(s => s.GameId); 
             b.HasOne(s => s.Member).WithMany(m => m.Sessions).HasForeignKey(s => s.MemberId); 
            });
        }
    }
}
