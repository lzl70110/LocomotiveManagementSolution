using LocomotiveManagement.Common.Enums;
using LocomotiveManagement.Data.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocomotiveManagement.Data.Configurations
    {
    public class LocomotiveConfiguration : IEntityTypeConfiguration<Locomotive>
        {
        public void Configure(EntityTypeBuilder<Locomotive> builder)
            {
            builder.Property(l => l.CreatedOn)
                   .HasDefaultValueSql("GETUTCDATE()")
                   .ValueGeneratedOnAdd();

            builder.HasQueryFilter(l => !l.IsDeleted);

            builder.HasData(
                new Locomotive
                    {
                    Id = 1,
                    Number = "52-101",
                    LocomotiveType = LocomotiveType.Shunter,
                    MeasuringUnit = MeasuringUnits.Mh,
                    WheelMeasuringPeriod = 30,
                    InterPlannedRepairPeriod = 30,
                    CreatedBy = "Seeder",
                    IsDeleted = false
                    },
                new Locomotive
                    {
                    Id = 2,
                    Number = "55-001",
                    LocomotiveType = LocomotiveType.Shunter,
                    MeasuringUnit = MeasuringUnits.Km,
                    WheelMeasuringPeriod = 30,
                    InterPlannedRepairPeriod = 30,
                    CreatedBy = "Seeder",
                    IsDeleted = false
                    },
                new Locomotive
                    {
                    Id = 3,
                    Number = "06-001",
                    LocomotiveType = LocomotiveType.Mainline,
                    MeasuringUnit = MeasuringUnits.Km,
                    WheelMeasuringPeriod = 15,
                    InterPlannedRepairPeriod = 30,
                    CreatedBy = "Seeder",
                    IsDeleted = false
                    }
            );
            }
        }
    }