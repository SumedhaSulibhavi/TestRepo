using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentmanagementWebAPI.Model
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public required string FirstName { get; set; }

        [Required]
        public required string LastName { get; set; }

        [Required]
        [RegularExpression(@"^[\w\.-]+@[\w\.-]+\.\w+$")]
        public required string Email { get; set; }

        [Required]
        [RegularExpression(@"^\d{10}$",
            ErrorMessage = "Phone number must be exactly 10 digits")]
        public required string PhoneNo { get; set; }

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
    }
}