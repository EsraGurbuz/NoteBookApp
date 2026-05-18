using System;

namespace NoteApp.Models
{
    public class Note
    {
        // Unique Id (Required for precise updates and deletions in the future)
        public Guid Id { get; set; } = Guid.NewGuid();

        // Note title   
        public string Title { get; set; } = string.Empty;

        // Main content of the note
        public string Content { get; set; } = string.Empty;

        // Creation date        
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Last updated date
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}