using Moq;
using Xunit;
using FluentAssertions;
using SeamLessTodoAPI.Services;
using System.Threading.Tasks;
using SeamLessTodoAPI.Model;
using SeamLessTodoAPI.DTOs;

namespace SeamLessTodoAPI.Tests.External
{
    public class ExternalServiceTests
    {
        private readonly Mock<IExternalService> _mockExternalService;

        public ExternalServiceTests()
        {
            _mockExternalService = new Mock<IExternalService>();
        }

        [Fact]
        public async Task FetchWeatherAsync_Should_Return_WeatherData()
        {
            // Arrange
            var latitude = 50.0;
            var longitude = -1.0;
            var weather = new WeatherDto { Condition = "Sunny", Temperature = 25 };
            _mockExternalService.Setup(service => service.FetchWeatherAsync(latitude, longitude)).ReturnsAsync(weather);

            // Act
            var result = await _mockExternalService.Object.FetchWeatherAsync(latitude, longitude);

            // Assert
            result.Should().NotBeNull();
            result.Condition.Should().Be("Sunny");
            result.Temperature.Should().Be(25);
        }

        [Fact]
        public async Task FetchWeatherAsync_Should_Handle_Null_Values()
        {
            // Arrange
            var latitude = 50.0;
            var longitude = -1.0;
            _mockExternalService.Setup(service => service.FetchWeatherAsync(latitude, longitude)).ReturnsAsync((WeatherDto)null);

            // Act
            var result = await _mockExternalService.Object.FetchWeatherAsync(latitude, longitude);

            // Assert
            result.Should().BeNull();
        }
    }
}
