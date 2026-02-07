using LocomotiveManagement.Data;
using LocomotiveManagement.Infrastructure.Services;

using LocomotiveManagement.Services.Core.Contracts;
using Microsoft.EntityFrameworkCore;

namespace LocomotiveManagement.Infrastructure.Services
{
    // Read-only locomotive queries
    public class LocomotiveReadService : ILocomotiveReadService
    {
        private readonly AppDbContext db;

        public LocomotiveReadService(AppDbContext db) => this.db = db;

        public Task<bool> ExistsAsync(int locomotiveId, CancellationToken ct = default)
            => db.Locomotives.AnyAsync(l => l.Id == locomotiveId, ct);
    }
}