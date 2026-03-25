namespace NeoEvaluation.API.DTOs
{
    public class SuperAdminStatsDto
    {
        public int TotalUtilisateurs { get; set; }
        public int TotalEntreprises { get; set; }
        public int DemandesEnAttente { get; set; }
        public int SessionsActives { get; set; } // Pour le chart IA
    }
}
