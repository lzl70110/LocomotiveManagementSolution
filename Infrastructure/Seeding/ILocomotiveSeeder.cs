// LocomotiveManagement.Infrastructure/Seeding/ILocomotiveSeeder.cs
namespace LocomotiveManagement.Infrastructure.Seeding
{
    public interface ILocomotiveSeeder
    {
        /// <summary>
        /// Reads demo locomotives from appsettings and adds them to the database
        /// if they are missing. Returns how many new rows were added.
        /// </summary>
        Task<int> SeedAsync(CancellationToken ct = default);
    }
}