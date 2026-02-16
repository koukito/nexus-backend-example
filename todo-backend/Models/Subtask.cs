using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoBackend.Models
{
    public class Subtask
    {
        public int Id { get; set; }

        [Required]
        public int TodoId { get; set; }

        [Required]
        [StringLength(500)]
        public string Text { get; set; } = string.Empty;

        public bool Complete { get; set; } = false;

        [Required]
        public int Order { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        [ForeignKey("TodoId")]
        public Todo Todo { get; set; } = null!;
    }
}