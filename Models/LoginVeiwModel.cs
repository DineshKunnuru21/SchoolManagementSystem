using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Models
{
    public class LoginVeiwModel
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
