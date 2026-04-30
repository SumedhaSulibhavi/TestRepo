using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace StudentManagementWebAPI.Model
{
    public class WorkItem
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [StringLength(50)]
        public string State { get; set; }

        [Required]
        [StringLength(100)]
        public string Area { get; set; }

        
        [Column("IterationPath", TypeName = "varchar(100)")]
        public string? IterationPath { get; set; }

        [Required]
        [Range(1, 5)]
        public int Priority { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [StringLength(100)]
        public string? Activity { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal RemainingWork { get; set; }
    }
}