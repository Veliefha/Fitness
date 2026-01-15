using System.ComponentModel.DataAnnotations;

namespace WebApplication4.ViewModels
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Username boş ola bilməz")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password boş ola bilməz")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
