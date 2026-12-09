using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Contract
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
        Task<IEnumerable<Membership>> GetAllWithMemberAndPlanAsync(CancellationToken ct = default);
        Task<Membership?> GetByIdWithMemberAndPlanAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Membership membership, CancellationToken ct = default);
        Task<int> DeleteAsync(Membership membership, CancellationToken ct = default);
    }
}
