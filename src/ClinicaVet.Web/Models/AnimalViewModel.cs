using System.ComponentModel.DataAnnotations;
using ClinicaVet.Domain.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicaVet.Web.Models;

public class AnimalViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a espécie.")]
    [StringLength(50)]
    [Display(Name = "Espécie")]
    public string Especie { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a data de nascimento.")]
    [Display(Name = "Data de nascimento")]
    public DateOnly? DataNascimento { get; set; }

    [Required(ErrorMessage = "Informe o peso.")]
    [Display(Name = "Peso (kg)")]
    public decimal? Peso { get; set; }

    [Required(ErrorMessage = "Selecione o tutor.")]
    [Display(Name = "Tutor")]
    public int? TutorId { get; set; }

    [ValidateNever]
    public SelectList? Tutores { get; set; }

    public static AnimalViewModel FromEntity(Animal a) => new()
    {
        Id = a.Id,
        Nome = a.Nome,
        Especie = a.Especie,
        DataNascimento = a.DataNascimento,
        Peso = a.Peso,
        TutorId = a.TutorId
    };

    public Animal ToEntity() => new()
    {
        Id = Id,
        Nome = Nome,
        Especie = Especie,
        DataNascimento = DataNascimento ?? default,
        Peso = Peso ?? 0,
        TutorId = TutorId ?? 0
    };
}
