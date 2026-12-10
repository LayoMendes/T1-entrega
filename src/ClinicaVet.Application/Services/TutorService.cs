using ClinicaVet.Domain.Entities;
using ClinicaVet.Domain.Exceptions;
using ClinicaVet.Domain.Interfaces;

namespace ClinicaVet.Application.Services;

public class TutorService : ITutorService
{
    private readonly ITutorRepository _repository;

    public TutorService(ITutorRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Tutor>> ListarAsync() => _repository.GetAllAsync();

    public Task<Tutor?> ObterAsync(int id) => _repository.GetByIdAsync(id);

    public async Task<Tutor> CriarAsync(Tutor tutor)
    {
        await ValidarAsync(tutor, null);

        tutor.Id = 0;
        tutor.DataCadastro = DateTime.UtcNow;
        await _repository.AddAsync(tutor);
        return tutor;
    }

    public async Task<Tutor> AtualizarAsync(int id, Tutor dados)
    {
        var tutor = await _repository.GetByIdAsync(id);
        if (tutor == null)
            throw new NotFoundException("Tutor não encontrado.");

        await ValidarAsync(dados, id);

        tutor.Nome = dados.Nome;
        tutor.Telefone = dados.Telefone;
        tutor.Email = dados.Email;

        await _repository.UpdateAsync(tutor);
        return tutor;
    }

    public async Task ExcluirAsync(int id)
    {
        var tutor = await _repository.GetByIdAsync(id);
        if (tutor == null)
            throw new NotFoundException("Tutor não encontrado.");

        // regra: nao pode excluir tutor que ainda tem animal cadastrado
        if (await _repository.PossuiAnimaisAsync(id))
            throw new BusinessException("Não é possível excluir este tutor pois ele possui animais cadastrados.");

        await _repository.DeleteAsync(tutor);
    }

    private async Task ValidarAsync(Tutor tutor, int? idAtual)
    {
        tutor.Nome = (tutor.Nome ?? "").Trim();
        tutor.Telefone = (tutor.Telefone ?? "").Trim();
        tutor.Email = (tutor.Email ?? "").Trim().ToLower();

        if (tutor.Nome == "")
            throw new BusinessException("O nome do tutor é obrigatório.");
        if (tutor.Telefone == "")
            throw new BusinessException("O telefone do tutor é obrigatório.");
        if (!tutor.Email.Contains("@"))
            throw new BusinessException("E-mail inválido.");

        // regra: nao pode ter dois tutores com o mesmo email
        if (await _repository.EmailEmUsoAsync(tutor.Email, idAtual))
            throw new BusinessException("Já existe um tutor cadastrado com esse e-mail.");
    }
}
