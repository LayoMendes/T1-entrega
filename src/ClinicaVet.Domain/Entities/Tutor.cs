namespace ClinicaVet.Domain.Entities;

public class Tutor
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; }

    public ICollection<Animal> Animais { get; set; } = new List<Animal>();
}
