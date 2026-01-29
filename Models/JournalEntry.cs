using System.ComponentModel.DataAnnotations;

namespace personal_Journel.Models
{
    public class JournalEntry
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Category { get; set; } = "General";

        [Required]
        public string Content { get; set; } = string.Empty; // Supports Rich Text / HTML

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Foreign Key for Mood
        // Foreign Key for Primary Mood
        public int? PrimaryMoodId { get; set; }
        public virtual Mood? PrimaryMood { get; set; }

        public virtual ICollection<Mood> SecondaryMoods { get; set; } = new List<Mood>();

        // Foreign Key for User
        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;

        public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();
    }
}
