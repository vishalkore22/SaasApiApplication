using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNetCore.ViewModel
{
    public class LoginViewModel
    {
        [Key]
        public int Id { get; set; } 
        [Required(ErrorMessage ="Email is required...")]        
        public string Username { get; set; }
        [Required(ErrorMessage = "Password is required...")]
        public string Password { get; set; }
    }
}
