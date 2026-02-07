using LocomotiveManagement.Common.Enums;

// TODO: keep namespaces consistent

namespace LocomotiveManagement.Data.Models.Entities.Interface
{
    // General contract for any locomotive work record
    public interface IWorkRecord
    {
        // PK  
        int Id { get; set; }

        // FK to locomotive
        int LocoId { get; set; }

        // Navigation to locomotive
        Locomotive Locomotive { get; set; }

        // Work date  
        DateOnly WorkDate { get; set; }

        // Day/Night shift
        Shift Shift { get; set; }

        // Audit (store as UTC; consider DateTimeOffset)
        string? CreatedBy { get; set; } 
        DateTime CreatedOn { get; set; }

        // Optimistic concurrency  
        byte[]? RowVersion { get; set; }
    }
}