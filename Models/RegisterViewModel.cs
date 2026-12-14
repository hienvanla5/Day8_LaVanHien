using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ProductCategoryMVC.Models
{
    public class RegisterViewModel
    {
        [EmailAddress]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare("Password")]
        public string ConfirmPass { get; set; }
    }
}
