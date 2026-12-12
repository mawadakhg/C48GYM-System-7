using C48GYM_System_FrontRepo.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace C48GYM_System_FrontRepo.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.ToTable("Plans", t =>
            {
                t.HasCheckConstraint("CK_Plans_DurationDays", "[DurationDays] BETWEEN 1 AND 365");
                t.HasCheckConstraint("CK_Plans_Price", "[Price] > 0");
            });

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50)
                .IsRequired();

            builder.HasIndex(p => p.Name).IsUnique();

            builder.Property(p => p.Description)
                .HasColumnType("varchar")
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(p => p.Price)
                .HasColumnType("decimal(10,2)");

            builder.Property(p => p.IsActive)
                .HasDefaultValue(true);

            builder.HasData(
                new Plan { Id = 1, Name = "Basic Plan", Description = "Full access to the gym floor and locker rooms during open hours.", DurationDays = 30, Price = 500m, IsActive = true },
                new Plan { Id = 2, Name = "Standard Plan", Description = "Gym floor access plus unlimited group classes and one fitness assessment.", DurationDays = 90, Price = 1300m, IsActive = true },
                new Plan { Id = 3, Name = "Premium Plan", Description = "Everything in Standard plus monthly personal training sessions and nutrition guidance.", DurationDays = 180, Price = 2400m, IsActive = true },
                new Plan { Id = 4, Name = "VIP Plan", Description = "All-inclusive year-round access with weekly personal training and priority class booking.", DurationDays = 365, Price = 4000m, IsActive = true });
        }
    }
}
