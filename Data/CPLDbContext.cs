using Microsoft.EntityFrameworkCore;
using SportsLeagueManagementSystem_CPL.Models;

namespace SportsLeagueManagementSystem_CPL.Data
{
    public class CPLDbContext : DbContext
    {
        public CPLDbContext(DbContextOptions<CPLDbContext> options)
            : base(options)
        {

        }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Venue> Venues { get; set; }
        public DbSet<Match> Matches { get; set; }

        public DbSet<TicketBooking> TicketBookings { get; set; }

        public DbSet<MatchEvent> MatchEvents { get; set; }

        public DbSet<FanProfile> FanProfiles { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)

        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Match>()

                .HasOne(m => m.Team1)

                .WithMany()

                .HasForeignKey(m => m.Team1Id)

                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Match>()

                .HasOne(m => m.Team2)

                .WithMany()

                .HasForeignKey(m => m.Team2Id)

                .OnDelete(DeleteBehavior.Restrict);

            // Team-Venue relationship removed: Teams no longer reference Venues

        }

    }
}