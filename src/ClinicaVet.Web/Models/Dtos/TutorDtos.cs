using System.ComponentModel.DataAnnotations;
using ClinicaVet.Domain.Entities;

namespace ClinicaVet.Web.Models.Dtos;

public class TutorRequest
{
    [Required, StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Telefone { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    public Tutor ToEntity() => new() { Nome = Nome, Telefone = Telefone, Email = Email };
}

public class TutorResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; }

    public static TutorResponse FromEntity(Tutor t) => new()
    {
        Id = t.Id,
        Nome = t.Nome,
        Telefone = t.Telefone,
        Email = t.Email,
        DataCadastro = t.DataCadastro
    };
}
