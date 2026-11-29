using System.ComponentModel.DataAnnotations;

namespace Emp.Web.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "E-mail is  required")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Password is required")]
    [DataType(DataType.Password)]
    public string Password { get; set; }
}