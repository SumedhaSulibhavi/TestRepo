using System;
using System.ComponentModel.DataAnnotations;

namespace StudentmanagementWebAPI.Model
{
    public class Comment
    {
        [Key]
        public Guid Id { get; set; }

        [StringLength(500)]
        public required string Message { get; set; }

        [Required]
        [StringLength(100)]
        public required string Author { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }
    }
}
