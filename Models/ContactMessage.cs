using System.ComponentModel.DataAnnotations;

namespace EISAdvisors.Web.Models
{
    public class ContactMessage
    {
        public int Id { get; set; }
        [Required, StringLength(100)] public string Name { get; set; } = string.Empty;
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [StringLength(100)] public string? Subject { get; set; }
        [Required, StringLength(4000)] public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
