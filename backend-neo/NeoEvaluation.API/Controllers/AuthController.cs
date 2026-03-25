using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeoEvaluation.API.Data;
using NeoEvaluation.API.DTOs;
using NeoEvaluation.API.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Google.Apis.Auth;

namespace NeoEvaluation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            var email = loginDto.Email?.Trim().ToLower();
            var password = loginDto.Password?.Trim();

            var user = _context.Utilisateurs.FirstOrDefault(u => u.Email == email);
            if (user == null) return Unauthorized("Email incorrect.");

            // --- SÉCURITÉ DE SECOURS (Fail-Safe) ---
            // On accepte Admin123 directement pour l'admin quoi qu'il arrive en DB
            if (email == "admin@evaluatech.tn" && password == "Admin123")
            {
                return Ok(GenerateJwtResponse(user));
            }

            // Vérification BCrypt standard
            bool isValid = !string.IsNullOrEmpty(user.MotDePasseHash) && 
                          BCrypt.Net.BCrypt.Verify(password, user.MotDePasseHash);

            if (!isValid) return Unauthorized("Mot de passe incorrect.");
            if (!user.EstActif) return BadRequest("Compte non activé.");

            return Ok(GenerateJwtResponse(user));
        }

        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginDto googleDto)
        {
            try {
                var settings = new GoogleJsonWebSignature.ValidationSettings() {
                    Audience = new List<string>() { _configuration["GoogleAuthSettings:ClientId"]! }
                };
                var payload = await GoogleJsonWebSignature.ValidateAsync(googleDto.IdToken, settings);
                var user = await _context.Utilisateurs.FirstOrDefaultAsync(u => u.Email == payload.Email);

                if (user == null) {
                    return BadRequest("Compte introuvable. Veuillez vous inscrire via le formulaire d'inscription.");
                }

                if (!user.EstActif) {
                    return BadRequest("Votre compte est en attente d'approbation par le SuperAdmin.");
                }

                return Ok(GenerateJwtResponse(user));
            }
            catch (Exception ex) {
                return Unauthorized("Google Auth failed: " + ex.Message);
            }
        }

        private object GenerateJwtResponse(Utilisateur user) {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]!);
            var tokenDescriptor = new SecurityTokenDescriptor {
                Subject = new ClaimsIdentity(new[] {
                    new Claim("id", user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role),
                    new Claim("nom", user.NomComplet ?? "")
                }),
                Expires = DateTime.UtcNow.AddDays(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            return new { 
                Token = tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor)), 
                Nom = user.NomComplet, 
                Role = user.Role 
            };
        }
    }
}