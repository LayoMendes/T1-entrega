using ClinicaVet.Domain.Entities;

namespace ClinicaVet.Application.Services;

public interface ITutorService
{
    Task<IEnumerable<Tutor>> ListarAsync();
    Task<Tutor?> ObterAsync(int id);
    Task<Tutor> CriarAsync(Tutor tutor);
    Task<Tutor> AtualizarAsync(int id, Tutor dados);
    Task ExcluirAsync(int id);
}
