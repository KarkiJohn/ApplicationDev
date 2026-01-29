using System.ComponentModel.DataAnnotations;

namespace personal_Journel.Models
{
    public class Mood
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Emoji { get; set; } = "😐"; // Default emoji

        public string ColorCode { get; set; } = "#808080"; // Hex code

        public string Category { get; set; } = "Neutral"; // Positive, Neutral, Negative
    }
}
