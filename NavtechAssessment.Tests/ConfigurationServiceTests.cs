using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using NavtechAssessment.Core.DTOs;
using NavtechAssessment.Core.Interfaces;
using NavtechAssessment.Infrastructure.Services;

namespace NavtechAssessment.Tests
{
    public class ConfigurationServiceTests
    {
        private readonly Mock<IConfigurationRepository> _repoMock;
        private readonly Mock<IHttpClientFactory> _httpMock;
        private readonly Mock<IConfiguration> _configMock;
        private readonly Mock<ILogger<ConfigurationService>> _loggerMock;

        public ConfigurationServiceTests()
        {
            _repoMock = new Mock<IConfigurationRepository>();
            _httpMock = new Mock<IHttpClientFactory>();
            _configMock = new Mock<IConfiguration>();
            _loggerMock = new Mock<ILogger<ConfigurationService>>();
        }

        [Fact]
        public async Task SaveConfiguration_ThrowsArgumentException_WhenRequestIsEmpty()
        {
            var service = new ConfigurationService(
                _repoMock.Object, _httpMock.Object,
                _configMock.Object, _loggerMock.Object);

            await Assert.ThrowsAsync<ArgumentException>(() =>
                service.SaveConfigurationAsync(new List<SaveConfigRequestDto>()));
        }

        [Fact]
        public async Task SaveConfiguration_ThrowsArgumentException_WhenEntityNameMissing()
        {
            var service = new ConfigurationService(
                _repoMock.Object, _httpMock.Object,
                _configMock.Object, _loggerMock.Object);

            var request = new List<SaveConfigRequestDto>
            {
                new SaveConfigRequestDto
                {
                    EntityName = "",
                    Fields = new List<SaveFieldDto>
                    {
                        new SaveFieldDto { Field = "Field1", IsRequired = true, MaxLength = 10 }
                    }
                }
            };

            await Assert.ThrowsAsync<ArgumentException>(() =>
                service.SaveConfigurationAsync(request));
        }

        [Fact]
        public async Task SaveConfiguration_CallsUpsert_ForEachField()
        {
            _repoMock.Setup(r => r.UpsertAsync(
                It.IsAny<string>(), It.IsAny<string>(),
                It.IsAny<bool?>(), It.IsAny<int?>(), It.IsAny<string?>()))
                .Returns(Task.CompletedTask);

            var service = new ConfigurationService(
                _repoMock.Object, _httpMock.Object,
                _configMock.Object, _loggerMock.Object);

            var request = new List<SaveConfigRequestDto>
            {
                new SaveConfigRequestDto
                {
                    EntityName = "Product",
                    Fields = new List<SaveFieldDto>
                    {
                        new SaveFieldDto { Field = "Field1", IsRequired = true, MaxLength = 10 },
                        new SaveFieldDto { Field = "Field2", IsRequired = false, MaxLength = 50 }
                    }
                }
            };

            var result = await service.SaveConfigurationAsync(request);

            Assert.Equal(2, result);
            _repoMock.Verify(r => r.UpsertAsync(
                It.IsAny<string>(), It.IsAny<string>(),
                It.IsAny<bool?>(), It.IsAny<int?>(), It.IsAny<string?>()), Times.Exactly(2));
        }
    }
}