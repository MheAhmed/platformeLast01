using System;
using System.ComponentModel.DataAnnotations;

namespace NeoEvaluation.API.Models
{
    public class Campagne
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Position { get; set; } = string.Empty;

        private DateTime? _deadline;
        public DateTime? Deadline
        {
            get => _deadline;
            set => _deadline = value.HasValue 
                ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc) 
                : null;
        }

        public string Status { get; set; } = "Active";

        public int Candidates { get; set; } = 0;

        public double AvgScore { get; set; } = 0;

        public int Progress { get; set; } = 0;
    }
}