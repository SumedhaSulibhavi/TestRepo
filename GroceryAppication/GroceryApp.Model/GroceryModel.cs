using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GroceryApp.Model
{
    [Table("tbl_grocery")]
    public class GroceryModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [StringLength(50)]
        public string ItemName { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public bool IsPurchased { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime RequiredDate { get; set; } 

        public int UserId { get; set; }

        public int CategoryId { get; set; }
    }
}
