using System.ComponentModel.DataAnnotations;

namespace SoCHackathon.Models
{
    public class User
    {
        public int UserID { get; set; }

        [Required(ErrorMessage = "Email cannot be empty.")]
        [StringLength(60, ErrorMessage = "Email cannot exceed more than 60 characters.")]
        [RegularExpression(".*[@].*", ErrorMessage = "Email must contain an at symbol (@).")]
        public string Email { get; set; }

        //a bit of data validation using data annotations, usernames and passwords cannot be empty 
        //and cannot be more than 30 characters
        //want to make it so that passwords require some special characters and uppercase/lowercase letters
        //want to make it so usernames do not accept special characters aside from underscores
        [Required(ErrorMessage = "Username cannot be empty.")]
        [StringLength(30, ErrorMessage = "Username cannot exceed more than 30 characters.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password cannot be empty.")]
        [StringLength(30, ErrorMessage = "Password cannot exceed more than 30 characters.")]
        public string Password { get; set; }
    }
}
