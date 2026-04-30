using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentmanagementWebAPI.Model
{
    public class UserInfo
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }

        [Required]
        [RegularExpression(@"^[\w\.-]+@[\w\.-]+\.\w+$")]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        [RegularExpression(@"^\d{10}$")]
        public string PhoneNo { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }
    }
}
