using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LocomotiveManagement.Common.Enums;
using LocomotiveManagement.Data.Models.Entities.Interface;
using Microsoft.EntityFrameworkCore;
using static LocomotiveManagement.Common.EntityValidation.EntityValidationConstants.ShiftWork;

namespace LocomotiveManagement.Data.Models.Entities
    {
    [Table("ShiftWorks")]
    [Index(nameof(LocoId), nameof(WorkDate), nameof(Shift), IsUnique = true)]
    public class ShiftWork : IWorkRecord
        {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey(nameof(Locomotive))]
        public int LocoId { get; set; }

        [Required]
        public Locomotive Locomotive { get; set; } = null!;

        [Required]
        public DateOnly WorkDate { get; set; }

        public Shift Shift { get; set; } = Shift.Day;

        [Column(TypeName = DecimalTypeName)]
        [Range(MinReadingValue, MaxReadingValue)]
        public decimal InitialReading { get; set; }

        [Column(TypeName = DecimalTypeName)]
        [Range(MinReadingValue, MaxReadingValue)]
        public decimal FinalReading { get; set; }

        [Column(TypeName = DecimalTypeName)]
        public decimal WorkedAmount { get; private set; }

        [Column(TypeName = DecimalTypeName)]
        [Range(MinFuelValue, MaxFuelValue)]
        public decimal BeginFuel { get; set; }

        [Column(TypeName = DecimalTypeName)]
        [Range(MinFuelValue, MaxFuelValue)]
        public decimal EndFuel { get; set; }

        [Column(TypeName = DecimalTypeName)]
        [Range(MinFuelValue, MaxFuelValue)]
        public decimal? Refuel { get; set; }

        [Column(TypeName = DecimalTypeName)]
        public decimal ConsumedFuel { get; private set; }

        [StringLength(CreatedByMaxLength)]
        public string? CreatedBy { get; set; } = "Admin";

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;

        // -----------------------------
        // Methods (throw exceptions with localization keys)
        // -----------------------------
        public void CalculateDerivedValues()
            {
            if (FinalReading < InitialReading)
                {
                var ex = new InvalidOperationException("VALIDATION_ERROR");
                ex.Data["LocKey"] = "ShiftWork.FinalLessThanInitial"; // localize in service/UI
                throw ex;
                }

            WorkedAmount = FinalReading - InitialReading;

            decimal refuelAmount = Refuel ?? 0;
            if (refuelAmount < 0)
                {
                var ex = new InvalidOperationException("VALIDATION_ERROR");
                ex.Data["LocKey"] = "ShiftWork.RefuelNegative";
                throw ex;
                }

            // Mode B: user provides EndFuel; consumed = begin - end + refuel
            ConsumedFuel = BeginFuel - EndFuel + refuelAmount;
            ConsumedFuel = Math.Max(0, ConsumedFuel);
            }

        public void AddRefuel(decimal amount)
            {
            if (amount <= 0)
                {
                var ex = new ArgumentException("VALIDATION_ERROR", nameof(amount));
                ex.Data["LocKey"] = "ShiftWork.RefuelMustBePositive";
                throw ex;
                }

            Refuel = (Refuel ?? 0) + amount;
            EndFuel += amount;
            CalculateDerivedValues();
            }

        public void TransferFuel(decimal amount)
            {
            if (amount <= 0)
                {
                var ex = new ArgumentException("VALIDATION_ERROR", nameof(amount));
                ex.Data["LocKey"] = "ShiftWork.TransferMustBePositive";
                throw ex;
                }

            if (amount > EndFuel)
            {
                var ex = new InvalidOperationException("VALIDATION_ERROR");
                ex.Data["LocKey"] = "ShiftWork.TransferNotEnoughFuel";
                throw ex;
            }

            EndFuel -= amount;
            CalculateDerivedValues();
            }

        public void ReceiveFuel(decimal amount)
            {
            if (amount <= 0)
            {
                var ex = new ArgumentException("VALIDATION_ERROR", nameof(amount));
                ex.Data["LocKey"] = "ShiftWork.ReceiveMustBePositive";
                throw ex;
            }

            EndFuel += amount;
            CalculateDerivedValues();
            }
        }
    }