using System.ComponentModel.DataAnnotations;
using ClinicaVet.Domain.Entities;

namespace ClinicaVet.Web.Models.Dtos;

public class AnimalRequest
{
    [Required, StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Especie { get; set; } = string.Empty;

    [Required]
    public DateOnly? DataNascimento { get; set; }

    [Required]
    public decimal? Peso { get; set; }

    [Required]
    public int? TutorId { get; set; }

    public Animal ToEntity() => new()
    {
        Nome = Nome,
        Especie = Especie,
        DataNascimento = DataNascimento ?? default,
        Peso = Peso ?? 0,
        TutorId = TutorId ?? 0
    };
}

public class AnimalResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Especie { get; set; } = string.Empty;
    public DateOnly DataNascimento { get; set; }
    public decimal Peso { get; set; }
    public int TutorId { get; set; }
    public string? TutorNome { get; set; }

    public static AnimalResponse FromEntity(Animal a) => new()
    {
        Id = a.Id,
        Nome = a.Nome,
        Especie = a.Especie,
        DataNascimento = a.DataNascimento,
        Peso = a.Peso,
        TutorId = a.TutorId,
        TutorNome = a.Tutor?.Nome
    };
}
