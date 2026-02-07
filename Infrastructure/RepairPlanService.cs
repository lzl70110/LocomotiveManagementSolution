 
 

using LocomotiveManagement.Data;
using LocomotiveManagement.Data.Models.Entities;
using LocomotiveManagement.Services.Core.Contracts;
using LocomotiveManagement.Services.Core.Contracts.Validation;
using LocomotiveManagement.Services.Core.Models;
using Microsoft.EntityFrameworkCore;

public class RepairPlanService : IRepairPlanService
{
    private readonly AppDbContext db;
    private readonly IRepairPlanValidator validator;

    public RepairPlanService(AppDbContext db, IRepairPlanValidator validator)
    {
        this.db = db;
        this.validator = validator;
    }

    public async Task<int> CreatePlanAsync(RepairPlanInputModel m, CancellationToken ct = default)
    {
        if (!await validator.LocomotiveExistsAsync(m.LocomotiveId, ct)) return 0;
        if (!validator.IsIntervalValid(m.Recurrence, m.IntervalDays)) return 0;

        var entity = new RepairPlan
        {
            LocomotiveId = m.LocomotiveId,
            StartFrom = m.StartFrom,
            Recurrence = m.Recurrence,
            IntervalDays = m.IntervalDays,
            IsActive = true,
            Notes = m.Notes
        };

        db.RepairPlans.Add(entity);
        await db.SaveChangesAsync(ct);
        return entity.Id;
    }

    public async Task GenerateNextOccurrencesAsync(int planId, int count, CancellationToken ct = default)
    {
        if (count <= 0) return;

        var plan = await db.RepairPlans
            .Include(p => p.Occurrences)
            .FirstOrDefaultAsync(p => p.Id == planId && p.IsActive, ct);

        if (plan == null) return;

        var lastDate = plan.Occurrences
            .OrderByDescending(o => o.PlannedDate)
            .Select(o => (DateOnly?)o.PlannedDate)
            .FirstOrDefault() ?? plan.StartFrom;

        var date = lastDate;

        var toInsert = new List<RepairPlanOccurrence>();

        for (int i = 0; i < count; i++)
        {
            if (!(i == 0 && plan.Occurrences.Count == 0))
            {
                date = plan.Recurrence switch
                {
                    RecurrencePattern.OneTime => date,
                    RecurrencePattern.EveryNDays => date.AddDays(plan.IntervalDays ?? 0),
                    _ => date
                };
            }

            // weekend -> Friday
            date = date.DayOfWeek switch
            {
                DayOfWeek.Saturday => date.AddDays(-1),
                DayOfWeek.Sunday => date.AddDays(-2),
                _ => date
            };

            var exists = plan.Occurrences.Any(o => o.PlannedDate == date);
            if (!exists)
            {
                toInsert.Add(new RepairPlanOccurrence
                {
                    RepairPlanId = plan.Id,
                    PlannedDate = date,
                    Status = PlanOccurrenceStatus.Planned
                });
            }

            if (plan.Recurrence == RecurrencePattern.OneTime) break;
        }

        if (toInsert.Count > 0)
        {
            db.RepairPlanOccurrences.AddRange(toInsert);
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task<IEnumerable<PlanOccurrenceDto>> UpcomingAsync(int locomotiveId, DateTime until, CancellationToken ct = default)
    {
        var deadline = DateOnly.FromDateTime(until.Date);

        return await db.RepairPlanOccurrences
            .AsNoTracking()
            .Where(o => o.RepairPlan.LocomotiveId == locomotiveId
                        && o.PlannedDate <= deadline
                        && o.Status == PlanOccurrenceStatus.Planned)
            .OrderBy(o => o.PlannedDate)
            .Select(o => new PlanOccurrenceDto
            {
                OccurrenceId = o.Id,
                PlanId = o.RepairPlanId,
                PlannedDate = o.PlannedDate,
                Status = o.Status,
                Notes = o.Notes
            })
            .ToListAsync(ct);
    }

    public async Task<bool> SkipOccurrenceAsync(int occurrenceId, string? reason, CancellationToken ct = default)
    {
        var o = await db.RepairPlanOccurrences.FindAsync(new object?[] { occurrenceId }, ct);
        if (o == null || o.Status != PlanOccurrenceStatus.Planned) return false;

        o.Status = PlanOccurrenceStatus.Skipped;
        o.Notes = reason;
        await db.SaveChangesAsync(ct);
        return true;
    }
}