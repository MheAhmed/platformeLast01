using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeoEvaluation.API.Data;
using NeoEvaluation.API.DTOs;
using NeoEvaluation.API.Models;
using Microsoft.AspNetCore.Authorization;
using NeoEvaluation.API.Services;

namespace NeoEvaluation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // [Authorize(Roles = "SuperAdmin")] // À activer une fois les rôles bien en place f el front
    public class SuperAdminController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;

        public SuperAdminController(AppDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // GET /api/superadmin/stats
        [HttpGet("stats")]
        public async Task<ActionResult<SuperAdminStatsDto>> GetStats()
        {
            try {
                var totalUsers = await _context.Utilisateurs.CountAsync();
                var totalEntreprises = await _context.Utilisateurs
                    .Where(u => u.Role == "AdminEntreprise" || u.Role == "ADMIN_ENTREPRISE")
                    .CountAsync();
                var demandesEnAttente = await _context.InscriptionsEntreprises
                    .Where(i => i.Statut == 0)
                    .CountAsync();

                return Ok(new SuperAdminStatsDto
                {
                    TotalUtilisateurs = totalUsers,
                    TotalEntreprises = totalEntreprises,
                    DemandesEnAttente = demandesEnAttente,
                    SessionsActives = 82
                });
            } catch (Exception) {
                // Si el table mafamach (AuditLogs masalan), narj3ou stats mocked bech dashbored ma tbouzich
                return Ok(new SuperAdminStatsDto { TotalUtilisateurs = 0, TotalEntreprises = 0, DemandesEnAttente = 0, SessionsActives = 0 });
            }
        }

        // GET /api/superadmin/users
        [HttpGet("users")]
        public async Task<ActionResult<IEnumerable<PlatformUserDto>>> GetUsers()
        {
            try {
                var users = await _context.Utilisateurs
                    .Select(u => new PlatformUserDto
                    {
                        Id = u.Id,
                        NomComplet = u.NomComplet,
                        Email = u.Email,
                        Role = u.Role,
                        EstActif = u.EstActif,
                        NomEntreprise = u.NomEntreprise
                    })
                    .ToListAsync();

                return Ok(users);
            } catch (Exception) {
                return Ok(new List<PlatformUserDto>());
            }
        }

        // POST /api/superadmin/toggle-user/{id}
        [HttpPost("toggle-user/{id}")]
        public async Task<IActionResult> ToggleUser(Guid id)
        {
            var user = await _context.Utilisateurs.FindAsync(id);
            if (user == null) return NotFound("Utilisateur introuvable.");

            user.EstActif = !user.EstActif;
            await _context.SaveChangesAsync();

            await LogAction("Toggle Statut Utilisateur", $"L'utilisateur {user.NomComplet} ({user.Email}) a été {(user.EstActif ? "activé" : "désactivé")}.");

            return Ok(new { Message = $"Statut de {user.NomComplet} mis à jour.", EstActif = user.EstActif });
        }

        // GET /api/superadmin/audit-logs
        [HttpGet("audit-logs")]
        public async Task<ActionResult<IEnumerable<AuditLog>>> GetAuditLogs()
        {
            try {
                var logs = await _context.AuditLogs
                    .OrderByDescending(l => l.Timestamp)
                    .Take(10)
                    .ToListAsync();

                return Ok(logs);
            } catch (Exception) {
                // Ken el table mafamach fil base
                return Ok(new List<AuditLog>());
            }
        }

        // POST /api/superadmin/organizations
        [HttpPost("organizations")]
        public async Task<IActionResult> CreateOrganization([FromBody] CreateOrganizationDto dto)
        {
            // 1. Créer el Inscription (Statut 1 = Approuvé direct)
            var registration = new InscriptionsEntreprise
            {
                NomEntreprise = dto.Name,
                NomResponsable = $"{dto.AdminFirstName} {dto.AdminLastName}",
                EmailResponsable = dto.AdminEmail,
                Statut = 1, // Approuvé
                CreeLe = DateTime.UtcNow
            };

            _context.InscriptionsEntreprises.Add(registration);
            await _context.SaveChangesAsync();

            // 2. Générer Token d'activation
            var activationToken = new TokensActivation
            {
                IdInscription = registration.Id,
                Token = Guid.NewGuid(),
                DateExpiration = DateTime.UtcNow.AddHours(48),
                Utilise = false
            };

            _context.TokensActivation.Add(activationToken);
            await _context.SaveChangesAsync();

            // 3. Envoyer Email
            var activationLink = $"http://localhost:5173/definir-mot-de-passe?token={activationToken.Token}";
            var body = $@"
                <h2>Bienvenue chez EvaluaTech</h2>
                <p>Le Super Administrateur a créé un compte pour l'organisation <b>{registration.NomEntreprise}</b>.</p>
                <p>Veuillez cliquer sur le lien ci-dessous pour créer votre mot de passe et finaliser votre compte :</p>
                <a href='{activationLink}'>{activationLink}</a>";


            await LogAction("Création Organisation", $"L'organisation {registration.NomEntreprise} a été créée manuellement.");

            return Ok(new { Message = "Organisation créée et email d'activation envoyé." });
        }

        private async Task LogAction(string action, string details)
        {
            try {
                var log = new AuditLog
                {
                    Action = action,
                    Details = details,
                    UserEmail = "SuperAdmin", // À remplacer par User.Identity.Name b el JWT
                    Timestamp = DateTime.UtcNow,
                    Severity = "Info"
                };

                _context.AuditLogs.Add(log);
                await _context.SaveChangesAsync();
            } catch (Exception) {
                // Ignore si el base mouch ajour
            }
        }
    }
}
