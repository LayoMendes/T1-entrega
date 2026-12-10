using System.ComponentModel.DataAnnotations;
using ClinicaVet.Domain.Entities;

namespace ClinicaVet.Web.Models;

public class TutorViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o telefone.")]
    [StringLength(20, ErrorMessage = "O telefone deve ter no máximo 20 caracteres.")]
    public string Telefone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(150)]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    public static TutorViewModel FromEntity(Tutor t) => new()
    {
        Id = t.Id,
        Nome = t.Nome,
        Telefone = t.Telefone,
        Email = t.Email
    };

    public Tutor ToEntity() => new()
    {
        Id = Id,
        Nome = Nome,
        Telefone = Telefone,
        Email = Email
    };
}
