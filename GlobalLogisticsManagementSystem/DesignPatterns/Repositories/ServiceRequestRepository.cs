using GlobalLogisticsManagementSystem.Data;
using GlobalLogisticsManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace GlobalLogisticsManagementSystem.DesignPatterns.Repositories
{
    public class ServiceRequestRepository : IServiceRequestRepository
    {
        private readonly ApplicationDbContext _db;

        public ServiceRequestRepository(ApplicationDbContext db) => _db = db;

        // displaying the contract number and client name on the list page
        public async Task<IEnumerable<ServiceRequest>> GetAllAsync()
            => await _db.ServiceRequests
                        .Include(sr => sr.Contract)
                            .ThenInclude(c => c.Client)
                        .ToListAsync();

        public async Task<ServiceRequest?> GetByIdAsync(int id)
            => await _db.ServiceRequests
                        .Include(sr => sr.Contract)
                            .ThenInclude(c => c.Client)
                        .FirstOrDefaultAsync(sr => sr.Id == id);

        public async Task AddAsync(ServiceRequest serviceRequest)
        {
            _db.ServiceRequests.Add(serviceRequest);    // the parameter
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(ServiceRequest serviceRequest)
        {
            _db.ServiceRequests.Update(serviceRequest); // the parameter
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var serviceRequest = await _db.ServiceRequests.FindAsync(id);
            if (serviceRequest != null)
            {
                _db.ServiceRequests.Remove(serviceRequest);
                await _db.SaveChangesAsync();
            }
        }
    }
}