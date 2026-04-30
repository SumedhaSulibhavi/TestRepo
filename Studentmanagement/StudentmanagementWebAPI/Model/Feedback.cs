using System;
using System.ComponentModel.DataAnnotations;

namespace StudentmanagementWebAPI.Model
{
    public class Feedback
    {
        
        [Key]
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Message { get; set; }

        public DateTime SubmittedAt { get; set; }

        [MaxLength(20)]
        public string Rating { get; set; } 
    }
}

