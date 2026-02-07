// LocomotiveManagement.Services.Core/Contracts/Holidays/INationalHolidaySyncService.cs
using System.Threading;
using System.Threading.Tasks;

namespace LocomotiveManagement.Services.Holidays
{
    public interface INationalHolidaySyncService
    {
        Task<int>? SyncYearAsync(int year, string countryCode = "BG", bool overwrite = false,
            CancellationToken ct = default);
        Task<int> EnsureCurrentAndNextYearAsync(string countryCode = "BG", bool overwrite = false, CancellationToken ct = default);
    }
}