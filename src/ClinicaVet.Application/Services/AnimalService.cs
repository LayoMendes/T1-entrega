using ClinicaVet.Domain.Entities;
using ClinicaVet.Domain.Exceptions;
using ClinicaVet.Domain.Interfaces;

namespace ClinicaVet.Application.Services;

public class AnimalService : IAnimalService
{
    private readonly IAnimalRepository _animalRepository;
    private readonly ITutorRepository _tutorRepository;

    public AnimalService(IAnimalRepository animalRepository, ITutorRepository tutorRepository)
    {
        _animalRepository = animalRepository;
        _tutorRepository = tutorRepository;
    }

    public Task<IEnumerable<Animal>> ListarAsync() => _animalRepository.GetAllWithTutorAsync();

    public Task<Animal?> ObterAsync(int id) => _animalRepository.GetByIdWithTutorAsync(id);

    public async Task<Animal> CriarAsync(Animal animal)
    {
        await ValidarAsync(animal);

        animal.Id = 0;
        animal.Tutor = null;
        await _animalRepository.AddAsync(animal);

        return (await _animalRepository.GetByIdWithTutorAsync(animal.Id))!;
    }

    public async Task<Animal> AtualizarAsync(int id, Animal dados)
    {
        var animal = await _animalRepository.GetByIdAsync(id);
        if (animal == null)
            throw new NotFoundException("Animal não encontrado.");

        await ValidarAsync(dados);

        animal.Nome = dados.Nome;
        animal.Especie = dados.Especie;
        animal.DataNascimento = dados.DataNascimento;
        animal.Peso = dados.Peso;
        animal.TutorId = dados.TutorId;

        await _animalRepository.UpdateAsync(animal);

        return (await _animalRepository.GetByIdWithTutorAsync(id))!;
    }

    public async Task ExcluirAsync(int id)
    {
        var animal = await _animalRepository.GetByIdAsync(id);
        if (animal == null)
            throw new NotFoundException("Animal não encontrado.");

        await _animalRepository.DeleteAsync(animal);
    }

    private async Task ValidarAsync(Animal animal)
    {
        animal.Nome = (animal.Nome ?? "").Trim();
        animal.Especie = (animal.Especie ?? "").Trim();

        if (animal.Nome == "")
            throw new BusinessException("O nome do animal é obrigatório.");
        if (animal.Especie == "")
            throw new BusinessException("A espécie do animal é obrigatória.");

        // regra: data de nascimento nao pode ser no futuro
        if (animal.DataNascimento > DateOnly.FromDateTime(DateTime.Today))
            throw new BusinessException("A data de nascimento não pode ser uma data futura.");
        if (animal.DataNascimento.Year < 1950)
            throw new BusinessException("Data de nascimento inválida.");

        // regra: peso tem que ser maior que zero e ate 1000 kg
        if (animal.Peso <= 0)
            throw new BusinessException("O peso deve ser maior que zero.");
        if (animal.Peso > 1000)
            throw new BusinessException("O peso não pode passar de 1000 kg.");

        if (!await _tutorRepository.ExisteAsync(animal.TutorId))
            throw new BusinessException("Tutor não encontrado.");
    }
}
