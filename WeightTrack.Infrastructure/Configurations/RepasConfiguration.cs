using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WeightTrack.Domain.Entities;

namespace WeightTrack.Infrastructure.Configurations
{
    /// <summary>
    /// Définit la configuration de la table Repas.
    /// </summary>
    public class RepasConfiguration : IEntityTypeConfiguration<RepasEntity>
    {
        public void Configure(EntityTypeBuilder<RepasEntity> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.JournalId)
                .IsRequired();

            builder.Property(x => x.TypeRepas)
                .IsRequired();

            builder.HasIndex(x => new { x.JournalId, x.TypeRepas })
                .IsUnique();

            builder.HasMany(x => x.RepasAliments)
                .WithOne(x => x.Repas)
                .HasForeignKey(x => x.RepasId)
                .IsRequired();
        }
    }
}
