using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNetCore.ViewModel
{
    public class RegisterViewModel
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="Username Required !!!!")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Password Required !!!!")]
        public string Password { get; set; }
        [Required(ErrorMessage ="Confirm Password is required")]
        [Compare("Password", ErrorMessage ="Password and Confirm Password are must Match.")]
        public string ConfirmPassword { get; set; }
    }
}
