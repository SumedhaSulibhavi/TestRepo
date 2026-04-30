using Microsoft.JSInterop.Infrastructure;
using System;
using System.ComponentModel.DataAnnotations;

namespace StudentmanagementWebAPI.Model
{
    public class Address
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        public required string Country { get; set; }

        [Required]
        [StringLength(100)]
        public required string State { get; set; }

        [Required]
        [StringLength(200)]
        public required string Street { get; set; }

        [Required]
        [Range(100000, 999999)]
        public int PostalCode { get; set; }
    }
}