using System.ComponentModel.DataAnnotations;

namespace LMS.Models
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; }


        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }


        public bool RememberMe { get; set; }

        // The dropdown role selection (HOD or Supervisor)
        public string SelectedRole { get; set; }


        public string ReturnUrl { get; set; }
    }
}
