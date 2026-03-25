using System.ComponentModel.DataAnnotations;

namespace NeoEvaluation.API.Models
{
    public class Invitation
    {
        public int Id { get; set; }
        
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        public string CampagneNom { get; set; } = string.Empty;
        
        public string Statut { get; set; } = "En attente"; // En attente / Activé
        
        public string Token { get; set; } = Guid.NewGuid().ToString(); // Jeton unique pour l'email
        
        public DateTime DateEnvoi { get; set; } = DateTime.UtcNow;
    }
}