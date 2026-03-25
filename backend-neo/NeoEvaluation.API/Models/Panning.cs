using System.ComponentModel.DataAnnotations;

namespace NeoEvaluation.API.Models
{
    public class Planning
    {
        public int Id { get; set; }
        
        [Required]
        public int ExamenId { get; set; } // Lien vers l'examen
        public Examen Examen { get; set; }

        public int DureeMinutes { get; set; }
        public DateTime DateOuverture { get; set; }
        public string ModeNotation { get; set; } // IA, Manuel, Mixte
        
        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    }
}