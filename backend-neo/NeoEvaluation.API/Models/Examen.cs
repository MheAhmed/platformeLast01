
namespace NeoEvaluation.API.Models
{
    // L'entité principale de l'Examen
    public class Examen
    {
        public int Id { get; set; }
        public string Titre { get; set; } = "Nouvel Examen IA";
        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
        
        // Relation : Un examen possède plusieurs modules (QCM, Code, etc.)
        public List<ModuleExamen> Modules { get; set; } = new();
        
        // Relation : Un examen a plusieurs options de sécurité
        public List<OptionSecurite> OptionsSecurite { get; set; } = new();
    }

    public class ModuleExamen
    {
        public int Id { get; set; }
        public string Nom { get; set; } // ex: "Questions QCM"
        public string Type { get; set; } // ex: "Technique"
        public string Icone { get; set; }
        public string Couleur { get; set; }
        public int NombreQuestions { get; set; }
        public int Points { get; set; }
        public string Difficulte { get; set; } = "Adaptatif";
        public int Ordre { get; set; } // Pour garder l'ordre du canvas
    }

    public class OptionSecurite
    {
        public int Id { get; set; }
        public string Titre { get; set; }
        public bool EstActif { get; set; }
    }
}