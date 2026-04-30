using System;
using System.ComponentModel.DataAnnotations;

namespace StudentmanagementWebAPI.Model
{
    public class UserAudit
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Action { get; set; } 

        public DateTime TimeStamp { get; set; }

        public Guid UserId { get; set; }

        [MaxLength(50)]
        public string TableName { get; set; }
    }
}

