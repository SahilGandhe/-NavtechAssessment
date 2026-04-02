namespace NavtechAssessment.Core.DTOs
{
    public class SaveConfigRequestDto
    {
        public string? EntityName { get; set; }
        public List<SaveFieldDto>? Fields { get; set; }
    }

    public class SaveFieldDto
    {
        public string? Field { get; set; }
        public bool? IsRequired { get; set; }
        public int? MaxLength { get; set; }
    }
}