using System.ComponentModel.DataAnnotations;

namespace XL.ZJ.ConnectFour.API.Models
{
    public class AuthenticateRequest
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }
    }
}