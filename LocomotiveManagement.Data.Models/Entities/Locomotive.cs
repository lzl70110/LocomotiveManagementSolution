using System.ComponentModel.DataAnnotations;
using LocomotiveManagement.Common.Enums;
using Microsoft.EntityFrameworkCore;
using static LocomotiveManagement.Common.EntityValidation.EntityValidationConstants.Locomotive;
namespace LocomotiveManagement.Data.Models.Entities;

[Index(nameof(Number), IsUnique = true)]
public class Locomotive
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(LocomotiveNumberLength)]
    public string Number { get; set; } = null!;

    public LocomotiveType LocomotiveType { get; set; } = LocomotiveType.Shunter;

    [Comment(" Mh or Km")]
    public MeasuringUnits MeasuringUnit { get; set; } = MeasuringUnits.Mh;

    [Range(MinWheelMeasuringPeriod, MaxWheelMeasuringPeriod)]
    public int WheelMeasuringPeriod { get; set; } = 30;

    [Comment("Interval in working days between planned periodic repairs (PPR)") ]
     
    public int InterPlannedRepairPeriod { get; set; } = 30;

    [StringLength(CreatedByMaxLength)]
    public string? CreatedBy { get; set; } = "Admin";

    public DateTime CreatedOn { get; set; }  

    public bool IsDeleted { get; set; } = false;
    [StringLength(CommentMaxLength)]
    public string? Comment { get; set; } = string.Empty;

    public virtual ICollection<ShiftWork> ShiftWorks { get; set; } =
        new HashSet<ShiftWork>();

    public virtual ICollection<RepairPlan> RepairPlans { get; set; } =
        new HashSet<RepairPlan>();

    public virtual ICollection<BandageMeasurement> BandageMeasurements { get; set; } = 
        new HashSet<BandageMeasurement>();

    }