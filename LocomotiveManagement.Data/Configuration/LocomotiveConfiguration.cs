using LocomotiveManagement.Data.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LocomotiveManagement.Data.Configurations
{
    public class LocomotiveConfiguration : IEntityTypeConfiguration<Locomotive>
    {
        public void Configure(EntityTypeBuilder<Locomotive> builder)
        {
            // DB default for CreatedOn (applies when column not provided on INSERT)
            builder.Property(l => l.CreatedOn)
                .HasDefaultValueSql("GETUTCDATE()")
                .ValueGeneratedOnAdd(); // ensures EF treats it as store-generated on INSERT

            // Global query filter for soft delete (hides IsDeleted = true)
            builder.HasQueryFilter(l => !l.IsDeleted);
        }
    }
}