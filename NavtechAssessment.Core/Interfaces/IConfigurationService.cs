using NavtechAssessment.Core.DTOs;

namespace NavtechAssessment.Core.Interfaces
{
    public interface IConfigurationService
    {
        Task<List<EntityConfigDto>> GetConfigurationAsync(string entity);
        Task<int> SaveConfigurationAsync(List<SaveConfigRequestDto> request);
    }
}