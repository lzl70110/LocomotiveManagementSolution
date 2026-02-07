using LocomotiveManagement.Data.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static LocomotiveManagement.Data.EntityValidation.RepairPlanConstraints;

namespace LocomotiveManagement.Data.Configuration
{
    public class RepairPlanOccurrenceConfiguration : IEntityTypeConfiguration<RepairPlanOccurrence>
    {
        public void Configure(EntityTypeBuilder<RepairPlanOccurrence> e)
        {
            e.HasKey(o => o.Id);

            e.Property(o => o.PlannedDate)
                .HasColumnType(DateTypeName);

            e.Property(o => o.Notes)
                .HasMaxLength(1000);

            e.HasOne(o => o.RepairPlan)
                .WithMany(p => p.Occurrences)
                .HasForeignKey(o => o.RepairPlanId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(o => new { o.RepairPlanId, o.PlannedDate })
                .IsUnique();
        }
    }
}