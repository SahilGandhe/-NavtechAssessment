using Microsoft.AspNetCore.Mvc;

namespace NavtechAssessment.MockSource.Controllers
{
    [ApiController]
    public class FieldsController : ControllerBase
    {
        private static readonly Dictionary<string, List<string>> _defaultFields = new()
        {
            { "product", new() { "Field1","Field2","Field3","Field4","Field5" } },
            { "order",   new() { "Field1","Field2","Field3" } }
        };

        private static readonly Dictionary<string, List<string>> _customFields = new()
        {
            { "product", new() { "CField1","CField2","CField3" } },
            { "order",   new() { "CField1","CField2" } }
        };

        [HttpGet("api/defaultfields/{entity}")]
        public IActionResult GetDefaultFields(string entity)
        {
            var key = entity.ToLower();
            if (!_defaultFields.ContainsKey(key))
                return NotFound($"No default fields for entity: {entity}");
            return Ok(_defaultFields[key]);
        }

        [HttpGet("api/customfields/{entity}")]
        public IActionResult GetCustomFields(string entity)
        {
            var key = entity.ToLower();
            if (!_customFields.ContainsKey(key))
                return NotFound($"No custom fields for entity: {entity}");
            return Ok(_customFields[key]);
        }
    }
}