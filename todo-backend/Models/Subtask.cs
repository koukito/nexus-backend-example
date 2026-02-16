using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoBackend.Models
{
    /// <summary>
    /// Represents a subtask that belongs to a Todo item
    /// </summary>
    public class Subtask
    {
        /// <summary>
        /// Unique identifier for the Subtask
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// Foreign key reference to the parent Todo item
        /// </summary>
        [Required]
        public int TodoId { get; set; }

        /// <summary>
        /// The text description of the subtask
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// Indicates whether the subtask is completed
        /// </summary>
        [Required]
        public bool Complete { get; set; } = false;

        /// <summary>
        /// The order/position of the subtask within the parent Todo
        /// </summary>
        [Required]
        public int Order { get; set; }

        /// <summary>
        /// The timestamp when the subtask was created (UTC)
        /// </summary>
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// The timestamp when the subtask was last updated (UTC)
        /// </summary>
        [Required]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Navigation property to the parent Todo item
        /// </summary>
        [ForeignKey("TodoId")]
        public virtual Todo? Todo { get; set; }
    }
}