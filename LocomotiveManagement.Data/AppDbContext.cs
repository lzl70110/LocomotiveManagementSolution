using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LocomotiveManagement.Data.Models;
using LocomotiveManagement.Data.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LocomotiveManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        // DbSets
        public virtual DbSet<NationalHoliday> NationalHolidays => Set<NationalHoliday>();
        public virtual DbSet<Locomotive> Locomotives => Set<Locomotive>();
        public virtual DbSet<ShiftWork> ShiftWorks => Set<ShiftWork>();
        public virtual DbSet<BandageMeasurement> BandageMeasurements => Set<BandageMeasurement>();
        public virtual DbSet<RepairPlan> RepairPlans => Set<RepairPlan>();
        public virtual DbSet<RepairPlanOccurrence> RepairPlanOccurrences => Set<RepairPlanOccurrence>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }

       
        public override int SaveChanges()
        {
            RecalculateShiftWorks();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            RecalculateShiftWorks();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void RecalculateShiftWorks()
        {
            foreach (var entry in ChangeTracker.Entries<ShiftWork>()
                         .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified))
            {
                entry.Entity.CalculateDerivedValues();
            }
        }
    }
}