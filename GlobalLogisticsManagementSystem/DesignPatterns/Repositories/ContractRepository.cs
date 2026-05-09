using GlobalLogisticsManagementSystem.Data;
using GlobalLogisticsManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace GlobalLogisticsManagementSystem.DesignPatterns.Repositories
{
    public class ContractRepository : IContractRepository
    {
        private readonly ApplicationDbContext _db;

        // Constructor injection
        public ContractRepository(ApplicationDbContext db) => _db = db;

        public async Task<IEnumerable<Contract>> GetAllAsync()
            => await _db.Contracts
                        .Include(c => c.Client)           //JOIN with Client table
                        .ToListAsync();

        public async Task<Contract?> GetByIdAsync(int id)
            => await _db.Contracts
                        .Include(c => c.Client)
                        .Include(c => c.ServiceRequests)
                        .FirstOrDefaultAsync(c => c.Id == id);

        // LINQ Search/Filter 
        public async Task<IEnumerable<Contract>> SearchAsync(
            DateTime? from, DateTime? to, ContractStatus? status)
        {
            var query = _db.Contracts.Include(c => c.Client).AsQueryable();

            if (from.HasValue) query = query.Where(c => c.StartDate >= from.Value);
            if (to.HasValue) query = query.Where(c => c.EndDate <= to.Value);
            if (status.HasValue) query = query.Where(c => c.Status == status.Value);

            return await query.ToListAsync();   
        }

        public async Task AddAsync(Contract contract)
        {
            _db.Contracts.Add(contract);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Contract contract)
        {
            _db.Contracts.Update(contract);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var contract = await _db.Contracts.FindAsync(id);
            if (contract != null)
            {
                _db.Contracts.Remove(contract);
                await _db.SaveChangesAsync();
            }
        }
    }
}
