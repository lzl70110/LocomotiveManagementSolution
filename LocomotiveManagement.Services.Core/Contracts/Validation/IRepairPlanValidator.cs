namespace LocomotiveManagement.Services.Core.Contracts.Validation
{
    using LocomotiveManagement.Data.Models.Entities;

   
    public interface IRepairPlanValidator
    {
       
        Task<bool> LocomotiveExistsAsync(int locomotiveId, CancellationToken ct = default);

     
        bool IsIntervalValid(RecurrencePattern recurrence, int? intervalDays);

        
        bool IsOccurrenceDateValid(DateTime plannedDate);
    }
}