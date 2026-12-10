using ClinicaVet.Domain.Entities;

namespace ClinicaVet.Application.Services;

public interface IAnimalService
{
    Task<IEnumerable<Animal>> ListarAsync();
    Task<Animal?> ObterAsync(int id);
    Task<Animal> CriarAsync(Animal animal);
    Task<Animal> AtualizarAsync(int id, Animal dados);
    Task ExcluirAsync(int id);
}
