using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharedLibrary
{
    public class LoginDto
    {
        [Required(ErrorMessageResourceType = typeof(LoginDtoErrorMessages), ErrorMessageResourceName = "ErrorMissingEmail")]
        [EmailAddress(ErrorMessageResourceType = typeof(LoginDtoErrorMessages), ErrorMessageResourceName = "ErrorNotEmail")]
        public string Email { get; set; } = "";

        [Required(ErrorMessageResourceType = typeof(LoginDtoErrorMessages), ErrorMessageResourceName = "ErrorMissingPassword")]
        public string Password { get; set; } = "";

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
        public PasskeyLoginDto? Passkey { get; set; }
    }

    public class PasskeyLoginDto
    {
        public string? CredentialJson { get; set; }
        public string? Error { get; set; }
    }
}
