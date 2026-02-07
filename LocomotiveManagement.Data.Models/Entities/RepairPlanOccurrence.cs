// File: Data/Models/Entities/RepairPlanOccurrence.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static LocomotiveManagement.Common.EntityValidation.EntityValidationConstants.PlanRepair;

namespace LocomotiveManagement.Data.Models.Entities
{
    public class RepairPlanOccurrence
    {
        public int Id { get; set; }

        public int RepairPlanId { get; set; }
        public RepairPlan RepairPlan { get; set; } = null!;   // <-- точно това име

        [Column(TypeName = DateTypeName)]
        public DateOnly PlannedDate { get; set; }             // <-- точно това име

        public PlanOccurrenceStatus Status { get; set; } = PlanOccurrenceStatus.Planned; // <-- точно това име

        [MaxLength(OccurrenceNotesMaxLength)]
        public string? Notes { get; set; }

        // по желание:
        public int? RepairId { get; set; }
    }

    public enum PlanOccurrenceStatus
    {
        Planned = 0,
        Generated = 1,
        Skipped = 2
    }
}