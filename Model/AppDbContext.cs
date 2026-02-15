using Microsoft.EntityFrameworkCore;

namespace LogsResearch.Model
{
    public class AppDbContext : DbContext
    {
        public DbSet<LogEntry> LogEntries { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
