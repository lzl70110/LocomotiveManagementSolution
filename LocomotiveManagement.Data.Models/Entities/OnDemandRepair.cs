using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static LocomotiveManagement.Common.EntityValidation.EntityValidationConstants.OnDemandRepair;
using LocomotiveManagement.Data.Models.Entities.Interface;

namespace LocomotiveManagement.Data.Models.Entities
{
    // Represents an on-demand repair (triggered by immediate need)
    public class OnDemandRepair : IRepair
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey(nameof(Locomotive))]
        public int LocomotiveId { get; set; }          // related locomotive
        [Required]
        public Locomotive Locomotive { get; set; } = null!;
        [Required]
        public DateTime DateAccepted { get; set; }     // accepted for repair

        [Required]
        public DateTime? DateReleased { get; set; }    // released from repair

        [Column(TypeName = MeterReadingTypeName)]
       
        public decimal MeterReading { get; set; }      // odometer reading at acceptance

        [MaxLength(NotesMaxLength)]
        public string? Notes { get; set; }             // operator notes
    }
}