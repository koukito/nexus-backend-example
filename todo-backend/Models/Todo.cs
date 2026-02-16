using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoBackend.Models
{
    /// <summary>
    /// Represents a Todo item with its properties and related subtasks
    /// </summary>
    public class Todo
    {
        /// <summary>
        /// Unique identifier for the Todo item
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// The text description of the Todo item
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// The due date for the Todo item (nullable)
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// The priority level of the Todo item
        /// </summary>
        [Required]
        [MaxLength(10)]
        public Priority Priority { get; set; } = Priority.Medium;

        /// <summary>
        /// The timestamp when the Todo item was created (UTC)
        /// </summary>
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// The timestamp when the Todo item was last updated (UTC)
        /// </summary>
        [Required]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Collection of subtasks associated with this Todo item
        /// </summary>
        public virtual ICollection<Subtask> Subtasks { get; set; } = new List<Subtask>();
    }

    /// <summary>
    /// Enumeration for Todo priority levels
    /// </summary>
    public enum Priority
    {
        Low,
        Medium,
        High
    }
}