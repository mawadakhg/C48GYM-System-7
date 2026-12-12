using C48GYM_System_FrontRepo.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace C48GYM_System_FrontRepo.Configurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.ToTable("Memberships", t =>
            {
                t.HasCheckConstraint("CK_Memberships_EndDate", "[EndDate] > [StartDate]");
            });

            builder.HasKey(m => m.Id);

            builder.Property(m => m.StartDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Ignore(m => m.Status);

            builder.HasOne(m => m.Member)
                .WithMany(m => m.Memberships)
                .HasForeignKey(m => m.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(m => m.Plan)
                .WithMany(p => p.Memberships)
                .HasForeignKey(m => m.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
