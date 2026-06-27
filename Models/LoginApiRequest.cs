using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models
{
    public class LoginApiRequest
    {
        [Required]
        public string Usuario { get; set; }


        [Required]
        public string Password { get; set; }
    }
}


