using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Contract
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<Trainer?> GetByIdWithSessionsAsync(int id, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default);
        Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> predicate, bool tracking = false, CancellationToken ct = default);
        Task<int> AddAsync(Trainer trainer, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default);
    }
}
