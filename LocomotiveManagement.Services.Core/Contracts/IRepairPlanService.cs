using LocomotiveManagement.Services.Core.Models;
 
namespace LocomotiveManagement.Services.Core.Contracts
{
    public interface IRepairPlanService
    {
        Task<int> CreatePlanAsync(RepairPlanInputModel model, CancellationToken ct = default);
        Task GenerateNextOccurrencesAsync(int planId, int count, CancellationToken ct = default);
        Task<IEnumerable<PlanOccurrenceDto>> UpcomingAsync(int locomotiveId, DateTime until, CancellationToken ct = default);
        Task<bool> SkipOccurrenceAsync(int occurrenceId, string? reason, CancellationToken ct = default);
    }
}