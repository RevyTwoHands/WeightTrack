using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WeightTrack.Domain.Entities;

namespace WeightTrack.Infrastructure.Configurations
{
    public class JournalConfiguration : IEntityTypeConfiguration<JournalEntity>
    {
        public void Configure(EntityTypeBuilder<JournalEntity> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Date)
                .HasColumnType("date")
                .IsRequired();

            builder.HasIndex(x => x.Date)
                .IsUnique();

            builder.HasMany(x => x.Repas)
                .WithOne(x => x.Journal)
                .HasForeignKey(x => x.JournalId)
                .IsRequired();
        }
    }
}
