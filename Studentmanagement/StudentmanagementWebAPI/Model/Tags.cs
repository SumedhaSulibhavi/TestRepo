using System;
using System.ComponentModel.DataAnnotations;

namespace StudentmanagementWebAPI.Model
{
    public class Tags
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [StringLength(50)]
        public required string Value { get; set; }
    }
}