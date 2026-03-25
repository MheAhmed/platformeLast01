namespace NeoEvaluation.API.DTOs
{
    public class CreateOrganizationDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Domain { get; set; }
        public string? Industry { get; set; }
        public string? Website { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? ZipCode { get; set; }
        public string? Address { get; set; }
        public string? Description { get; set; }

        public string AdminFirstName { get; set; } = string.Empty;
        public string AdminLastName { get; set; } = string.Empty;
        public string AdminEmail { get; set; } = string.Empty;
        public string? AdminPhone { get; set; }
    }
}
