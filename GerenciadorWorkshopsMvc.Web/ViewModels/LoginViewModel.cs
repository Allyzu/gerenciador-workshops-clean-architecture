using System.ComponentModel.DataAnnotations;

namespace GerenciadorWorkshopsMvc.Web.ViewModels;

public class LoginViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(4)]
    public string Senha { get; set; } = string.Empty;

    public string? MensagemErro { get; set; }
}


