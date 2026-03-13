using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WeightTrack.Domain.Entities;

namespace WeightTrack.Infrastructure.Configurations
{
    public class RepasAlimentConfiguration : IEntityTypeConfiguration<RepasAlimentEntity>
    {
        public void Configure(EntityTypeBuilder<RepasAlimentEntity> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.AlimentId)
                .IsRequired();

            builder.Property(x => x.RepasId)
                .IsRequired();

            builder.HasIndex(x => new { x.AlimentId, x.RepasId })
                .IsUnique();

            builder.HasOne(x => x.Repas)
                .WithMany(x => x.RepasAliments)
                .HasForeignKey(x => x.RepasId)
                .IsRequired();

            builder.HasOne(x => x.Repas)
                .WithMany(x => x.RepasAliments)
                .HasForeignKey(x => x.RepasId)
                .IsRequired();
        }
    }
}
