using LocomotiveManagement.Data.Models.Entities;

public class RepairPlan
{
    public int Id { get; set; }

    public int LocomotiveId { get; set; }
    public Locomotive Locomotive { get; set; } = null!;

    public DateOnly StartFrom { get; set; }
    public RecurrencePattern Recurrence { get; set; }
    public int? IntervalDays { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public ICollection<RepairPlanOccurrence> Occurrences { get; set; } =
        new List<RepairPlanOccurrence>(); 
}