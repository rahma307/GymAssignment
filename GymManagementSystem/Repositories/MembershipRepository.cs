using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AnyAsync(predicate, ct);
        }

        public async Task<IEnumerable<Membership>> GetAllWithMemberAndPlanAsync(CancellationToken ct = default)
        {
            return await _dbContext.Memberships
                .AsNoTracking()
                .Include(m => m.Member)
                .Include(m => m.Plan)
                .OrderByDescending(m => m.StartDate)
                .ToListAsync(ct);
        }

        public async Task<Membership?> GetByIdWithMemberAndPlanAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Memberships
                .Include(m => m.Member)
                .Include(m => m.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public async Task<int> AddAsync(Membership membership, CancellationToken ct = default)
        {
            _dbContext.Memberships.Add(membership);
            return await SaveAllAsync(ct);
        }

        public async Task<int> DeleteAsync(Membership membership, CancellationToken ct = default)
        {
            _dbContext.Memberships.Remove(membership);
            return await SaveAllAsync(ct);
        }

        private async Task<int> SaveAllAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
