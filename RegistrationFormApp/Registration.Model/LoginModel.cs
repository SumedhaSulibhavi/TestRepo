using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Registration.Model
{
    public class LoginModel
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LoginId { get; set; }            

        public int UserId { get; set; }              

        public string Email { get; set; }            
        public string PasswordHash { get; set; }     

        public DateTime LastLogin { get; set; }
    }
}
