using Microsoft.EntityFrameworkCore;
using Domain.Entities;

namespace Persistence 
{
    public class AppDbContext : DbContext
    {
        public DbSet<RaffleEntity> Raffles { get; set; }
        public DbSet<TicketEntity> Tickets { get; set; }
        public DbSet<ParticipantEntity> Participants { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure Raffle entity
            modelBuilder.Entity<RaffleEntity>(entity =>
            {
                entity.ToTable("raffles");
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Name).IsRequired();
                entity.Property(r => r.StartDate).IsRequired();
                entity.Property(r => r.EndDate).IsRequired();
                entity.Property(r => r.Prize).IsRequired();
                entity.Property(r => r.Status).IsRequired();
            });
            // Configure Ticket entity
            modelBuilder.Entity<TicketEntity>(entity =>
            {
                entity.ToTable("tickets");
                entity.HasKey(t => t.Id);
                entity.Property(t => t.TicketNumber).IsRequired();
                entity.Property(t => t.Status).IsRequired();
                entity.Property(t => t.SectionDate).IsRequired(false);
                entity.Property(t => t.SoldDate).IsRequired(false);
            });
            // Configure Participant entity
            modelBuilder.Entity<ParticipantEntity>(entity =>
            {
                entity.ToTable("participants");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired();
                entity.Property(p => p.LastName).IsRequired();
                entity.Property(p => p.SecondLastName).IsRequired(false);
                entity.Property(p => p.Email).IsRequired(false);
                entity.Property(p => p.Phone).IsRequired(false);
            });
        }
    }
}
