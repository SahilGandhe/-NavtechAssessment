using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NavtechAssessment.Core.DTOs;
using NavtechAssessment.Core.Interfaces;
using NavtechAssessment.Infrastructure.Data;

namespace NavtechAssessment.Infrastructure.Repositories
{
    public class ConfigurationRepository : IConfigurationRepository
    {
        private readonly AppDbContext _context;

        public ConfigurationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<EntityConfigurationDto>> GetByEntityAsync(string entityName)
        {
            var results = await _context.EntityConfigurations
                .Where(e => e.EntityName!.ToLower() == entityName.ToLower())
                .ToListAsync();

            return results.Select(e => new EntityConfigurationDto
            {
                EntityName = e.EntityName,
                FieldName = e.FieldName,
                IsRequired = e.IsRequired,
                MaxLength = e.MaxLength,
                FieldSource = e.FieldSource
            }).ToList();
        }

        public async Task UpsertAsync(string entityName, string fieldName,
                                      bool? isRequired, int? maxLength, string? source)
        {
            var parameters = new[]
            {
                new SqlParameter("@p0", entityName),
                new SqlParameter("@p1", fieldName),
                new SqlParameter("@p2", (object?)isRequired ?? DBNull.Value),
                new SqlParameter("@p3", (object?)maxLength ?? DBNull.Value),
                new SqlParameter("@p4", (object?)source ?? DBNull.Value)
            };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC usp_UpsertEntityConfiguration @p0, @p1, @p2, @p3, @p4", parameters);
        }
    }
}