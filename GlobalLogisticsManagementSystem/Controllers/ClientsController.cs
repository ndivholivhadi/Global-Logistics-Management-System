using GlobalLogisticsManagementSystem.DesignPatterns.Repositories;
using GlobalLogisticsManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GlobalLogisticsManagementSystem.Controllers
{
    [Authorize]  // All actions require login at minimum
    public class ClientsController : Controller
    {

        private readonly IClientRepository _clients;
        private readonly UserManager<ApplicationUser> _userManager;

        // GET 
        [Authorize(Roles = "LogisticsManager")]
        public async Task<IActionResult> Index()
        {
            var clients = await _clients.GetAllAsync();
            return View(clients);
        }

        // GET /Clients/Details
        [Authorize(Roles = "LogisticsManager")]
        public async Task<IActionResult> Details(int id)
        {
            var client = await _clients.GetByIdAsync(id);
            if (client == null) return NotFound();
            return View(client);
        }

        // GET /Clients/Create, LogisticsManager only
        [Authorize(Roles = "LogisticsManager")]
        public IActionResult Create() => View();

        // POST /Clients/Create, LogisticsManager only
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "LogisticsManager")]
        public async Task<IActionResult> Create(Client client)
        {
            if (!ModelState.IsValid) return View(client);
            await _clients.AddAsync(client);
            TempData["Success"] = $"Client '{client.Name}' created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Clients/Edit, LogisticsManager only
        [Authorize(Roles = "LogisticsManager")]
        public async Task<IActionResult> Edit(int id)
        {
            var client = await _clients.GetByIdAsync(id);
            if (client == null) return NotFound();
            return View(client);
        }

        // POST /Clients/Edit/ LogisticsManager only
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "LogisticsManager")]
        public async Task<IActionResult> Edit(int id, Client client)
        {
            if (id != client.Id) return BadRequest();
            if (!ModelState.IsValid) return View(client);
            await _clients.UpdateAsync(client);
            TempData["Success"] = "Client updated.";
            return RedirectToAction(nameof(Index));
        }

        public ClientsController(
            IClientRepository clients,
            UserManager<ApplicationUser> userManager)
        {
            _clients = clients;
            _userManager = userManager;
        }

        // POST /Clients/Delete/LogisticsManager only
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "LogisticsManager")]
        public async Task<IActionResult> Delete(int id)
        {
            // Find linked Identity user
            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.ClientId == id);

            // Delete Identity user first
            if (user != null)
            {
                var result = await _userManager.DeleteAsync(user);

                if (!result.Succeeded)
                {
                    TempData["Error"] = string.Join(
                        ", ",
                        result.Errors.Select(e => e.Description));

                    return RedirectToAction(nameof(Index));
                }
            }

            // Delete business client record
            await _clients.DeleteAsync(id);

            TempData["Success"] = "Client deleted successfully.";
            return RedirectToAction(nameof(Index));
        }


    }
}
