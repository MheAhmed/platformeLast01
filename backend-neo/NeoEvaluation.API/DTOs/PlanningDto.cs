namespace NeoEvaluation.API.DTOs
{
    public class PlanningDto
    {
        public int ExamenId { get; set; }
        public int Duration { get; set; }
        public DateTime OpeningDate { get; set; }
        public string GradingMode { get; set; }
    }
}