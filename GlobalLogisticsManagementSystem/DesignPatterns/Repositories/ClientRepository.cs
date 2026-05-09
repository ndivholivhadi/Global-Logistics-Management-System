using GlobalLogisticsManagementSystem.Data;
using GlobalLogisticsManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace GlobalLogisticsManagementSystem.DesignPatterns.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly ApplicationDbContext _db;

        public ClientRepository(ApplicationDbContext db) => _db = db;

        // including Contracts so i can show a contract count on the Clients list page.
        public async Task<IEnumerable<Client>> GetAllAsync()
            => await _db.Clients
                        .Include(c => c.Contracts)
                        .ToListAsync();

        // GetById includes Contracts so the Details page can list them
        public async Task<Client?> GetByIdAsync(int id)
            => await _db.Clients
                        .Include(c => c.Contracts)
                        .FirstOrDefaultAsync(c => c.Id == id);

        public async Task AddAsync(Client client)
        {
            _db.Clients.Add(client);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Client client)
        {
            _db.Clients.Update(client);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var client = await _db.Clients
                .Include(c => c.Contracts)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (client == null)
                return;

            // Delete notifications linked to each contract
            foreach (var contract in client.Contracts)
            {
                var notifications = _db.Notifications
                    .Where(n => n.ContractId == contract.Id);

                _db.Notifications.RemoveRange(notifications);
            }

            // Delete contracts
            _db.Contracts.RemoveRange(client.Contracts);

            // Delete client
            _db.Clients.Remove(client);

            await _db.SaveChangesAsync();
        }
    }

}