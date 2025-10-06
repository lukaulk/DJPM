using DJPM.Core.Models;

namespace DJPM.Core.Repositories;

public interface ISetListRepository
{
    Task<IReadOnlyList<SetList>> GetAllAsync(CancellationToken ct);
    Task<SetList?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<SetList> SaveAsync(SetList setList, CancellationToken ct);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct);
}


