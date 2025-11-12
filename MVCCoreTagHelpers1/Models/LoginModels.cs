using System.ComponentModel.DataAnnotations;
namespace MVCCoreTagHelpers1.Models
{
    public class LoginModels
    {
        [EmailAddress]
        public string ?Email { get; set; }

        [DataType(DataType.Password)]
        public string? Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
