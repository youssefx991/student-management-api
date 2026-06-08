using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs
{
    public class LoginDTO
    {

        [Required]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
