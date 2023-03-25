using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.AuthDTO
{
    public class RegisterDTO
    {
        [Required(ErrorMessage = "User Full Name is required")]
        public string FullName { get; set; } = string.Empty;
        [Required(ErrorMessage = "User Name is required")]
        public string UserName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        [EmailAddress]
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required"), StringLength(150, MinimumLength = 6)]

        public string Password { get; set; } = string.Empty;
        [Compare("Password", ErrorMessage = "The passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
        public int RoleId { get; set; }
    }
}
