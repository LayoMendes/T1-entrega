namespace ClinicaVet.Domain.Entities;

public class Animal
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Especie { get; set; } = string.Empty;
    public DateOnly DataNascimento { get; set; }
    public decimal Peso { get; set; }

    public int TutorId { get; set; }
    public Tutor? Tutor { get; set; }
}
