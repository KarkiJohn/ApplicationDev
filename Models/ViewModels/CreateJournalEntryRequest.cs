using System.ComponentModel.DataAnnotations;

namespace personal_Journel.Models.ViewModels
{
    public class CreateJournalEntryRequest
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public string Category { get; set; } = "General";

        public int? PrimaryMoodId { get; set; }

        public List<int> SecondaryMoodIds { get; set; } = new List<int>();

        public List<string> Tags { get; set; } = new List<string>();
    }
}
