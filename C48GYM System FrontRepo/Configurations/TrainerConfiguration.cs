using C48GYM_System_FrontRepo.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace C48GYM_System_FrontRepo.Configurations
{
    public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.ToTable("Trainers", t =>
            {
                t.HasCheckConstraint("CK_Trainers_Email", "[Email] LIKE '_%@_%._%'");
                t.HasCheckConstraint("CK_Trainers_Phone", "[Phone] LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
            });

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(t => t.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100)
                .IsRequired();
            builder.HasIndex(t => t.Email).IsUnique();

            builder.Property(t => t.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11)
                .IsRequired();
            builder.HasIndex(t => t.Phone).IsUnique();

            builder.Property(t => t.Photo)
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.Property(t => t.HireDate)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
