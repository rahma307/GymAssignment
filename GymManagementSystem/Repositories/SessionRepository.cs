using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories
{
    public class SessionRepository : ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default)
        {
            return await _dbContext.Sessions
                .AsNoTracking()
                .Include(s => s.Trainer)
                .OrderByDescending(s => s.StartDate)
                .ToListAsync(ct);
        }

        public async Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Sessions
                .AsNoTracking()
                .Include(s => s.Trainer)
                .FirstOrDefaultAsync(s => s.Id == id, ct);
        }

        public async Task<Session?> FirstOrDefaultAsync(Expression<Func<Session, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking
                ? _dbContext.Sessions.FirstOrDefaultAsync(predicate, ct)
                : _dbContext.Sessions.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AnyAsync(predicate, ct);
        }

        public async Task<int> AddAsync(Session session, CancellationToken ct = default)
        {
            _dbContext.Sessions.Add(session);
            return await SaveAllAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAllAsync(ct);
        }

        public async Task<int> DeleteAsync(Session session, CancellationToken ct = default)
        {
            _dbContext.Sessions.Remove(session);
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
