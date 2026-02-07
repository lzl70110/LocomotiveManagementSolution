using LocomotiveManagement.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocomotiveManagement.Data.Configurations
{
    public class BandageMeasurementConfiguration : IEntityTypeConfiguration<BandageMeasurement>
    {
        public void Configure(EntityTypeBuilder<BandageMeasurement> builder)
        {
            // FK -> Locomotive: prevent cascade delete (safer for production)
            builder.HasOne(m => m.Locomotive)
                .WithMany(l => l.BandageMeasurements)
                .HasForeignKey(m => m.LocomotiveId)
                .OnDelete(DeleteBehavior.Restrict);

            // Common query index: by Locomotive and Date
            builder.HasIndex(m => new { m.LocomotiveId, m.MeasurementDate })
                .HasDatabaseName("IX_BandageMeasurement_Loco_Date");

            // OPTIONALS (uncomment if/when needed):

            // 1) Uniqueness per wheel per date (if Axle/Side are required in your workflow)
            // builder.HasIndex(m => new { m.LocomotiveId, m.MeasurementDate, m.Axle, m.Side })
            //        .IsUnique()
            //        .HasDatabaseName("UX_BandageMeasurement_LocoDateWheel");

            //   Unique card globally (Seq/YY)
            builder.HasIndex(m => new { m.CardYear2Digits, m.CardSeq })
                   .IsUnique()
                   .HasDatabaseName("UX_BandageMeasurement_Card_YearSeq");

            //   Unique card per Locomotive (if same card can exist on different locos)
            builder.HasIndex(m => new { m.LocomotiveId, m.CardYear2Digits, m.CardSeq })
                   .IsUnique()
                   .HasDatabaseName("UX_BandageMeasurement_Loco_Card_YearSeq");
            }
        }
}