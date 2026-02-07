using LocomotiveManagement.Data.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocomotiveManagement.Data.Configurations
{
    public class ShiftWorkConfiguration : IEntityTypeConfiguration<ShiftWork>
    {
        public void Configure(EntityTypeBuilder<ShiftWork> e)
        {
            e.HasOne(sw => sw.Locomotive)
                .WithMany(l => l.ShiftWorks)
                .HasForeignKey(sw => sw.LocoId)
                .OnDelete(DeleteBehavior.Restrict);
   
            e.Property(sw => sw.WorkDate)
             .HasConversion(
                 v => v.ToDateTime(TimeOnly.MinValue),
                 v => DateOnly.FromDateTime(v))
             .HasColumnType("date");
 
            e.Property(sw => sw.RowVersion).IsRowVersion();

            // OPTIONAL:
            // e.Property(sw => sw.CountsAsWorkingDay).HasDefaultValue(true);
        }
    }
}