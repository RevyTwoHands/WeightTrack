using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WeightTrack.Domain.Entities;

namespace WeightTrack.Infrastructure.Configurations
{
    /// <summary>
    /// Définit la configuration de la table Aliment
    /// </summary>
    public class AlimentConfiguration : IEntityTypeConfiguration<AlimentEntity>
    {
        public void Configure(EntityTypeBuilder<AlimentEntity> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Nom)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Marque)
                .HasMaxLength(100);

            builder.HasIndex(x => x.CodeBarre)
                .IsUnique()
                .HasFilter("[CodeBarre] IS NOT NULL");

            builder.HasIndex(x => x.Nom)
                .IsUnique()
                .HasFilter("[CodeBarre] IS NULL");

            builder.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_Aliment_Marque_CodeBarre",
                    "[CodeBarre] IS NOT NULL OR [Marque] IS NULL"
                ));

            builder.HasMany(x => x.RepasAliments)
                .WithOne(x => x.Aliment)
                .HasForeignKey(x => x.AlimentId)
                .IsRequired();            
        }
    }
}
