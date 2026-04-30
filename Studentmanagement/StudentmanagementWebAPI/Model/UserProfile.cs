using System;
using System.ComponentModel.DataAnnotations;


namespace StudentmanagementWebAPI.Model
{
    public class UserProfile
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [MaxLength(150)]
        public string Bio { get; set; }

      
    }
}

