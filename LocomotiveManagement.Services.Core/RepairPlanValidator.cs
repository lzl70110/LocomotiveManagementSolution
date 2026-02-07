using LocomotiveManagement.Data.Models.Entities;
using LocomotiveManagement.Services.Core.Contracts;
using LocomotiveManagement.Services.Core.Contracts.Validation;

public class RepairPlanValidator : IRepairPlanValidator
{
    private readonly ILocomotiveReadService locomotives;

    public RepairPlanValidator(ILocomotiveReadService locomotives)
        => this.locomotives = locomotives;

    public Task<bool> LocomotiveExistsAsync(int locomotiveId, CancellationToken ct = default)
        => locomotives.ExistsAsync(locomotiveId, ct);

    public bool IsIntervalValid(RecurrencePattern recurrence, int? intervalDays)
    {
        return false;
    }

    public bool IsOccurrenceDateValid(DateTime plannedDate)
    {
        return false;
    }
}