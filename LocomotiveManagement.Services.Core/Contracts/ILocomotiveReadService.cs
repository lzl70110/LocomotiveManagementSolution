namespace LocomotiveManagement.Services.Core.Contracts;

public interface ILocomotiveReadService
{
    Task<bool> ExistsAsync(int locomotiveId, CancellationToken ct = default);
}