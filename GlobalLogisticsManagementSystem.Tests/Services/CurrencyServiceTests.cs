using Moq;
using GlobalLogisticsManagementSystem.DesignPatterns.Strategies;
using GlobalLogisticsManagementSystem.Services;
using System.Net.Http;
using Xunit;

namespace GlobalLogisticsManagementSystem.Tests.Services
{
    public class CurrencyServiceTests
    {
        private readonly CurrencyService _service;
        private readonly Mock<ICurrencyConversionStrategy> _mockStrategy;

        public CurrencyServiceTests()
        {
            var httpClient = new HttpClient();

            _mockStrategy = new Mock<ICurrencyConversionStrategy>();

            _service = new CurrencyService(
                httpClient,
                _mockStrategy.Object);
        }

        [Fact]
        public void Example_Test()
        {
            Assert.NotNull(_service);
        }


        [Fact]
        public void ConvertUsdToZar_ValidInput_ReturnsCorrectValue()
        {
            // Arrange
            decimal usd = 100;
            decimal rate = 18.50m;

            // Act
            decimal result = _service.ConvertUsdToZar(usd, rate);

            // Assert
            Assert.Equal(1850m, result);
        }

        [Fact]
        public void ConvertUsdToZar_NegativeUsd_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                _service.ConvertUsdToZar(-10, 18.5m));
        }

        [Fact]
        public void ConvertUsdToZar_ZeroRate_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                _service.ConvertUsdToZar(100, 0));
        }
    }
}