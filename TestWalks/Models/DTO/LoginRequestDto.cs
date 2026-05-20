using System.ComponentModel.DataAnnotations;

namespace TestWalks.Models.DTO
{
    public class LoginRequestDto
    {

        [Required]
        [DataType(DataType.EmailAddress)]   //what  this one means?
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]  //what  this one means?
        public string Password { get; set; }
    }
}
