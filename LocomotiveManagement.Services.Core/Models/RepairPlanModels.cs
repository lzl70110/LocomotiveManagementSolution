using LocomotiveManagement.Data.Models.Entities;

namespace LocomotiveManagement.Services.Core.Models
{
    public class RepairPlanInputModel
    {
        public int LocomotiveId { get; set; }
        public DateOnly StartFrom { get; set; }
        public RecurrencePattern Recurrence { get; set; } = RecurrencePattern.EveryNDays;
        public int? IntervalDays { get; set; }
        public string? Notes { get; set; }
    }

    public class PlanOccurrenceDto
    {
        public int OccurrenceId { get; set; }
        public int PlanId { get; set; }
        public DateOnly PlannedDate { get; set; }
        public PlanOccurrenceStatus Status { get; set; }
        public string? Notes { get; set; }
    }
}