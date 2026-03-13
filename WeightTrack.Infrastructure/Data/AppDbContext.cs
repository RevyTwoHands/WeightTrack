using Microsoft.EntityFrameworkCore;
using WeightTrack.Domain.Entities;

namespace WeightTrack.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<AlimentEntity> Aliments { get; set; }
        public DbSet<RepasEntity> Repas {  get; set; }
        public DbSet<RepasAlimentEntity> RepasAliments {  get; set; }
        public DbSet<JournalEntity> Journaux { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public AppDbContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "Data", "weighttrack.db");
                optionsBuilder.UseSqlite($"Data Source ={path}");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Récupère les classes IEntityTypeConfiguration du projet
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
