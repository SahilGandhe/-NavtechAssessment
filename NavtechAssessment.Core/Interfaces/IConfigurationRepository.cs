using NavtechAssessment.Core.DTOs;

namespace NavtechAssessment.Core.Interfaces
{
    public interface IConfigurationRepository
    {
        Task<List<EntityConfigurationDto>> GetByEntityAsync(string entityName);
        Task UpsertAsync(string entityName, string fieldName,
                         bool? isRequired, int? maxLength, string? source);
    }
}