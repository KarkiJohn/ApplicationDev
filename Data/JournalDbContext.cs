using Microsoft.EntityFrameworkCore;
using personal_Journel.Models;

namespace personal_Journel.Data
{
    public class JournalDbContext : DbContext
    {
        public JournalDbContext(DbContextOptions<JournalDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<JournalEntry> JournalEntries { get; set; }
        public DbSet<Mood> Moods { get; set; }
        public DbSet<Tag> Tags { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configure JournalEntry -> PrimaryMood
            modelBuilder.Entity<JournalEntry>()
                .HasOne(j => j.PrimaryMood)
                .WithMany()
                .HasForeignKey(j => j.PrimaryMoodId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure JournalEntry -> SecondaryMoods (Many-to-Many)
            modelBuilder.Entity<JournalEntry>()
                .HasMany(j => j.SecondaryMoods)
                .WithMany()
                .UsingEntity(j => j.ToTable("JournalEntrySecondaryMoods"));

            // Seed extended moods
            modelBuilder.Entity<Mood>().HasData(
                // Positive
                new Mood { Id = 1, Name = "Happy", Emoji = "😊", ColorCode = "#FFD700", Category = "Positive" },
                new Mood { Id = 2, Name = "Excited", Emoji = "🤩", ColorCode = "#FF4500", Category = "Positive" },
                new Mood { Id = 3, Name = "Grateful", Emoji = "🙏", ColorCode = "#00FF7F", Category = "Positive" },
                new Mood { Id = 4, Name = "Confident", Emoji = "😎", ColorCode = "#4169E1", Category = "Positive" },
                new Mood { Id = 5, Name = "Relaxed", Emoji = "😌", ColorCode = "#98FB98", Category = "Positive" },

                // Neutral
                new Mood { Id = 6, Name = "Calm", Emoji = "😐", ColorCode = "#A9A9A9", Category = "Neutral" },
                new Mood { Id = 7, Name = "Thoughtful", Emoji = "🤔", ColorCode = "#B0C4DE", Category = "Neutral" },
                new Mood { Id = 8, Name = "Curious", Emoji = "🧐", ColorCode = "#ADD8E6", Category = "Neutral" },
                new Mood { Id = 9, Name = "Nostalgic", Emoji = "🌅", ColorCode = "#D8BFD8", Category = "Neutral" },
                new Mood { Id = 10, Name = "Bored", Emoji = "😑", ColorCode = "#D3D3D3", Category = "Neutral" },

                // Negative
                new Mood { Id = 11, Name = "Sad", Emoji = "😢", ColorCode = "#4682B4", Category = "Negative" },
                new Mood { Id = 12, Name = "Angry", Emoji = "😠", ColorCode = "#DC143C", Category = "Negative" },
                new Mood { Id = 13, Name = "Stressed", Emoji = "😫", ColorCode = "#FF6347", Category = "Negative" },
                new Mood { Id = 14, Name = "Lonely", Emoji = "😔", ColorCode = "#708090", Category = "Negative" },
                new Mood { Id = 15, Name = "Anxious", Emoji = "😟", ColorCode = "#4B0082", Category = "Negative" }
            );
        }
    }
}
