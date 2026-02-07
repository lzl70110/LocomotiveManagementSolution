using LocomotiveManagement.Data.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocomotiveManagement.Data.Configuration
{
    // Note: Class name uses plural ("NationalHolidaysConfiguration") as requested.
    public class NationalHolidaysConfiguration : IEntityTypeConfiguration<NationalHoliday>
    {
        public void Configure(EntityTypeBuilder<NationalHoliday> builder)
        {
            // Primary key (by convention)
            builder.HasKey(h => h.Id);

            // Unique: one holiday per country per date
            builder.HasIndex(h => new { h.CountryCode, h.Date })
                .IsUnique()
                .HasDatabaseName("UX_NationalHoliday_Country_Date");

            // Helpful secondary index by date (optional but practical)
            builder.HasIndex(h => h.Date)
                .HasDatabaseName("IX_NationalHoliday_Date");

            // Mirror the annotations (explicit, for clarity)
            builder.Property(h => h.CountryCode)
                .IsRequired()
                .HasMaxLength(2);

            builder.Property(h => h.Date)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(h => h.LocalName)
                .IsRequired()
                .HasMaxLength(128);

            builder.Property(h => h.EnglishName)
                .IsRequired()
                .HasMaxLength(128);

            builder.Property(h => h.TypesCsv)
                .HasMaxLength(128);

            builder.Property(h => h.LastSyncedOnUtc)
                .IsRequired();
        }
    }
}