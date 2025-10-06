using Microsoft.EntityFrameworkCore;
using CTOPSlogger.Data;

namespace CTOPSlogger.Persistence
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<OpsLog> OpsLogs { get; set; }
        public DbSet<TicketEvent> TicketEvents { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().Property(p => p.Role).HasConversion<string>().HasMaxLength(32);
            modelBuilder.Entity<Ticket>().Property(p => p.Status).HasConversion<string>().HasMaxLength(32);
            modelBuilder.Entity<OpsLog>().Property(p => p.Status).HasConversion<string>().HasMaxLength(32);
            modelBuilder.Entity<Ticket>().HasIndex(t => t.TicketNumber).IsUnique();
            modelBuilder.Entity<Ticket>().Property(t => t.RowVersion).IsRowVersion();
            modelBuilder.Entity<OpsLog>().Property(t => t.RowVersion).IsRowVersion();
        }
    }
}
