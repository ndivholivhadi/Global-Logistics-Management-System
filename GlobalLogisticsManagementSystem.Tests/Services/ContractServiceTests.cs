using Microsoft.AspNetCore.Identity;
using Moq;
using GlobalLogisticsManagementSystem.DesignPatterns.Events;
using GlobalLogisticsManagementSystem.DesignPatterns.Repositories;
using GlobalLogisticsManagementSystem.Models;
using GlobalLogisticsManagementSystem.Services;
using System.Collections.Generic;
using Xunit;

namespace GlobalLogisticsManagementSystem.Tests.Services
{
    public class ContractServiceTests
    {
        private readonly ContractService _service;
        private readonly Mock<IContractRepository> _mockContractRepo;
        private readonly Mock<INotificationRepository> _mockNotificationRepo;

        public ContractServiceTests()
        {
            // Mock Contract Repository
            _mockContractRepo = new Mock<IContractRepository>();

            // Mock Notification Repository
            _mockNotificationRepo = new Mock<INotificationRepository>();

            // Mock UserManager<ApplicationUser>
            var store = new Mock<IUserStore<ApplicationUser>>();

            var userManager = new UserManager<ApplicationUser>(
                store.Object,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null
            );

            // Create NotificationService with dependencies
            var notificationService = new NotificationService(
                _mockNotificationRepo.Object,
                userManager
            );

            // Empty event handlers list
            var handlers =
                new List<IEventHandler<ContractExpiredEvent>>();

            // Create ContractService
            _service = new ContractService(
                _mockContractRepo.Object,
                handlers,
                notificationService
            );
        }

        [Fact]
        public void Service_Should_Be_Created()
        {
            Assert.NotNull(_service);
        }
    }
}