using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.DTO.UserDTO
{
    public class NewUserDTO
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name length can't be more than 100 characters.")]
        public string? FirstName { get; set; }
        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name length can't be more than 100 characters.")]
        public string? LastName { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email format.")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Contact number is required")]
        [RegularExpression(@"^\d{7,15}$", ErrorMessage = "Contact number can only contain numbers")]
        public string? Contact { get; set; }
        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int DesignationId { get; set; }
        public string? DesignationName { get; set; }
        public int GroupId { get; set; }
        public string? GroupName { get; set; }
        public string? Password { get; set; }
        public int RoleId { get; set; }
        public string? RoleName { get; set; }
        public int Risk { get; set; }
        public bool IsComplete { get; set; }
    }
}
