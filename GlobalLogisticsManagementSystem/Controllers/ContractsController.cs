using GlobalLogisticsManagementSystem.DesignPatterns.Repositories;
using GlobalLogisticsManagementSystem.Models;
using GlobalLogisticsManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GlobalLogisticsManagementSystem.Controllers
{
    [Authorize]
    public class ContractsController : Controller
    {
        private readonly IContractRepository _contracts;
        private readonly IClientRepository _clients;
        private readonly ContractService _contractService;
        private readonly IWebHostEnvironment _env;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly INotificationRepository _notifications;

        public ContractsController(
            IContractRepository contracts,
            IClientRepository clients,
            ContractService contractService,
            IWebHostEnvironment env,
            UserManager<ApplicationUser> userManager,
            INotificationRepository notifications)
        {
            _contracts = contracts;
            _clients = clients;
            _contractService = contractService;
            _env = env;
            _userManager = userManager;
            _notifications = notifications;
        }

        //INDEX (LogisticsManager only) 
        [Authorize(Roles = "LogisticsManager")]
        public async Task<IActionResult> Index(DateTime? from, DateTime? to, ContractStatus? status)
        {
            var contracts = await _contracts.SearchAsync(from, to, status);
            ViewBag.From = from?.ToString("yyyy-MM-dd");
            ViewBag.To = to?.ToString("yyyy-MM-dd");
            ViewBag.Status = status;
            ViewBag.StatusOptions = new SelectList(Enum.GetValues<ContractStatus>());


            var userId = _userManager.GetUserId(User)!;
            var unread = await _notifications.GetUnreadForUserAsync(userId);
            ViewBag.UnreadNotifications = unread.ToList();

            return View(contracts);
        }

        // MY CONTRACTS (Client role only)
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> MyContracts()
        {
            var appUser = await _userManager.GetUserAsync(User);

            if (appUser?.ClientId == null)
            {
                TempData["Error"] = "Your account is not linked to a client record. Contact your logistics manager.";
                return RedirectToAction("Index", "Home");
            }

            var allContracts = await _contracts.SearchAsync(null, null, null);
            var myContracts = allContracts
                .Where(c => c.ClientId == appUser.ClientId)
                .ToList();

            // Load unread notifications for this client
            var unread = await _notifications.GetUnreadForUserAsync(appUser.Id);
            ViewBag.UnreadNotifications = unread.ToList();

            return View(myContracts);
        }

        // DETAILS

        public async Task<IActionResult> Details(int id)
        {
            var contract = await _contracts.GetByIdAsync(id);
            if (contract == null) return NotFound();

            // Clients can only view their own contracts
            if (User.IsInRole("Client"))
            {
                var appUser = await _userManager.GetUserAsync(User);
                if (appUser?.ClientId != contract.ClientId)
                    return Forbid();
            }

            return View(contract);
        }

        // CREATE (LogisticsManager only) sends the contract (template) to a client ──
        [Authorize(Roles = "LogisticsManager")]
        public async Task<IActionResult> Create()
        {
            await PopulateClientsDropdownAsync();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "LogisticsManager")]
        public async Task<IActionResult> Create(Contract contract, IFormFile? contractTemplate)
        {
            if (!ModelState.IsValid)
            {
                await PopulateClientsDropdownAsync();
                return View(contract);
            }

            // Admin uploads the contract template PDF for the client to download and sign
            if (contractTemplate != null)
            {
                try
                {
                    contract.SignedAgreementPath = await SaveAgreementFileAsync(contractTemplate);
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                    await PopulateClientsDropdownAsync();
                    return View(contract);
                }
            }

            // New contracts always start as Pending (awaiting client signature)
            // We reuse Draft status to mean "sent to client, awaiting signature"
            contract.Status = ContractStatus.Draft;

            await _contracts.AddAsync(contract);
            TempData["Success"] = "Contract sent to client successfully.";
            return RedirectToAction(nameof(Index));
        }

        // EDIT (LogisticsManager only) 
        [Authorize(Roles = "LogisticsManager")]
        public async Task<IActionResult> Edit(int id)
        {
            var contract = await _contracts.GetByIdAsync(id);
            if (contract == null) return NotFound();
            await PopulateClientsDropdownAsync();
            return View(contract);
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "LogisticsManager")]
        public async Task<IActionResult> Edit(int id, Contract contract, IFormFile? contractTemplate)
        {
            if (id != contract.Id) return BadRequest();
            if (!ModelState.IsValid)
            {
                await PopulateClientsDropdownAsync();
                return View(contract);
            }

            if (contractTemplate != null)
            {
                try
                {
                    contract.SignedAgreementPath = await SaveAgreementFileAsync(contractTemplate);
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                    await PopulateClientsDropdownAsync();
                    return View(contract);
                }
            }

            await _contracts.UpdateAsync(contract);
            TempData["Success"] = "Contract updated.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // CLIENT UPLOADS SIGNED AGREEMENT 
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> UploadSigned(int id, IFormFile signedAgreement)
        {
            var contract = await _contracts.GetByIdAsync(id);
            if (contract == null) return NotFound();

            var appUser = await _userManager.GetUserAsync(User);
            if (appUser?.ClientId != contract.ClientId)
                return Forbid();

            if (signedAgreement == null || signedAgreement.Length == 0)
            {
                TempData["Error"] = "Please select a PDF file to upload.";
                return RedirectToAction(nameof(Details), new { id });
            }

            string path;
            try
            {
                path = await SaveAgreementFileAsync(signedAgreement);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Details), new { id });
            }


            await _contractService.RecordSignedUploadAsync(id, path, appUser.FullName);

            TempData["Success"] = "Signed agreement uploaded successfully. The logistics manager has been notified.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // TRANSITION (LogisticsManager only) 
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "LogisticsManager")]
        public async Task<IActionResult> Transition(int id, ContractStatus newStatus)
        {
            try
            {
                await _contractService.TransitionStatusAsync(id, newStatus);
                TempData["Success"] = $"Contract moved to {newStatus}.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // DOWNLOAD (LogisticsManager + Client only) 
        [Authorize(Roles = "LogisticsManager,Client")]
        public async Task<IActionResult> Download(int id)
        {
            var contract = await _contracts.GetByIdAsync(id);
            if (contract?.SignedAgreementPath == null) return NotFound();

            // Clients can only download their own agreements
            if (User.IsInRole("Client"))
            {
                var appUser = await _userManager.GetUserAsync(User);
                if (appUser?.ClientId != contract.ClientId)
                    return Forbid();
            }

            var fullPath = Path.Combine(_env.WebRootPath, contract.SignedAgreementPath);
            if (!System.IO.File.Exists(fullPath)) return NotFound();

            return PhysicalFile(fullPath, "application/pdf", Path.GetFileName(fullPath));
        }

        // MARK NOTIFICATION READ (AJAX) 
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkNotificationRead(int notificationId)
        {
            await _notifications.MarkReadAsync(notificationId);
            return Ok();
        }

        // MARK ALL NOTIFICATIONS READ
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllNotificationsRead()
        {
            var userId = _userManager.GetUserId(User)!;
            await _notifications.MarkAllReadForUserAsync(userId);
            TempData["Success"] = "All notifications marked as read.";
            return RedirectBack();
        }


        private async Task PopulateClientsDropdownAsync()
        {
            var clients = await _clients.GetAllAsync();
            ViewBag.Clients = new SelectList(clients, "Id", "Name");
        }

        private async Task<string> SaveAgreementFileAsync(IFormFile file)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (ext != ".pdf")
                throw new InvalidOperationException("Only PDF files are allowed for agreements.");

            var safeName = $"{Guid.NewGuid()}{ext}";
            var folder = Path.Combine(_env.WebRootPath, "uploads", "agreements");
            Directory.CreateDirectory(folder);

            var fullPath = Path.Combine(folder, safeName);
            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return Path.Combine("uploads", "agreements", safeName);
        }

        private IActionResult RedirectBack()
        {
            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
                return Redirect(referer);
            return RedirectToAction(nameof(Index));
        }
   
        }
    
    }