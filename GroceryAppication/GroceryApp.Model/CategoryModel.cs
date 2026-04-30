using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GroceryApp.Model
{
    [Table("tbl_category")]
    public class CategoryModel
    {
        [Key]
        public int Id { get; set; }

        [StringLength(30)]
        public string CategoryName { get; set; }
    }
}
