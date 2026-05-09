using GlobalLogisticsManagementSystem.DesignPatterns.Repositories;
using GlobalLogisticsManagementSystem.Models;
using GlobalLogisticsManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GlobalLogisticsManagementSystem.Controllers
{
    [Authorize]
    public class ServiceRequestsController : Controller
    {
        private readonly IServiceRequestRepository _requests;
        private readonly IContractRepository _contracts;
        private readonly CurrencyService _currency;
        private readonly ContractService _contractService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ServiceRequestsController(
            IServiceRequestRepository requests,
            IContractRepository contracts,
            CurrencyService currency,
            ContractService contractService,
            UserManager<ApplicationUser> userManager)
        {
            _requests = requests;
            _contracts = contracts;
            _currency = currency;
            _contractService = contractService;
            _userManager = userManager;
        }

        // INDEX (LogisticsManager only) 
        [Authorize(Roles = "LogisticsManager")]
        public async Task<IActionResult> Index()
            => View(await _requests.GetAllAsync());

        // MY REQUESTS (Client role only) 
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> MyRequests()
        {
            var appUser = await _userManager.GetUserAsync(User);
            if (appUser?.ClientId == null)
            {
                TempData["Error"] = "Your account is not linked to a client record. Contact your logistics manager.";
                return RedirectToAction("Index", "Home");
            }

            var allRequests = await _requests.GetAllAsync();
            var myRequests = allRequests
                .Where(r => r.Contract?.ClientId == appUser.ClientId)
                .ToList();

            return View(myRequests);
        }

        // CREATE — Client creates a service request from MyContracts
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> ClientCreate(int contractId)
        {
            var contract = await _contracts.GetByIdAsync(contractId);
            if (contract == null) return NotFound();

            var appUser = await _userManager.GetUserAsync(User);
            if (appUser?.ClientId != contract.ClientId) return Forbid();

            // Client can only create a request if contract is Draft (signed) or Active
            if (contract.Status == ContractStatus.Expired || contract.Status == ContractStatus.OnHold)
            {
                TempData["Error"] = $"Cannot create a service request for a {contract.Status} contract.";
                return RedirectToAction("MyContracts", "Contracts");
            }

            if (contract.SignedAgreementPath == null)
            {
                TempData["Error"] = "You must upload your signed agreement before creating service requests.";
                return RedirectToAction("Details", "Contracts", new { id = contractId });
            }

            ViewBag.Contract = contract;
            return View("ClientCreate", new ServiceRequest { ContractId = contractId });
        }

        // POST: Client submits service request — this also activates the contract (State pattern)
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> ClientCreate(ServiceRequest request)
        {
            var appUser = await _userManager.GetUserAsync(User);
            var contract = await _contracts.GetByIdAsync(request.ContractId);

            if (contract == null) return NotFound();
            if (appUser?.ClientId != contract.ClientId) return Forbid();

            if (!ModelState.IsValid)
            {
                ViewBag.Contract = contract;
                return View("ClientCreate", request);
            }

            if (contract.SignedAgreementPath == null)
            {
                TempData["Error"] = "You must upload your signed agreement before creating service requests.";
                return RedirectToAction("Details", "Contracts", new { id = request.ContractId });
            }

            if (contract.Status == ContractStatus.Expired || contract.Status == ContractStatus.OnHold)
            {
                TempData["Error"] = $"Cannot create a service request for a {contract.Status} contract.";
                return RedirectToAction("MyContracts", "Contracts");
            }

            request.CostZAR = await _currency.ConvertAsync(request.CostUSD);
            await _requests.AddAsync(request);

            // State Pattern + Observer: if contract is Draft, activate it now that a request is made
            await _contractService.ActivateOnServiceRequestAsync(request.ContractId);

            TempData["Success"] = $"Service request submitted! Your contract is now Active. Cost: R{request.CostZAR:N2}";
            return RedirectToAction("MyContracts", "Contracts");
        }

        // GET RATE (LogisticsManager + Client)
        [Authorize(Roles = "LogisticsManager,Client")]
        public async Task<IActionResult> GetRate(decimal amountUSD)
        {
            var zarAmount = await _currency.ConvertAsync(amountUSD);
            var rate = await _currency.GetUsdToZarRateAsync();
            return Json(new { zarAmount, rate });
        }

        // VERIFY RATE (LogisticsManager only) 
        [Authorize(Roles = "LogisticsManager")]
        public async Task<IActionResult> VerifyRates()
        {
            var requests = await _requests.GetAllAsync();
            var currentRate = await _currency.GetUsdToZarRateAsync();
            ViewBag.CurrentRate = currentRate;
            return View(requests);
        }
    }
}
