using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NavtechAssessment.Core.DTOs;
using NavtechAssessment.Core.Interfaces;

namespace NavtechAssessment.Infrastructure.Services
{
    public class ConfigurationService : IConfigurationService
    {
        private readonly IConfigurationRepository _repo;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;
        private readonly ILogger<ConfigurationService> _logger;

        public ConfigurationService(
            IConfigurationRepository repo,
            IHttpClientFactory httpClientFactory,
            IConfiguration config,
            ILogger<ConfigurationService> logger)
        {
            _repo = repo;
            _httpClientFactory = httpClientFactory;
            _config = config;
            _logger = logger;
        }

        public async Task<List<EntityConfigDto>> GetConfigurationAsync(string entity)
        {
            var client = _httpClientFactory.CreateClient();
            var baseUrl = _config["MockSource:BaseUrl"];

            var source1Fields = new List<string>();
            var source2Fields = new List<string>();

            try
            {
                var res1 = await client.GetAsync($"{baseUrl}/api/defaultfields/{entity}");
                res1.EnsureSuccessStatusCode();
                source1Fields = await res1.Content.ReadFromJsonAsync<List<string>>() ?? new();
            }
            catch (Exception ex) { _logger.LogWarning("Source1 failed: {msg}", ex.Message); }

            try
            {
                var res2 = await client.GetAsync($"{baseUrl}/api/customfields/{entity}");
                res2.EnsureSuccessStatusCode();
                source2Fields = await res2.Content.ReadFromJsonAsync<List<string>>() ?? new();
            }
            catch (Exception ex) { _logger.LogWarning("Source2 failed: {msg}", ex.Message); }

            var mergedFields = source1Fields
                .Select(f => new { FieldName = f, Source = "Source1" })
                .Concat(source2Fields.Select(f => new { FieldName = f, Source = "Source2" }))
                .ToList();

            var dbConfigs = await _repo.GetByEntityAsync(entity);

            var finalFields = mergedFields.Select(mf =>
            {
                var dbEntry = dbConfigs.FirstOrDefault(d =>
                    d.FieldName!.Equals(mf.FieldName, StringComparison.OrdinalIgnoreCase));

                return new FieldConfigDto
                {
                    Field = mf.FieldName,
                    IsRequired = dbEntry?.IsRequired,
                    MaxLength = dbEntry?.MaxLength,
                    Source = mf.Source
                };
            }).ToList();

            return new List<EntityConfigDto>
            {
                new EntityConfigDto { EntityName = entity, Fields = finalFields }
            };
        }

        public async Task<int> SaveConfigurationAsync(List<SaveConfigRequestDto> request)
        {
            if (request == null || !request.Any())
                throw new ArgumentException("Request body cannot be empty.");

            int count = 0;
            foreach (var entity in request)
            {
                if (string.IsNullOrWhiteSpace(entity.EntityName))
                    throw new ArgumentException("EntityName is required.");

                foreach (var field in entity.Fields!)
                {
                    if (string.IsNullOrWhiteSpace(field.Field))
                        throw new ArgumentException("Field name cannot be empty.");

                    await _repo.UpsertAsync(entity.EntityName, field.Field,
                                            field.IsRequired, field.MaxLength, null);
                    count++;
                }
            }
            return count;
        }
    }
}