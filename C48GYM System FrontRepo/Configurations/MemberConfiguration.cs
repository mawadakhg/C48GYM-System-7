using C48GYM_System_FrontRepo.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace C48GYM_System_FrontRepo.Configurations
{
    public class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.ToTable("Members", t =>
            {
                t.HasCheckConstraint("CK_Members_Email", "[Email] LIKE '_%@_%._%'");
                t.HasCheckConstraint("CK_Members_Phone", "[Phone] LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
            });

            builder.HasKey(m => m.Id);

            builder.Property(m => m.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(m => m.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100)
                .IsRequired();
            builder.HasIndex(m => m.Email).IsUnique();

            builder.Property(m => m.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11)
                .IsRequired();
            builder.HasIndex(m => m.Phone).IsUnique();

            builder.Property(m => m.Photo)
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.Property(m => m.JoinDate)
                .HasDefaultValueSql("GETDATE()");

            builder.OwnsOne(m => m.Address, a =>
            {
                a.Property(x => x.BuildingNumber).HasColumnName("BuildingNumber");
                a.Property(x => x.Street).HasColumnName("Street").HasColumnType("varchar").HasMaxLength(30);
                a.Property(x => x.City).HasColumnName("City").HasColumnType("varchar").HasMaxLength(30);
            });
        }
    }
}
