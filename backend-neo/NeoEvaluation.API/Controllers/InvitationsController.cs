using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeoEvaluation.API.Data;
using NeoEvaluation.API.Models;
using NeoEvaluation.API.DTOs;

namespace NeoEvaluation.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvitationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InvitationsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/invitations
        [HttpGet]
        public async Task<IActionResult> GetInvitations()
        {
            var list = await _context.Invitations
                .OrderByDescending(i => i.DateEnvoi)
                .ToListAsync();
            return Ok(list);
        }

        // POST: api/invitations/envoyer
        [HttpPost("envoyer")]
        public async Task<IActionResult> EnvoyerInvitation([FromBody] InvitationDto dto)
        {
            if (string.IsNullOrEmpty(dto.Email)) return BadRequest("Email requis.");

            // Vérifier si déjà invité
            var existe = await _context.Invitations.AnyAsync(i => i.Email == dto.Email);
            if (existe) return BadRequest("Une invitation a déjà été envoyée à cet email.");

            var invitation = new Invitation
            {
                Email = dto.Email,
                CampagneNom = dto.Campaign,
                Statut = "En attente",
                DateEnvoi = DateTime.UtcNow
            };

            _context.Invitations.Add(invitation);
            await _context.SaveChangesAsync();

            // ICI : Tu pourrais appeler ton service d'email (SendGrid) 
            // pour envoyer le lien : https://monsite.tn/activer?token=invitation.Token

            return Ok(new { 
                message = "Invitation enregistrée et envoyée !", 
                invitation 
            });
        }
    }
}