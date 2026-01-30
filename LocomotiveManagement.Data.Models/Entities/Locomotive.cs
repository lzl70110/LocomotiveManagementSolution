using System.ComponentModel.DataAnnotations;
using LocomotiveManagement.Common.Enums;
using static LocomotiveManagement.Common.EntityValidation.EntityValidationConstants.Locomotive;

namespace LocomotiveManagement.Data.Models.Entities;
public class Locomotive
    {
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(LocomotiveNumberLength)]
    public string Number { get; set; }= null!;

    public LocomotiveType LocomotiveType { get; set; } = LocomotiveType.Shunter;

    public MeasuringUnits MeasuringUnit { get; set; } = MeasuringUnits.Mh;

    [Range(MinWheelMeasuringPeriod,MaxWheelMeasuringPeriod)]
    public int WheelMeasuringPeriod { get; set; }= 30;

    [Range(MinInterPlannedRepairPeriod,MaxInterPlannedRepairPeriod)]
    public int InterPlannedRepairPeriod { get; set; } = 30;


    }
