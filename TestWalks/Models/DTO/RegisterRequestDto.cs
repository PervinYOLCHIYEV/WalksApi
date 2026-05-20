using System.ComponentModel.DataAnnotations;

namespace TestWalks.Models.DTO
{
    public class RegisterRequestDto
    {
        [Required]
        [DataType(DataType.EmailAddress)]  //what  this one means?
        public  string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]  //what  this one means?
        public string Password { get; set; }

        public string[] Roles { get; set; } //why here we are using the list of string ????:Because a user can have multiple roles
    }
}
