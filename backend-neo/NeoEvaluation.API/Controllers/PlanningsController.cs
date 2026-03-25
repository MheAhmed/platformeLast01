using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeoEvaluation.API.Data;
using NeoEvaluation.API.Models;
using NeoEvaluation.API.DTOs;

namespace NeoEvaluation.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlanningsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PlanningsController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/plannings/programmer
        [HttpPost("programmer")]
        public async Task<IActionResult> ProgrammerSession([FromBody] PlanningDto dto)
        {
            if (dto == null) return BadRequest("Données invalides.");

            // 1. Vérifier si l'examen existe dans la base
            var examen = await _context.Examens.FindAsync(dto.ExamenId);
            if (examen == null) 
            {
                return NotFound(new { message = $"L'examen avec l'ID {dto.ExamenId} n'existe pas." });
            }

            try
            {
                // 2. Création de l'objet Planning
                var nouveauPlanning = new Planning
                {
                    ExamenId = dto.ExamenId,
                    DureeMinutes = dto.Duration,
                    
                    // FIX POSTGRESQL : Convertir la date en UTC pour éviter l'erreur "Kind=Unspecified"
                    DateOuverture = DateTime.SpecifyKind(dto.OpeningDate, DateTimeKind.Utc),
                    
                    ModeNotation = dto.GradingMode,
                    DateCreation = DateTime.UtcNow
                };

                // 3. Sauvegarde dans la base de données
                _context.Plannings.Add(nouveauPlanning);
                await _context.SaveChangesAsync();

                return Ok(new { 
                    success = true, 
                    message = "Session planifiée avec succès !", 
                    id = nouveauPlanning.Id 
                });
            }
            catch (Exception ex)
            {
                // Log de l'erreur interne
                return StatusCode(500, new { message = "Erreur lors de la sauvegarde", details = ex.Message });
            }
        }

        // GET: api/plannings/calendrier
        // Cette méthode servira à remplir ton calendrier Vue.js
        [HttpGet("calendrier")]
        public async Task<IActionResult> GetCalendrier()
        {
            var sessions = await _context.Plannings
                .Include(p => p.Examen) // Jointure avec la table Examens
                .Select(p => new {
                    id = p.Id,
                    title = p.Examen.Titre,
                    start = p.DateOuverture,
                    duration = p.DureeMinutes,
                    mode = p.ModeNotation
                })
                .ToListAsync();

            return Ok(sessions);
        }

        // DELETE: api/plannings/annuler/5
        [HttpDelete("annuler/{id}")]
        public async Task<IActionResult> AnnulerSession(int id)
        {
            var planning = await _context.Plannings.FindAsync(id);
            if (planning == null) return NotFound();

            _context.Plannings.Remove(planning);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Session annulée." });
        }
    }
}