using System.ComponentModel.DataAnnotations;

namespace Crud_Application_Backend.Models
{
    public class ClientDto
    {
        [Required(ErrorMessage ="First Name is a Requried")]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Last Name is a Requried")]
        public string LastName { get; set; } = "";

        [Required,EmailAddress]
        public string Email { get; set; } = "";
        [Required, Phone]
        public string Phone { get; set; } = "";
        [Required]
        public string Address { get; set; } = "";
        [Required]
        public string Status { get; set; } = "";
        }
    }
}
