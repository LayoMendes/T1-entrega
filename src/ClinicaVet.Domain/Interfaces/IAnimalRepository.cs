using ClinicaVet.Domain.Entities;

namespace ClinicaVet.Domain.Interfaces;

public interface IAnimalRepository : IRepository<Animal>
{
    Task<IEnumerable<Animal>> GetAllWithTutorAsync();
    Task<Animal?> GetByIdWithTutorAsync(int id);
}
