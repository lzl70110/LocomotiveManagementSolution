using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LocomotiveManagement.Common.EntityValidation;
using LocomotiveManagement.Data.Models.Entities;

namespace LocomotiveManagement.Data.Models
    {
 
    public class BandageMeasurement
        {
        [Key]
        public int Id { get; set; }

        // Required FK to Locomotive
        [Required]
        public int LocomotiveId { get; set; }

        // Measurement date (date-only)
        [Required]
        [Column(TypeName = EntityValidationConstants.BandageMeasurement.DateTypeName)]
        public DateTime MeasurementDate { get; set; }

        // Measurement time (HH:mm, no seconds)
        [Required]
        [Column(TypeName = EntityValidationConstants.BandageMeasurement.TimeTypeName)]
        public TimeSpan MeasurementTime { get; set; }

        // Wheel position
        [Range(
            EntityValidationConstants.BandageMeasurement.AxleMin,
            EntityValidationConstants.BandageMeasurement.AxleMax)]
        public int? Axle { get; set; } // 2..6

        [MaxLength(EntityValidationConstants.BandageMeasurement.SideMaxLength)]
        public string? Side { get; set; } // "Left" / "Right"

        // Card number split (Seq/YY)
        [Required]
        [Range(
            EntityValidationConstants.BandageMeasurement.CardSeqMin,
            EntityValidationConstants.BandageMeasurement.CardSeqMax)]
        public int CardSeq { get; set; } // 1..9999

        [Required]
        [Range(
            EntityValidationConstants.BandageMeasurement.CardYear2DigitsMin,
            EntityValidationConstants.BandageMeasurement.CardYear2DigitsMax)]
        public int CardYear2Digits { get; set; } // 00..99 (e.g. 26)

        // Read-only formatted view "Seq/YY" for UI/export
        [NotMapped]
        public string CardNumber => $"{CardSeq}/{CardYear2Digits:D2}";

        // Previous (front) check — same split pattern (optional)
        [Column(TypeName = EntityValidationConstants.BandageMeasurement.DateTypeName)]
        public DateTime? LastCheckDate { get; set; }

        [Range(
            EntityValidationConstants.BandageMeasurement.CardSeqMin,
            EntityValidationConstants.BandageMeasurement.CardSeqMax)]
        public int? LastCheckCardSeq { get; set; }

        [Range(
            EntityValidationConstants.BandageMeasurement.CardYear2DigitsMin,
            EntityValidationConstants.BandageMeasurement.CardYear2DigitsMax)]
        public int? LastCheckCardYear2Digits { get; set; }

        [NotMapped]
        public string? LastCheckCardNumber =>
            LastCheckCardSeq.HasValue && LastCheckCardYear2Digits.HasValue
                ? $"{LastCheckCardSeq}/{LastCheckCardYear2Digits.Value:D2}"
                : null;

        // Engine hours at measurement time
        [Range(EntityValidationConstants.BandageMeasurement.EngineHoursMin, int.MaxValue)]
        public int? EngineHours { get; set; }

        // Workdays since the last bandage change
        [Range(EntityValidationConstants.BandageMeasurement.WorkdaysAfterBandageChangeMin, int.MaxValue)]
        public int? WorkdaysAfterBandageChange { get; set; }

        // Navigation
        public Locomotive Locomotive { get; set; } = null!;
        }
    }