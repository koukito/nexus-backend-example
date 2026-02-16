using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TodoBackend.Models
{
    public class Todo
    {
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        public string Text { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }

        [Required]
        [StringLength(10)]
        public string Priority { get; set; } = "Medium"; // "High", "Medium", "Low"

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public ICollection<Subtask> Subtasks { get; set; } = new List<Subtask>();
    }
}