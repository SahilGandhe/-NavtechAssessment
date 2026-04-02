namespace NavtechAssessment.Infrastructure.Models
{
    public class EntityConfiguration
    {
        public int Id { get; set; }
        public string? EntityName { get; set; }
        public string? FieldName { get; set; }
        public bool? IsRequired { get; set; }
        public int? MaxLength { get; set; }
        public string? FieldSource { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}