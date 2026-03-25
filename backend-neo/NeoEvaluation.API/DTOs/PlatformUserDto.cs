namespace NeoEvaluation.API.DTOs
{
    public class PlatformUserDto
    {
        public Guid Id { get; set; }
        public string NomComplet { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool EstActif { get; set; }
        public string? NomEntreprise { get; set; }
    }
}
