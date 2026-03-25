using System.ComponentModel.DataAnnotations;

namespace NeoEvaluation.API.Models
{
    public class AuditLog
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Action { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string Details { get; set; } = string.Empty;
        public string Severity { get; set; } = "Info"; // Info, Warning, Error
    }
}
