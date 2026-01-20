using Microsoft.EntityFrameworkCore;
using ConcertApiJwt.Models;

namespace ConcertApiJwt.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Band> Bands => Set<Band>();
        public DbSet<Location> Locations => Set<Location>();
        public DbSet<Concert> Concerts => Set<Concert>();
        public DbSet<Ticket> Tickets => Set<Ticket>();
    
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Concert>()
                .Property(c => c.TicketPrice)
                .HasColumnType("decimal(18,2)"); // Or change precision if needed
        }
    }
}