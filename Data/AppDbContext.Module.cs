using HemCongratulations.Models.Congratulations;
using Microsoft.EntityFrameworkCore;

namespace HemCongratulations.Data
{
    public partial class AppDbContext
    {
        public DbSet<CongratulationContact> CongratulationContacts => Set<CongratulationContact>();
        public DbSet<CongratulationWish> CongratulationWishes => Set<CongratulationWish>();

        partial void ModuleModel(ModelBuilder b)
        {
            b.Entity<CongratulationContact>(e =>
            {
                e.Property(x => x.CreatedAt).HasColumnType("timestamp without time zone").HasDefaultValueSql("now()");
                e.Property(x => x.UpdatedAt).HasColumnType("timestamp without time zone");
                e.HasIndex(x => new { x.OccasionMonth, x.OccasionDay }).HasDatabaseName("ix_congratulation_contacts_month_day").HasFilter("is_active");
                e.ToTable(t =>
                {
                    t.HasCheckConstraint("ck_congratulation_contacts_occasion", "occasion IN ('Birthday', 'Anniversary')");
                    t.HasCheckConstraint("ck_congratulation_contacts_day", "occasion_day BETWEEN 1 AND 31");
                    t.HasCheckConstraint("ck_congratulation_contacts_month", "occasion_month BETWEEN 1 AND 12");
                });
            });

            b.Entity<CongratulationWish>(e =>
            {
                e.Property(x => x.GeneratedAt).HasColumnType("timestamp without time zone").HasDefaultValueSql("now()");
                e.Property(x => x.DeliveredAt).HasColumnType("timestamp without time zone");
                e.Property(x => x.Status).HasDefaultValue(CongratulationWish.Generated);
                e.HasOne<CongratulationContact>().WithMany().HasForeignKey(x => x.ContactId).OnDelete(DeleteBehavior.Restrict);
                // One card per person, occasion and date.
                e.HasIndex(x => new { x.ContactId, x.Occasion, x.WishDate }).IsUnique()
                    .HasDatabaseName("ux_congratulation_wishes_contact_date").HasFilter("contact_id IS NOT NULL");
                e.HasIndex(x => new { x.Status, x.DeliveredAt }).HasDatabaseName("ix_congratulation_wishes_status").IsDescending(false, true);
                e.ToTable(t =>
                {
                    t.HasCheckConstraint("ck_congratulation_wishes_occasion", "occasion IN ('Birthday', 'Anniversary')");
                    t.HasCheckConstraint("ck_congratulation_wishes_status", "status IN ('Generated', 'Delivered')");
                });
            });
        }
    }
}
