using Microsoft.AspNetCore.Mvc;
using NeoEvaluation.API.Data; // Assure-toi que le chemin est correct
using NeoEvaluation.API.Models;
using Microsoft.EntityFrameworkCore;

namespace NeoEvaluation.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExamensController : ControllerBase
    {
        private readonly AppDbContext _context;

        // On injecte la base de données ici
        public ExamensController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("publier")]
        public async Task<IActionResult> PublierExamen([FromBody] ExamenDto data)
        {
            if (data == null || data.ExamStructure == null || data.ExamStructure.Count == 0)
            {
                return BadRequest("La structure de l'examen est vide.");
            }

            try 
            {
                // 1. Création de l'objet Examen (Entité)
                var nouvelExamen = new Examen
                {
                    Titre = "Examen du " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                    DateCreation = DateTime.UtcNow,
                    
                    // Mapping des Modules
                    Modules = data.ExamStructure.Select((m, index) => new ModuleExamen
                    {
                        Nom = m.Name,
                        Type = m.Type,
                        Icone = m.Icon,
                        Couleur = m.Color,
                        NombreQuestions = m.QCount,
                        Points = m.Points,
                        Ordre = index
                    }).ToList(),

                    // Mapping des Options de Sécurité
                    OptionsSecurite = data.SecurityOptions.Select(s => new OptionSecurite
                    {
                        Titre = s.Title,
                        EstActif = s.Active
                    }).ToList()
                };

                // 2. ENREGISTREMENT RÉEL DANS LA BASE
                _context.Examens.Add(nouvelExamen);
                await _context.SaveChangesAsync(); // C'est cette ligne qui écrit dans PostgreSQL

                return Ok(new { 
                    Success = true, 
                    Message = "L'examen a été enregistré dans la base de données !",
                    Id = nouvelExamen.Id 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne : {ex.Message}");
            }
        }
    }
}