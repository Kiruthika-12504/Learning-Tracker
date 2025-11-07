using System.ComponentModel.DataAnnotations;

namespace BlazorApp3.Models
{
    public class LearningEntry
    {
        public string Username { get; set; } = "";
        public DateOnly Date { get; set; }
        public string Topic { get; set; } = "";

        [Range(1, int.MaxValue, ErrorMessage = "Duration must be at least 1 minute.")]
        public int DurationMinutes { get; set; }
        public string Notes { get; set; } = "";
        public string? Tags { get; set; }
        public string? Mood { get; set; }
        public string? LearningType { get; set; }
        public List<EditableFieldModel> EditableNotes { get; set; } = new();
        public List<EditableFieldModel> EditableTags { get; set; } = new();

    }
}