using System.ComponentModel.DataAnnotations;

namespace personal_Journel.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        public string Username { get; set; } = string.Empty;
        
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<JournalEntry> Entries { get; set; } = new List<JournalEntry>();
    }
}
