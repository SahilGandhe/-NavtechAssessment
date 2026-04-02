namespace NavtechAssessment.Core.DTOs
{
    public class EntityConfigDto
    {
        public string? EntityName { get; set; }
        public List<FieldConfigDto>? Fields { get; set; }
    }

    public class FieldConfigDto
    {
        public string? Field { get; set; }
        public bool? IsRequired { get; set; }
        public int? MaxLength { get; set; }
        public string? Source { get; set; }
    }
}