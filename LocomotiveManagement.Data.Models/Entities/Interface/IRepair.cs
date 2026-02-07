namespace LocomotiveManagement.Data.Models.Entities.Interface
{
    // Common abstraction for all repairs
    public interface IRepair
    {
        int Id { get; set; }

        int LocomotiveId { get; set; }        // related locomotive (FK)

        DateTime DateAccepted { get; set; }   // accepted for repair

        DateTime? DateReleased { get; set; }  // released from repair
        decimal MeterReading { get; set; }        // meter reading at acceptance (km/hours)

        string? Notes { get; set; }           // operator notes (max length enforced)
    }
}