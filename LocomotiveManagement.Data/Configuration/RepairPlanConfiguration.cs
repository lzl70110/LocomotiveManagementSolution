using LocomotiveManagement.Data.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static LocomotiveManagement.Data.EntityValidation.RepairPlanConstraints;
namespace LocomotiveManagement.Data.Configuration
{
    public class RepairPlanConfiguration : IEntityTypeConfiguration<RepairPlan>
    {
        public void Configure(EntityTypeBuilder<RepairPlan> e)
        {
            e.HasKey(p => p.Id);

            e.Property(p => p.StartFrom)
                .HasColumnType(DateTypeName);

            e.Property(p => p.Notes)
                .HasMaxLength(NotesMaxLength);

            e.HasOne(p => p.Locomotive)
                .WithMany(l => l.RepairPlans)
                .HasForeignKey(p => p.LocomotiveId)
                .OnDelete(DeleteBehavior.Restrict);

            // Require valid IntervalDays only when Recurrence = EveryNDays
            e.ToTable(t => t.HasCheckConstraint(
                "CK_RepairPlan_IntervalDays",
                $"({nameof(RepairPlan.Recurrence)} <> {(int)RecurrencePattern.EveryNDays}) OR " +
                $"({nameof(RepairPlan.IntervalDays)} IS NOT NULL AND " +
                $"{nameof(RepairPlan.IntervalDays)} >= {MinIntervalDays} AND " +
                $"{nameof(RepairPlan.IntervalDays)} <= {MaxIntervalDays})"
            ));

            e.HasIndex(p => new { p.LocomotiveId, p.IsActive });
        }
    }
}