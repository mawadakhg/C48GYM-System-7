using C48GYM_System_FrontRepo.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace C48GYM_System_FrontRepo.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable("Sessions", t =>
            {
                t.HasCheckConstraint("CK_Sessions_Capacity", "[Capacity] BETWEEN 1 AND 25");
                t.HasCheckConstraint("CK_Sessions_EndDate", "[EndDate] > [StartDate]");
            });

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Description)
                .HasColumnType("varchar")
                .HasMaxLength(200)
                .IsRequired();

            builder.Ignore(s => s.Status);

            builder.HasOne(s => s.Trainer)
                .WithMany(t => t.Sessions)
                .HasForeignKey(s => s.TrainerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
