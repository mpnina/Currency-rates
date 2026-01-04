namespace Backend.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<ExchangeRate> ExchangeRates { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ExchangeRate>()
                .Property(e => e.AvgRate)
                .HasColumnType("numeric(12,6)");
        }
    }
}
