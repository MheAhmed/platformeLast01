using Microsoft.EntityFrameworkCore;
using NeoEvaluation.API.Models;

namespace NeoEvaluation.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        
        public DbSet<InscriptionsEntreprise> InscriptionsEntreprises { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<TokensActivation> TokensActivation { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Campagne> Campagnes { get; set; }
        public DbSet<Examen> Examens { get; set; }
         public DbSet<ModuleExamen> ModuleExamens { get; set; }
    public DbSet<OptionSecurite> OptionSecurites { get; set; }
    public DbSet<Planning> Plannings { get; set; }
    public DbSet<Invitation> Invitations { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    }
}